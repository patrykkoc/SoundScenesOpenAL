using System.Globalization;
using System.Numerics;
using System.Text;
using SoundScenesOpenAL_Library.Models;

namespace SoundScenesOpenAL_Library.Import
{
    // Wczytywanie sceny z pliku CSV (średniki, do edycji w Excelu). Układ pliku:
    //
    //   Źródła
    //   Nazwa;Plik;X;Z;Start;Głośność;Pętla;ReferenceDistance
    //   Auto;Resources/dzwiekiMono/samochod.wav;-12;-3;0;;tak;
    //
    //   Ścieżki
    //   Nazwa;Kierunek;Prędkość;Koniec
    //   Auto;90;6;2
    //
    // - Sekcja "Źródła": jeden wiersz = jedno źródło. Obowiązkowe: Nazwa, Plik, X, Z, Start.
    //   Puste Głośność / Pętla / ReferenceDistance = wartości domyślne jak w JSON (1 / nie / 1).
    // - Sekcja "Ścieżki": jeden wiersz = jeden odcinek ruchu (PathBuilder.AddSegment), w kolejności wierszy.
    //   Odcinek zaczyna się tam, gdzie skończył się poprzedni. Postój = prędkość 0 (Kierunek może być pusty).
    //   Źródło bez odcinków stoi do końca sceny; scena z samych takich źródeł trwa 0 s - wtedy dodaj postój.
    // - Kolumny rozpoznawane po nagłówku (kolejność dowolna, wielkość liter bez znaczenia).
    // - Liczby z przecinkiem (polski Excel) albo kropką. Wiersze puste i zaczynające się od "#" są pomijane.
    // - Plik musi być w UTF-8 (w Excelu: "CSV UTF-8"), inaczej polskie litery w nagłówkach się psują.
    public static class SceneCsvReader
    {
        private const char Separator = ';';
        private const string SourcesSection = "Źródła";
        private const string PathsSection = "Ścieżki";

        private static readonly string[] SourceColumns = { "Nazwa", "Plik", "X", "Z", "Start", "Głośność", "Pętla", "ReferenceDistance" };
        private static readonly string[] RequiredSourceColumns = { "Nazwa", "Plik", "X", "Z", "Start" };
        private static readonly string[] PathColumns = { "Nazwa", "Kierunek", "Prędkość", "Koniec" };

        // Scena z pliku CSV; nazwa sceny = nazwa pliku bez rozszerzenia. Błąd = InvalidDataException z numerem wiersza.
        public static Scene Load(string csvPath)
        {
            string[] lines;
            try
            {
                // throwOnInvalidBytes: plik zapisany w innym kodowaniu (np. "CSV" w polskim Excelu = Windows-1250)
                // daje czytelny błąd zamiast zepsutych liter i niezrozumiałego "brak kolumny"
                lines = File.ReadAllLines(csvPath, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true));
            }
            catch (DecoderFallbackException)
            {
                throw new InvalidDataException($"Plik {Path.GetFileName(csvPath)} nie jest zapisany w UTF-8. W Excelu wybierz: Zapisz jako → \"CSV UTF-8 (rozdzielany przecinkami)\".");
            }

            var scene = new Scene { Name = Path.GetFileNameWithoutExtension(csvPath) };
            var sourcesByName = new Dictionary<string, Source>(StringComparer.OrdinalIgnoreCase);

            string? section = null;
            Dictionary<string, int>? header = null;

            for (int i = 0; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string[] fields = SplitLine(lines[i]);

                // Excel dopisuje średniki także do pustych wierszy (";;;;"), więc "pusty" = wszystkie pola puste
                if (fields.All(f => f.Length == 0) || fields[0].StartsWith('#'))
                    continue;

                if (IsSectionTitle(fields, SourcesSection) || IsSectionTitle(fields, PathsSection))
                {
                    section = fields[0];
                    header = null;
                    continue;
                }

                if (section == null)
                    throw new InvalidDataException($"Wiersz {lineNumber}: przed danymi musi być wiersz \"{SourcesSection}\" albo \"{PathsSection}\".");

                bool isSources = section.Equals(SourcesSection, StringComparison.OrdinalIgnoreCase);

                // Pierwszy wiersz po tytule sekcji to nagłówek z nazwami kolumn
                if (header == null)
                {
                    header = ReadHeader(fields, lineNumber, isSources ? SourceColumns : PathColumns,
                                        isSources ? RequiredSourceColumns : PathColumns);
                    continue;
                }

                if (isSources)
                {
                    var source = ReadSource(fields, header, lineNumber);
                    if (!sourcesByName.TryAdd(source.Name, source))
                        throw new InvalidDataException($"Wiersz {lineNumber}: źródło \"{source.Name}\" jest już zdefiniowane - nazwy muszą być różne.");
                    scene.AddSource(source);
                }
                else
                {
                    ReadSegment(fields, header, lineNumber, sourcesByName);
                }
            }

            if (scene.Sources.Count == 0)
                throw new InvalidDataException($"Plik {Path.GetFileName(csvPath)} nie zawiera żadnego źródła (sekcja \"{SourcesSection}\").");

            scene.Validate();
            return scene;
        }

        // Podział wiersza po średnikach; Excel otacza cudzysłowami pola ze znakami specjalnymi - zdejmujemy je
        private static string[] SplitLine(string line)
        {
            return line.Split(Separator)
                       .Select(f => f.Trim())
                       .Select(f => f.Length >= 2 && f.StartsWith('"') && f.EndsWith('"') ? f[1..^1].Replace("\"\"", "\"").Trim() : f)
                       .ToArray();
        }

