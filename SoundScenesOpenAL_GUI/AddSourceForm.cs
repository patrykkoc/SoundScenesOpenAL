using System.Globalization;
using System.Numerics;
using SoundScenesOpenAL_Library.Models;

namespace SoundScenesOpenAL_GUI
{
    // Okienko "Dodaj źródło" edytora: plik WAV, pozycja startowa (z kliknięcia na planszy), czas startu,
    // opcje (głośność, ReferenceDistance, pętla) i odcinki ruchu "kierunek + prędkość + czas końca" (PathBuilder).
    // Zakresy pól w Designerze: pozycja ±1000 m, czas startu do 3600 s (godzina), krok strzałek 0,25 m
    // (jak krok słuchacza ListenerControl.StepMetres); głośność 0..1 i ReferenceDistance >= 0 jak w Scene.Validate.
    public partial class AddSourceForm : Form
    {
        // Gotowe źródło po kliknięciu OK; null po Anuluj
        public Source? CreatedSource { get; private set; }

        public AddSourceForm(float startX, float startZ)
        {
            InitializeComponent();
            numericX.Value = ClampToRange(numericX, startX);
            numericZ.Value = ClampToRange(numericZ, startZ);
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

            return new Source
            {
                Name = name,
                SoundFilePath = file,
                Path = path,
                Gain = (float)numericGain.Value,
                ReferenceDistance = (float)numericReferenceDistance.Value,
                Loop = checkBoxLoop.Checked
            };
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
