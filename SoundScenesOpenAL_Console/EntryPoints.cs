using SoundScenesOpenAL_Library;
using SoundScenesOpenAL_Library.Audio;
using SoundScenesOpenAL_Library.Import;
using SoundScenesOpenAL_Library.Models;

namespace SoundScenesOpenAL_Console
{
    public class EntryPoints
    {
        // Ścieżki względem katalogu roboczego (katalog wyjściowy programu)
        private const string ScenesDirectory = "Resources/Sceny";

        // Pozycja menu: plik sceny i opis wyświetlany użytkownikowi
        private record SceneEntry(string Path, string Label);

        // Tryb HRTF dla kolejnych odtwarzań; przełączany w menu klawiszem "h".
        // Domyślnie włączony - sceny mają być binauralne.
        private static HrtfMode _hrtfMode = HrtfMode.Enabled;

        public static void Main(string[] args)
        {
            // Ścieżki scen i dźwięków są względne - katalog roboczy = folder programu,
            // żeby działało niezależnie od tego, skąd uruchomiono .exe
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);

            while (true)
            {
                var scenes = FindScenes();

                Console.WriteLine();
                Console.WriteLine("=== SoundScenesOpenAL - demo ===");
                for (int i = 0; i < scenes.Count; i++)
                    Console.WriteLine($"{i + 1}. {scenes[i].Label}");
                Console.WriteLine($"h. HRTF: {DescribeMode(_hrtfMode)} (zmień)");
                Console.WriteLine("c. Wczytaj scenę z CSV i zapisz jako JSON");
                Console.WriteLine("e. Zapisz scenę do pliku WAV");
                Console.WriteLine("0. Wyjście");
                Console.Write("Wybierz scenę: ");

                // null = koniec strumienia wejścia (np. przekierowane wejście)
                string? input = Console.ReadLine();
                if (input == null || input.Trim() == "0")
                    return;

                if (input.Trim().Equals("h", StringComparison.OrdinalIgnoreCase))
                {
                    _hrtfMode = NextMode(_hrtfMode);
                    continue;
                }

                if (input.Trim().Equals("c", StringComparison.OrdinalIgnoreCase))
                {
                    ImportCsv();
                    continue;
                }

                if (input.Trim().Equals("e", StringComparison.OrdinalIgnoreCase))
                {
                    ExportWav(scenes);
                    continue;
                }

                if (!int.TryParse(input, out int choice) || choice < 1 || choice > scenes.Count)
                {
                    Console.WriteLine("Nieprawidłowy wybór.");
                    continue;
                }

                try
                {
                    var scene = Scene.LoadFromJson(scenes[choice - 1].Path);
                    PlayWithProgress(scene);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Błąd: {ex.Message}");
                }
            }
        }

        // Wszystkie pliki .json z katalogu scen; nazwa i czas trwania czytane z pliku
        private static List<SceneEntry> FindScenes()
        {
            var entries = new List<SceneEntry>();
            if (!Directory.Exists(ScenesDirectory))
                return entries;

            foreach (var path in Directory.GetFiles(ScenesDirectory, "*.json").OrderBy(p => p))
            {
                try
                {
                    var scene = Scene.LoadFromJson(path);
                    entries.Add(new SceneEntry(path, $"{scene.Name} ({scene.Duration:0.#} s)"));
                }
                catch (Exception ex)
                {
                    // Błędna scena zostaje na liście - wybranie jej pokaże powód błędu
                    entries.Add(new SceneEntry(path, $"{Path.GetFileName(path)} (błąd: {ex.Message})"));
                }
            }
            return entries;
        }

