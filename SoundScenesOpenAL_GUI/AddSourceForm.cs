using System.Globalization;
using System.Numerics;
using SoundScenesOpenAL_Library.Models;

namespace SoundScenesOpenAL_GUI
{
    // Okienko "Dodaj źródło" / "Edytuj źródło" edytora: plik WAV, pozycja startowa (z kliknięcia na planszy), czas startu,
    // opcje (głośność, ReferenceDistance, pętla) i odcinki ruchu "kierunek + prędkość + czas końca" (PathBuilder).
    // Zakresy pól w Designerze: pozycja ±1000 m, czas startu do 3600 s (godzina), krok strzałek 0,25 m
    // (jak krok słuchacza ListenerControl.StepMetres); głośność 0..1 i ReferenceDistance >= 0 jak w Scene.Validate.
    public partial class AddSourceForm : Form
    {
        // Gotowe źródło po kliknięciu OK (przy edycji: nowy obiekt, który zastąpi stary w scenie); null po Anuluj
        public Source? CreatedSource { get; private set; }

        // Tylko przy edycji: ścieżka edytowanego źródła i to, czy użytkownik zmienił pola ruchu.
        // Bez zmian w ruchu zostaje oryginalna ścieżka - pola pokazują wartości zaokrąglone (np. 2 miejsca po przecinku),
        // więc odbudowa z nich mogłaby po cichu przesunąć punkty sceny z JSON.
        private readonly List<MovementPoint>? _originalPath;
        private bool _pathEdited;

        // Pitch nie ma pola w okienku - przy edycji przechodzi bez zmian, nowe źródło dostaje domyślne 1
        private readonly float _pitch = 1f;

        // Zmiana pozycji startowej X/Z w okienku - MainForm przesuwa wtedy znacznik klikniętego miejsca na planszy
        public event EventHandler? StartPositionChanged;

        // Bieżąca pozycja startowa z pól okienka (w metrach)
        public float StartX => (float)numericX.Value;
        public float StartZ => (float)numericZ.Value;

        public AddSourceForm(float startX, float startZ)
        {
            InitializeComponent();
            numericX.Value = ClampToRange(numericX, startX);
            numericZ.Value = ClampToRange(numericZ, startZ);

            // Podpięte po wypełnieniu pól. NumericUpDown zgłasza zmianę po strzałce/kółku albo po zatwierdzeniu
            // wpisanej liczby (Enter, przejście do innego pola), a nie przy każdej wpisanej cyfrze
            numericX.ValueChanged += (_, _) => StartPositionChanged?.Invoke(this, EventArgs.Empty);
            numericZ.ValueChanged += (_, _) => StartPositionChanged?.Invoke(this, EventArgs.Empty);
            initSegments();
        }

        // Edycja istniejącego źródła: pola wypełnione jego danymi, odcinki odczytane ze ścieżki (PathBuilder.TryGetSegments)
        public AddSourceForm(Source existing)
        {
            InitializeComponent();
            Text = "Edytuj źródło";

            textBoxFile.Text = existing.SoundFilePath;
            textBoxName.Text = existing.Name;
            numericGain.Value = ClampToRange(numericGain, existing.Gain);
            numericReferenceDistance.Value = ClampToRange(numericReferenceDistance, existing.ReferenceDistance);
            checkBoxLoop.Checked = existing.Loop;
            _pitch = existing.Pitch;
            _originalPath = existing.Path;

            var start = existing.Path[0];
            numericX.Value = ClampToRange(numericX, start.Position.X);
            numericZ.Value = ClampToRange(numericZ, start.Position.Z);
            numericStartTime.Value = ClampToRange(numericStartTime, start.Time);

            if (PathBuilder.TryGetSegments(existing.Path, out var segments, out string? reason))
            {
                foreach (var segment in segments)
                    _segments.Add(new SegmentText
                    {
                        Direction = FormatNumber(segment.AngleDegrees),
                        Speed = FormatNumber(segment.Speed),
                        EndTime = FormatNumber(segment.EndTime)
                    });
            }
            else
            {
                // Ruchu nie da się pokazać jako odcinki - blokujemy pola ruchu, reszta źródła nadal do zmiany
                numericX.Enabled = false;
                numericZ.Enabled = false;
                numericStartTime.Enabled = false;
                _segmentsLocked = true;
                labelSegments.Text = $"Ruchu tego źródła nie da się pokazać jako odcinki ({reason}). Ruch zostaje bez zmian; pozostałe pola można zmienić.";
            }

            // Zdarzenia podpięte po wypełnieniu pól, żeby samo wypełnienie nie liczyło się jako zmiana
            // (zmiany odcinków ustawiają _pathEdited same: dodanie, usunięcie, wpisanie w pole odcinka)
            numericX.ValueChanged += (_, _) => _pathEdited = true;
            numericZ.ValueChanged += (_, _) => _pathEdited = true;
            numericStartTime.ValueChanged += (_, _) => _pathEdited = true;
            initSegments();
        }

