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
                    gridSegments.Rows.Add(FormatNumber(segment.AngleDegrees), FormatNumber(segment.Speed), FormatNumber(segment.EndTime));
            }
            else
            {
                // Ruchu nie da się pokazać jako odcinki - blokujemy pola ruchu, reszta źródła nadal do zmiany
                numericX.Enabled = false;
                numericZ.Enabled = false;
                numericStartTime.Enabled = false;
                gridSegments.Enabled = false;
                labelSegments.Text = $"Ruchu tego źródła nie da się pokazać jako odcinki ({reason}). Ruch zostaje bez zmian; pozostałe pola można zmienić.";
            }

            // Zdarzenia podpięte po wypełnieniu pól, żeby samo wypełnienie nie liczyło się jako zmiana
            numericX.ValueChanged += (_, _) => _pathEdited = true;
            numericZ.ValueChanged += (_, _) => _pathEdited = true;
            numericStartTime.ValueChanged += (_, _) => _pathEdited = true;
            gridSegments.CellValueChanged += (_, _) => _pathEdited = true;
            gridSegments.RowsRemoved += (_, _) => _pathEdited = true;
        }

        // Liczba do komórki tabeli: do 4 miejsc po przecinku, separator jak w systemie (ParseCell przyjmie przecinek i kropkę)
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

        // Ścieżka z pól: punkt startowy + odcinki z tabeli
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

            int rowNumber = 0;
            foreach (DataGridViewRow row in gridSegments.Rows)
            {
                // Ostatni pusty wiersz tabeli służy do dopisywania - pomijamy go
                if (row.IsNewRow)
                    continue;
                rowNumber++;

                float speed = ParseCell(row, columnSpeed, rowNumber);
                float endTime = ParseCell(row, columnEndTime, rowNumber);
                // Przy postoju (prędkość 0) kierunek nic nie zmienia, więc może zostać pusty
                float direction = speed == 0f && CellText(row, columnDirection).Length == 0
                    ? 0f
                    : ParseCell(row, columnDirection, rowNumber);
                try
                {
                    PathBuilder.AddSegment(path, direction, speed, endTime);
                }
                catch (ArgumentException ex)
                {
                    throw new ArgumentException($"Odcinek {rowNumber}: {ex.Message}");
                }
            }
            return path;
        }

        private static string CellText(DataGridViewRow row, DataGridViewColumn column)
        {
            return Convert.ToString(row.Cells[column.Index].Value)?.Trim() ?? "";
        }

        // Liczba z komórki; przecinek i kropka jako separator dziesiętny (jak w CSV)
        private static float ParseCell(DataGridViewRow row, DataGridViewColumn column, int rowNumber)
        {
            string text = CellText(row, column);
            if (!float.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                || !float.IsFinite(value))
                throw new FormatException($"Odcinek {rowNumber}, kolumna \"{column.HeaderText}\": \"{text}\" nie jest liczbą.");
            return value;
        }
    }
}