        // Scena z pliku CSV zapisana jako JSON w katalogu scen (ta sama nazwa pliku) - potem jest na liście scen.
        // Plik CSV: numer z listy plików .csv w katalogu scen albo pełna ścieżka.
        private static void ImportCsv()
        {
            var csvFiles = Directory.Exists(ScenesDirectory)
                ? Directory.GetFiles(ScenesDirectory, "*.csv").OrderBy(p => p).ToList()
                : new List<string>();

            Console.WriteLine();
            Console.WriteLine("Pliki CSV w katalogu scen:");
            for (int i = 0; i < csvFiles.Count; i++)
                Console.WriteLine($"{i + 1}. {Path.GetFileName(csvFiles[i])}");
            Console.Write("Numer pliku albo pełna ścieżka do pliku CSV (Enter = powrót): ");

            string? input = Console.ReadLine()?.Trim().Trim('"');
            if (string.IsNullOrEmpty(input))
                return;

            string csvPath = int.TryParse(input, out int choice) && choice >= 1 && choice <= csvFiles.Count
                ? csvFiles[choice - 1]
                : input;

            try
            {
                var scene = SceneCsvReader.Load(csvPath);
                string jsonPath = Path.Combine(ScenesDirectory, Path.GetFileNameWithoutExtension(csvPath) + ".json");

                if (File.Exists(jsonPath))
                {
                    Console.Write($"Scena {Path.GetFileName(jsonPath)} już istnieje. Nadpisać? (t/n): ");
                    if (!string.Equals(Console.ReadLine()?.Trim(), "t", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Nie zapisano.");
                        return;
                    }
                }

                Directory.CreateDirectory(ScenesDirectory);
                scene.SaveToJson(jsonPath);
                Console.WriteLine($"Zapisano scenę {Path.GetFileName(jsonPath)}: {scene.Sources.Count} źródeł, {scene.Duration:0.#} s. Jest teraz na liście scen.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd: {ex.Message}");
            }
        }

        // Scena z listy zapisana do pliku WAV obok pliku sceny (ta sama nazwa, rozszerzenie .wav).
        // Nic nie gra przez głośniki - OpenAL renderuje scenę prosto do pliku, HRTF zawsze włączony.
        private static void ExportWav(List<SceneEntry> scenes)
        {
            Console.Write("Numer sceny do zapisu jako WAV (Enter = powrót): ");
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
                return;

            if (!int.TryParse(input, out int choice) || choice < 1 || choice > scenes.Count)
            {
                Console.WriteLine("Nieprawidłowy wybór.");
                return;
            }

            string scenePath = scenes[choice - 1].Path;
            string wavPath = Path.ChangeExtension(scenePath, ".wav");

            try
            {
                var scene = Scene.LoadFromJson(scenePath);

                if (File.Exists(wavPath))
                {
                    Console.Write($"Plik {Path.GetFileName(wavPath)} już istnieje. Nadpisać? (t/n): ");
                    if (!string.Equals(Console.ReadLine()?.Trim(), "t", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Nie zapisano.");
                        return;
                    }
                }

                Console.WriteLine($"Zapisywanie: {scene.Name} ({scene.Duration:0.#} s)...");

                // Postęp co 10%: krótko, czytelnie także dla czytnika ekranu.
                // Report wołane synchronicznie w tym samym wątku (nie Progress<T>, który przenosi wywołania do puli wątków)
                int lastTenth = 0;
                var progress = new SyncProgress(fraction =>
                {
                    int tenth = (int)(fraction * 10);
                    if (tenth > lastTenth && tenth < 10)
                    {
                        lastTenth = tenth;
                        Console.WriteLine($"{tenth * 10}%");
                    }
                });

                var hrtfStatus = SceneWavExporter.Export(scene, wavPath, progress);
                Console.WriteLine($"Zapisano {wavPath} (44 100 Hz, 16 bitów, stereo). HRTF: {DescribeStatus(hrtfStatus)}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd: {ex.Message}");
            }
        }

        private sealed class SyncProgress(Action<double> report) : IProgress<double>
        {
            public void Report(double value) => report(value);
        }

        // Odtwarzanie w osobnym wątku; postęp w jednej linii, klawisze sterują słuchaczem, Esc zatrzymuje scenę
        private static void PlayWithProgress(Scene scene)
        {
            var player = new ScenePlayer(scene, _hrtfMode);
            Exception? playError = null;
            var playThread = new Thread(() =>
            {
                try { player.Play(); }
                catch (Exception ex) { playError = ex; }
            });

            Console.WriteLine($"Odtwarzanie: {scene.Name}.");
            Console.WriteLine("W / strzałka w górę - krok do przodu, S / strzałka w dół - krok do tyłu, A / D - krok w bok,");
            Console.WriteLine("strzałka w lewo / w prawo - obrót głowy, spacja - pauza / wznowienie, Esc - zatrzymanie.");
            playThread.Start();

            bool stopped = false;
            var listener = player.ListenerControl;
            while (!playThread.Join(100))
            {
                // while, nie if: obsłużone są wszystkie klawisze zebrane od poprzedniego sprawdzenia.
                // KeyAvailable nie działa przy przekierowanym wejściu
                while (!Console.IsInputRedirected && Console.KeyAvailable)
                {
                    switch (Console.ReadKey(intercept: true).Key)
                    {
                        case ConsoleKey.Escape:
                            player.Stop();
                            stopped = true;
                            break;
                        case ConsoleKey.Spacebar:
                            player.TogglePause();
                            break;
                        case ConsoleKey.W:
                        case ConsoleKey.UpArrow:
                            listener.MoveForward(ListenerControl.StepMetres);
                            break;
                        case ConsoleKey.S:
                        case ConsoleKey.DownArrow:
                            listener.MoveForward(-ListenerControl.StepMetres);
                            break;
                        case ConsoleKey.D:
                            listener.MoveRight(ListenerControl.StepMetres);
                            break;
                        case ConsoleKey.A:
                            listener.MoveRight(-ListenerControl.StepMetres);
                            break;
                        case ConsoleKey.RightArrow:
                            listener.Turn(ListenerControl.TurnDegrees);
                            break;
                        case ConsoleKey.LeftArrow:
                            listener.Turn(-ListenerControl.TurnDegrees);
                            break;
                        // Pozostałe klawisze są ignorowane - przypadkowe wciśnięcie nie przerywa sceny
                    }
                }

                // Faktyczny stan HRTF w linii postępu - znany dopiero po otwarciu urządzenia w wątku odtwarzania
                string hrtf = player.DeviceOpened ? $" | HRTF: {DescribeStatus(player.HrtfStatus)}" : "";
                var position = listener.Position;
                string pose = $" | x = {position.X,5:0.00} z = {position.Z,5:0.00} kąt = {listener.YawDegrees,4:0}°";
                string paused = player.IsPaused ? " | PAUZA" : "";
                string line = $"t = {player.CurrentTime,5:0.0} / {scene.Duration:0.0} s{paused}{pose}{hrtf}";
                if (!Console.IsOutputRedirected)
                {
                    // Linia dokładnie na szerokość okna (bez ostatniej kolumny): dłuższa zawinęłaby się i "\r" nie wróciłby
                    // na jej początek, krótsza zostawiłaby końcówkę poprzedniej (np. po zmianie statusu HRTF)
                    int width = Console.WindowWidth - 1;
                    line = line.Length > width ? line[..width] : line.PadRight(width);
                }
                Console.Write("\r" + line);
            }
            Console.WriteLine();

            if (playError != null)
                Console.WriteLine($"Błąd odtwarzania: {playError.Message}");
            else
                Console.WriteLine(stopped ? "Zatrzymano." : "Koniec sceny.");
        }

        // Kolejność przełączania: domyślny -> włączony -> wyłączony -> domyślny
        private static HrtfMode NextMode(HrtfMode mode) => mode switch
        {
            HrtfMode.Default => HrtfMode.Enabled,
            HrtfMode.Enabled => HrtfMode.Disabled,
            _ => HrtfMode.Default
        };

        // Żądany tryb (to, o co prosimy OpenAL)
        private static string DescribeMode(HrtfMode mode) => mode switch
        {
            HrtfMode.Enabled => "włączony",
            HrtfMode.Disabled => "wyłączony",
            _ => "domyślny (decyduje OpenAL)"
        };

        // Faktyczny stan zgłoszony przez OpenAL (opisy wg specyfikacji SOFT_HRTF)
        private static string DescribeStatus(HrtfStatus? status) => status switch
        {
            null => "brak obsługi (urządzenie nie ma ALC_SOFT_HRTF)",
            HrtfStatus.Disabled => "wyłączony",
            HrtfStatus.Enabled => "włączony",
            HrtfStatus.Denied => "wyłączony (niedozwolony na urządzeniu)",
            HrtfStatus.Required => "włączony (wymagany przez urządzenie lub konfigurację)",
            HrtfStatus.HeadphonesDetected => "włączony automatycznie (wykryto słuchawki)",
            HrtfStatus.UnsupportedFormat => "wyłączony (wyjście nie jest stereo lub ma złą częstotliwość)",
            _ => $"nieznany status {(int)status}"
        };
    }
}