        // F1 (pomoc kontekstowa): co można zrobić w tym okienku i jakimi klawiszami. F1 w dowolnym polu trafia tutaj -
        // kontrolka bez własnej obsługi przekazuje HelpRequested do rodzica, czyli do okienka
        protected override void OnHelpRequested(HelpEventArgs hevent)
        {
            hevent.Handled = true;
            using var help = new HelpForm($"Pomoc - {Text}", HelpTexts.SourceDialog);
            help.ShowDialog(this);
        }

        // Odcinek ruchu tak, jak go wpisano w pola - tekst, bo liczby sprawdza dopiero OK (BuildPath),
        // a kierunek przy postoju może zostać pusty
        private sealed class SegmentText
        {
            public string Direction = "";
            public string Speed = "";
            public string EndTime = "";
        }

        // Odcinki w kolejności czasu; indeks = pozycja na liście listSegments
        private readonly List<SegmentText> _segments = new();
        // Ruchu edytowanego źródła nie da się pokazać jako odcinki - lista, pola i przyciski odcinków wyłączone
        private bool _segmentsLocked;
        // Wypełnianie pól z zaznaczonego odcinka albo podmiana tekstu na liście - to nie jest zmiana wpisana przez użytkownika
        private bool _updatingSegmentView;

        // Lista odcinków + trzy pola (Kierunek, Prędkość, Czas końca) pokazujące zaznaczony odcinek. Wpisanie w pole
        // od razu zmienia ten odcinek i jego opis na liście. Wspólne dla dodawania i edycji źródła.
        private void initSegments()
        {
            listSegments.SelectedIndexChanged += (_, _) =>
            {
                if (!_updatingSegmentView)
                    showSelectedSegment();
            };
            textBoxDirection.TextChanged += segmentField_TextChanged;
            textBoxSpeed.TextChanged += segmentField_TextChanged;
            textBoxEndTime.TextChanged += segmentField_TextChanged;
            listSegments.Enabled = !_segmentsLocked;
            refreshSegmentList(_segments.Count > 0 ? 0 : -1);
        }

        // Opis odcinka na liście, np. "2. kierunek 90°, prędkość 5 m/s, do 4 s"; puste pole = "brak"
        private string describeSegment(int index)
        {
            var segment = _segments[index];
            string direction = segment.Direction.Length > 0 ? $"kierunek {segment.Direction}°" : "kierunek: brak";
            string speed = segment.Speed.Length > 0 ? $"prędkość {segment.Speed} m/s" : "prędkość: brak";
            string endTime = segment.EndTime.Length > 0 ? $"do {segment.EndTime} s" : "czas końca: brak";
            return $"{index + 1}. {direction}, {speed}, {endTime}";
        }

        // Lista od nowa (po dodaniu/usunięciu - numery odcinków się zmieniają) i zaznaczenie odcinka select (-1 = żaden)
        private void refreshSegmentList(int select)
        {
            _updatingSegmentView = true;
            listSegments.BeginUpdate();
            listSegments.Items.Clear();
            for (int i = 0; i < _segments.Count; i++)
                listSegments.Items.Add(describeSegment(i));
            listSegments.EndUpdate();
            listSegments.SelectedIndex = select;
            _updatingSegmentView = false;
            showSelectedSegment();
        }