        private static bool IsSectionTitle(string[] fields, string title)
        {
            return fields[0].Equals(title, StringComparison.OrdinalIgnoreCase) && fields.Skip(1).All(f => f.Length == 0);
        }

        // Nazwa kolumny -> indeks pola; nieznane kolumny są błędem (literówka w nagłówku nie zostanie cicho pominięta)
        private static Dictionary<string, int> ReadHeader(string[] fields, int lineNumber, string[] known, string[] required)
        {
            var header = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < fields.Length; i++)
            {
                if (fields[i].Length == 0)
                    continue;
                string? column = known.FirstOrDefault(k => k.Equals(fields[i], StringComparison.OrdinalIgnoreCase));
                if (column == null)
                    throw new InvalidDataException($"Wiersz {lineNumber}: nieznana kolumna \"{fields[i]}\". Dozwolone: {string.Join(", ", known)}.");
                if (!header.TryAdd(column, i))
                    throw new InvalidDataException($"Wiersz {lineNumber}: kolumna \"{column}\" występuje dwa razy.");
            }

            var missing = required.Where(r => !header.ContainsKey(r)).ToList();
            if (missing.Count > 0)
                throw new InvalidDataException($"Wiersz {lineNumber}: brak kolumn: {string.Join(", ", missing)}.");
            return header;
        }

        private static Source ReadSource(string[] fields, Dictionary<string, int> header, int lineNumber)
        {
            string name = RequiredText(fields, header, "Nazwa", lineNumber);
            string file = RequiredText(fields, header, "Plik", lineNumber);

            // Ścieżka względna wobec katalogu roboczego = katalogu programu, tak jak w scenach JSON
            if (!File.Exists(file))
                throw new InvalidDataException($"Wiersz {lineNumber}: nie znaleziono pliku dźwiękowego \"{file}\".");

            var start = new MovementPoint
            {
                Position = new Vector3(RequiredNumber(fields, header, "X", lineNumber), 0f, RequiredNumber(fields, header, "Z", lineNumber)),
                Time = RequiredNumber(fields, header, "Start", lineNumber)
            };

            // Wartości domyślne pól opcjonalnych biorą się z klasy Source - te same co dla JSON
            var source = new Source { Name = name, SoundFilePath = file, Path = new List<MovementPoint> { start } };
            if (OptionalText(fields, header, "Głośność") is string gain)
                source.Gain = ParseNumber(gain, "Głośność", lineNumber);
            if (OptionalText(fields, header, "ReferenceDistance") is string reference)
                source.ReferenceDistance = ParseNumber(reference, "ReferenceDistance", lineNumber);
            if (OptionalText(fields, header, "Pętla") is string loop)
                source.Loop = ParseYesNo(loop, lineNumber);
            return source;
        }

        private static void ReadSegment(string[] fields, Dictionary<string, int> header, int lineNumber, Dictionary<string, Source> sourcesByName)
        {
            string name = RequiredText(fields, header, "Nazwa", lineNumber);
            if (!sourcesByName.TryGetValue(name, out var source))
                throw new InvalidDataException($"Wiersz {lineNumber}: odcinek dla nieznanego źródła \"{name}\" (brak go w sekcji \"{SourcesSection}\").");

            float speed = RequiredNumber(fields, header, "Prędkość", lineNumber);
            float endTime = RequiredNumber(fields, header, "Koniec", lineNumber);
            // Przy postoju (prędkość 0) kierunek nic nie zmienia, więc może zostać pusty
            float direction = speed == 0f && OptionalText(fields, header, "Kierunek") == null
                ? 0f
                : RequiredNumber(fields, header, "Kierunek", lineNumber);
            try
            {
                PathBuilder.AddSegment(source.Path, direction, speed, endTime);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidDataException($"Wiersz {lineNumber}, źródło \"{name}\": {ex.Message}");
            }
        }

        // Pole z kolumny; null, gdy kolumny nie ma w nagłówku, wiersz jest krótszy albo pole jest puste
        private static string? OptionalText(string[] fields, Dictionary<string, int> header, string column)
        {
            if (!header.TryGetValue(column, out int index) || index >= fields.Length || fields[index].Length == 0)
                return null;
            return fields[index];
        }

        private static string RequiredText(string[] fields, Dictionary<string, int> header, string column, int lineNumber)
        {
            return OptionalText(fields, header, column)
                ?? throw new InvalidDataException($"Wiersz {lineNumber}: puste pole \"{column}\".");
        }

        private static float RequiredNumber(string[] fields, Dictionary<string, int> header, string column, int lineNumber)
        {
            return ParseNumber(RequiredText(fields, header, column, lineNumber), column, lineNumber);
        }

        // Przecinek albo kropka jako separator dziesiętny
        private static float ParseNumber(string text, string column, int lineNumber)
        {
            if (!float.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out float value) || !float.IsFinite(value))
                throw new InvalidDataException($"Wiersz {lineNumber}, kolumna \"{column}\": \"{text}\" nie jest liczbą.");
            return value;
        }

        private static bool ParseYesNo(string text, int lineNumber)
        {
            if (text.Equals("tak", StringComparison.OrdinalIgnoreCase)) return true;
            if (text.Equals("nie", StringComparison.OrdinalIgnoreCase)) return false;
            throw new InvalidDataException($"Wiersz {lineNumber}, kolumna \"Pętla\": \"{text}\" - wpisz tak albo nie.");
        }
    }
}