        // Pola pokazują zaznaczony odcinek; bez zaznaczenia są puste i wyłączone (Tab je pomija).
        // Nazwy pól dla czytnika ekranu z numerem odcinka, np. "Odcinek 2, prędkość w metrach na sekundę"
        // (słowa zamiast "[m/s]" z etykiety, które czytnik literuje)
        private void showSelectedSegment()
        {
            int index = listSegments.SelectedIndex;
            bool hasSegment = index >= 0 && !_segmentsLocked;
            var segment = hasSegment ? _segments[index] : null;

            _updatingSegmentView = true;
            textBoxDirection.Text = segment?.Direction ?? "";
            textBoxSpeed.Text = segment?.Speed ?? "";
            textBoxEndTime.Text = segment?.EndTime ?? "";
            _updatingSegmentView = false;

            string prefix = hasSegment ? $"Odcinek {index + 1}, " : "";
            textBoxDirection.AccessibleName = prefix + "kierunek w stopniach";
            textBoxSpeed.AccessibleName = prefix + "prędkość w metrach na sekundę";
            textBoxEndTime.AccessibleName = prefix + "czas końca w sekundach";
            textBoxDirection.Enabled = hasSegment;
            textBoxSpeed.Enabled = hasSegment;
            textBoxEndTime.Enabled = hasSegment;

            // "Usuń odcinek" tylko, gdy jest zaznaczony odcinek; przy zablokowanym ruchu oba przyciski wyłączone
            buttonAddSegment.Enabled = !_segmentsLocked;
            buttonRemoveSegment.Enabled = hasSegment;
        }

        // Wpisanie w pole zmienia zaznaczony odcinek i jego opis na liście (bez przebudowy listy - zaznaczenie zostaje)
        private void segmentField_TextChanged(object? sender, EventArgs e)
        {
            int index = listSegments.SelectedIndex;
            if (_updatingSegmentView || index < 0)
                return;
            var segment = _segments[index];
            segment.Direction = textBoxDirection.Text.Trim();
            segment.Speed = textBoxSpeed.Text.Trim();
            segment.EndTime = textBoxEndTime.Text.Trim();
            _pathEdited = true;

            _updatingSegmentView = true;
            listSegments.Items[index] = describeSegment(index);
            _updatingSegmentView = false;
        }

        // Nowy pusty odcinek na końcu listy, zaznaczony; fokus od razu w polu Kierunek (Tab: Prędkość, Czas końca)
        private void buttonAddSegment_Click(object? sender, EventArgs e)
        {
            _segments.Add(new SegmentText());
            _pathEdited = true;
            refreshSegmentList(_segments.Count - 1);
            textBoxDirection.Focus();
        }

        // Usuwa zaznaczony odcinek; zaznaczenie przechodzi na następny (albo poprzedni, gdy usunięto ostatni).
        // Fokus na listę, a gdy lista jest pusta - na "Dodaj odcinek" (wyłączona lista nie może mieć fokusu)
        private void buttonRemoveSegment_Click(object? sender, EventArgs e)
        {
            int index = listSegments.SelectedIndex;
            if (index < 0)
                return;
            _segments.RemoveAt(index);
            _pathEdited = true;
            refreshSegmentList(Math.Min(index, _segments.Count - 1));
            if (_segments.Count > 0)
                listSegments.Focus();
            else
                buttonAddSegment.Focus();
        }

        // Liczba do pola odcinka: do 4 miejsc po przecinku, separator jak w systemie (ParseNumber przyjmie przecinek i kropkę)
        private static string FormatNumber(float? value)
        {
            return value?.ToString("0.####", CultureInfo.CurrentCulture) ?? "";
        }

        // Punkt z kliknięcia mógłby wypaść poza zakres pola - NumericUpDown rzuciłby wtedy wyjątek
        private static decimal ClampToRange(NumericUpDown field, float value)
        {
            return Math.Clamp((decimal)MathF.Round(value, field.DecimalPlaces), field.Minimum, field.Maximum);
        }

        private void buttonBrowse_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog();
            dialog.Filter = "Pliki WAV (*.wav)|*.wav|Wszystkie pliki (*.*)|*.*";
            dialog.Title = "Wybierz plik dźwiękowy";
            dialog.InitialDirectory = Path.Combine(AppContext.BaseDirectory, "Resources", "dzwiekiMono");
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            textBoxFile.Text = ToScenePath(dialog.FileName);
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
                textBoxName.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
        }

        // Ścieżki w scenach są względne wobec katalogu programu (np. "Resources/dzwiekiMono/samochod.wav").
        // Plik spoza katalogu programu zostaje ze ścieżką pełną - względna zaczynałaby się od "..".
        private static string ToScenePath(string fullPath)
        {
            string relative = Path.GetRelativePath(AppContext.BaseDirectory, fullPath);
            if (relative.StartsWith("..") || Path.IsPathRooted(relative))
                return fullPath;
            return relative.Replace('\\', '/');
        }

        private void buttonOk_Click(object? sender, EventArgs e)
        {
            try
            {
                CreatedSource = BuildSource();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException)
            {
                // Okienko zostaje otwarte, żeby można było poprawić dane
                MessageBox.Show(this, ex.Message, "Błędne dane", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Source BuildSource()
        {
            string file = textBoxFile.Text.Trim();
            if (file.Length == 0)
                throw new ArgumentException("Wybierz plik WAV.");
            // Katalog roboczy = katalog programu (Program.cs), więc ścieżka względna działa tu tak samo jak przy odtwarzaniu
            if (!File.Exists(file))
                throw new ArgumentException($"Nie znaleziono pliku: {file}");

            string name = textBoxName.Text.Trim();
            if (name.Length == 0)
                name = Path.GetFileNameWithoutExtension(file);

            return new Source
            {
                Name = name,
                SoundFilePath = file,
                Path = _originalPath != null && !_pathEdited ? CopyPath(_originalPath) : BuildPath(),
                Gain = (float)numericGain.Value,
                Pitch = _pitch,
                ReferenceDistance = (float)numericReferenceDistance.Value,
                Loop = checkBoxLoop.Checked
            };
        }

        // Kopia, a nie ta sama lista - nowe źródło nie dzieli punktów ze starym (Anuluj / błąd nie zmienia sceny)
        private static List<MovementPoint> CopyPath(List<MovementPoint> path)
        {
            return path.Select(p => new MovementPoint { Position = p.Position, Time = p.Time }).ToList();
        }

        // Ścieżka z pól: punkt startowy + odcinki z listy
        private List<MovementPoint> BuildPath()
        {
            var path = new List<MovementPoint>
            {
                new MovementPoint
                {
                    Position = new Vector3((float)numericX.Value, 0f, (float)numericZ.Value),
                    Time = (float)numericStartTime.Value
                }
            };

            for (int i = 0; i < _segments.Count; i++)
            {
                var segment = _segments[i];
                int number = i + 1;
                float speed = ParseNumber(segment.Speed, "Prędkość", number);
                float endTime = ParseNumber(segment.EndTime, "Czas końca", number);
                // Przy postoju (prędkość 0) kierunek nic nie zmienia, więc może zostać pusty
                float direction = speed == 0f && segment.Direction.Length == 0
                    ? 0f
                    : ParseNumber(segment.Direction, "Kierunek", number);
                try
                {
                    PathBuilder.AddSegment(path, direction, speed, endTime);
                }
                catch (ArgumentException ex)
                {
                    throw new ArgumentException($"Odcinek {number}: {ex.Message}");
                }
            }
            return path;
        }

        // Liczba z pola odcinka; przecinek i kropka jako separator dziesiętny (jak w CSV)
        private static float ParseNumber(string text, string fieldName, int segmentNumber)
        {
            if (!float.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                || !float.IsFinite(value))
                throw new FormatException($"Odcinek {segmentNumber}, pole \"{fieldName}\": \"{text}\" nie jest liczbą.");
            return value;
        }
    }
}
