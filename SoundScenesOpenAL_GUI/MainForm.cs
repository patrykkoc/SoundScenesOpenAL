using SoundScenesOpenAL_Library;
using SoundScenesOpenAL_Library.Audio;
using SoundScenesOpenAL_Library.Import;
using SoundScenesOpenAL_Library.Models;
using System.Xml.Serialization;

namespace SoundScenesOpenAL_GUI
{
    public partial class MainForm : Form
    {
        private Scene _scene;
        private ScenePlayer _scenePlayer;

        // Plik, z którego wczytano scenę - tu zapisuje "Zapisz"; null = nowa scena, jeszcze bez pliku
        private string? _scenePath;

        // Czy scena ma zmiany z edytora (dodanie/edycja/usunięcie źródła), których nie zapisano do pliku.
        // Ustawiane na false przy wczytaniu, nowej scenie i udanym zapisie; widoczne w tytule okna jako "nie zapisano"
        private bool _hasUnsavedChanges;

        // Katalog scen w folderze programu - początkowy katalog okien wczytywania i zapisu
        private static readonly string ScenesDirectory = FindScenesDirectory();

        // Plik solucji, po którym poznajemy folder projektu
        private const string SolutionFileName = "SoundScenesOpenAL.sln";

        // Gdzie wczytywać i zapisywać sceny.
        // Przy pracy nad kodem program działa z bin\..., a każdy build kopiuje tam sceny z folderu projektu
        // (CopyToOutputDirectory=Always) i nadpisuje zapis z GUI. Dlatego, jeśli nad folderem programu jest folder
        // projektu (z plikiem .sln), używamy jego Resources\Sceny - zapis trafia do oryginału i przetrwa build.
        // Bez folderu projektu (gotowy program) zostaje Resources\Sceny obok exe - tam nikt niczego nie nadpisuje.
        // Ścieżki WAV w scenach nadal liczone są od folderu exe (katalog roboczy, Program.cs), gdzie są kopie WAV.
        private static string FindScenesDirectory()
        {
            string exeScenes = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Sceny");
            for (var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory); dir != null; dir = dir.Parent)
            {
                string projectScenes = Path.Combine(dir.FullName, "Resources", "Sceny");
                if (File.Exists(Path.Combine(dir.FullName, SolutionFileName)) && Directory.Exists(projectScenes))
                    return projectScenes;
            }
            return exeScenes;
        }

        // Czy scena gra - tylko wtedy klawisze sterują słuchaczem (ustawiane w setPlaybackButtons)
        private bool _isPlaying;

        // Czy scena jest spauzowana (stan przycisków; samą pauzę wykonuje wątek odtwarzania w ciągu ~50 ms)
        private bool _isPaused;

        // Wątek odtwarzania - przy zamykaniu okna czekamy, aż zwolni źródła i urządzenie OpenAL
        private Task _playTask;

        // Pętla odtwarzania sprawdza Stop co 50 ms, potem zwalnia źródła i urządzenie - zwykle trwa to ułamek sekundy.
        // Limit tylko na wypadek zawieszenia, żeby okno zawsze dało się zamknąć.
        private static readonly TimeSpan CloseWaitLimit = TimeSpan.FromSeconds(2);


        public MainForm()
        {
            InitializeComponent();

            // Start dostępny dopiero po wczytaniu sceny
            toolStripButtonStart.Enabled = false;
            toolStripButtonStop.Enabled = false;
            uruchomSceneToolStripMenuItem.Enabled = false;
            zatrzymajSceneToolStripMenuItem.Enabled = false;
            toolStripButtonPause.Enabled = false;
            pauzaToolStripMenuItem.Enabled = false;
            openDefaultScene();

            FormClosing += MainForm_FormClosing;
        }

        // Zamknięcie okna w trakcie odtwarzania: zatrzymaj scenę i poczekaj na sprzątanie OpenAL,
        // zamiast zostawiać wątek odtwarzania działający po zamknięciu okna
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _scenePlayer?.Stop();
            _playTask?.Wait(CloseWaitLimit);
        }

        private void zamknijToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Close();
        }



        private void jSONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Pliki sceny (*.json)|*.json|Wszystkie pliki (*.*)|*.*";
            openFileDialog.Title = "Wybierz plik sceny";
            openFileDialog.InitialDirectory = ScenesDirectory;



            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Wczytanie nowej sceny zatrzymuje odtwarzanie poprzedniej
                _scenePlayer?.Stop();

                // Błędny plik daje komunikat zamiast awarii programu; poprzednia scena zostaje wczytana.
                // Scena przypisywana dopiero po udanym wczytaniu - błąd nie zostawia w _scene pustej sceny.
                try
                {
                    _scene = Scene.LoadFromJson(openFileDialog.FileName);
                    _scenePath = openFileDialog.FileName;
                    _hasUnsavedChanges = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Nie udało się wczytać sceny:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // MessageBox.Show($"Wczytano scenę: {_scene.Name}", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Bez żadnej wczytanej sceny Start zostaje wyłączony
                if (_scene != null)
                    setPlaybackButtons(isPlaying: false);
                refreshSourceList();
            }
        }

        // Scena z arkusza CSV (SceneCsvReader). Nie ma jeszcze pliku JSON, więc "Zapisz" zapyta o nazwę.
        private void cSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Arkusz sceny (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
            openFileDialog.Title = "Wybierz plik CSV ze sceną";
            openFileDialog.InitialDirectory = ScenesDirectory;

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            _scenePlayer?.Stop();

            // Jak przy JSON: błąd = komunikat, poprzednia scena zostaje
            try
            {
                _scene = SceneCsvReader.Load(openFileDialog.FileName);
                _scenePath = null;
                _hasUnsavedChanges = false;
                statusLabel.Text = $"Wczytano z CSV: {_scene.Sources.Count} źródeł, {_scene.Duration:0.#} s. Zapisz jako JSON: Ctrl+S.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się wczytać sceny z CSV:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (_scene != null)
                setPlaybackButtons(isPlaying: false);
            refreshSourceList();
        }

        private void uruchomSceneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStripButtonStart.PerformClick();
        }

        private void zatrzymajSceneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStripButtonStop.PerformClick();
        }

        private void toolStripButtonStart_Click(object sender, EventArgs e)
        {
            // Request to START playback
            if (_scene == null)
            {
                MessageBox.Show("Brak wczytanej sceny. Użyj Wczytaj najpierw.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Stwórz player i uruchom; HRTF włączony jak w konsoli - sceny mają być binauralne
            var player = new ScenePlayer(_scene, HrtfMode.Enabled);
            _scenePlayer = player;
            setPlaybackButtons(isPlaying: true);

            _playTask = Task.Run(() =>
            {
                try
                {
                    player.Play();
                }
                catch (Exception ex)
                {
                    BeginInvoke(() =>
                    {
                        MessageBox.Show($"Błąd odtwarzania sceny: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    });
                }
                finally
                {
                    // Przywróć UI na wątku GUI po końcu sceny (także naturalnym, bez Stop).
                    // Tylko bieżący player - stary, zakończony po szybkim Stop->Start, nie może nadpisać przycisków nowego.
                    BeginInvoke(() =>
                    {
                        if (_scenePlayer == player)
                            setPlaybackButtons(isPlaying: false);
                    });
                }
            });
        }


        private void toolStripButtonStop_Click(object sender, EventArgs e)
        {
            _scenePlayer?.Stop();
            setPlaybackButtons(isPlaying: false);
        }

        // Pauza i wznowienie jednym przyciskiem / pozycją menu (F6, spacja w trakcie odtwarzania)
        private void pauzaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!_isPlaying || _scenePlayer == null)
                return;

            bool pause = !_isPaused;
            if (pause)
                _scenePlayer.Pause();
            else
                _scenePlayer.Resume();
            setPauseView(pause);
        }

        // Ten sam stan na przycisku, w menu i w pasku stanu: w pauzie ikona Play i napis "Wznów"
        private void setPauseView(bool paused)
        {
            _isPaused = paused;
            string text = paused ? "Wznów" : "Pauza";
            toolStripButtonPause.Image = paused ? Properties.Resources.Play : Properties.Resources.Pause;
            toolStripButtonPause.Text = text;
            toolStripButtonPause.ToolTipText = $"{text} (F6, spacja)";
            pauzaToolStripMenuItem.Text = text;
            statusLabel.Text = paused ? "Pauza - F6 albo spacja wznawia odtwarzanie." : "";
        }

        // Scena gra: Start wyłączony, Stop włączony; nie gra: odwrotnie.
        // Menu ma zawsze ten sam stan co pasek - nieaktywne pozycje są wyszarzone, nie ukryte.
        private void setPlaybackButtons(bool isPlaying)
        {
            _isPlaying = isPlaying;
            toolStripButtonStart.Enabled = !isPlaying;
            toolStripButtonStop.Enabled = isPlaying;
            uruchomSceneToolStripMenuItem.Enabled = !isPlaying;
            zatrzymajSceneToolStripMenuItem.Enabled = isPlaying;
            toolStripButtonPause.Enabled = isPlaying;
            pauzaToolStripMenuItem.Enabled = isPlaying;
            // Nowe odtwarzanie i koniec sceny (także Stop w pauzie) zaczynają bez pauzy
            if (_isPaused)
                setPauseView(false);

            // Tworzenie i zapis sceny tylko, gdy nic nie gra
            nowaScenaToolStripMenuItem.Enabled = !isPlaying;
            zapiszToolStripMenuItem.Enabled = !isPlaying;
            zapiszJakoToolStripMenuItem.Enabled = !isPlaying;
            // Dodanie źródła zmienia listę źródeł, którą czyta wątek odtwarzania
            dodajZrodloToolStripMenuItem.Enabled = !isPlaying;

            // Kursor nad planszą zależy od trybu edycji i od tego, czy scena gra
            updateEditModeView();
        }

        // Pusta scena: bez źródeł, słuchacz w (0, 0, 0) patrzący w -Z (wartości domyślne Listener)
        private void nowaScenaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scene = new Scene { Name = "Nowa scena" };
            _scenePath = null;
            _hasUnsavedChanges = false;
            setPlaybackButtons(isPlaying: false);
            refreshSourceList();
        }

        // Zapis do pliku, z którego scena pochodzi; nowa scena nie ma pliku, więc pyta o nazwę jak "Zapisz jako"
        private void zapiszToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_scenePath == null)
                zapiszJakoToolStripMenuItem_Click(sender, e);
            else
                saveScene(_scenePath);
        }

        private void zapiszJakoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_scene == null)
                return;

            using var saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Pliki sceny (*.json)|*.json";
            saveFileDialog.Title = "Zapisz scenę jako";
            saveFileDialog.InitialDirectory = ScenesDirectory;
            // Scena bez pliku (nowa albo z CSV) - podpowiedź z nazwy sceny, np. "wzor_sceny.json"
            saveFileDialog.FileName = _scenePath != null ? Path.GetFileName(_scenePath) : _scene.Name + ".json";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            // Nowa scena dostaje nazwę z nazwy pliku - pod tą nazwą konsola pokazuje ją na liście scen
            if (_scenePath == null)
                _scene.Name = Path.GetFileNameWithoutExtension(saveFileDialog.FileName);

            saveScene(saveFileDialog.FileName);
        }

        // Sprawdzenie i zapis; błąd daje komunikat, a scena w programie zostaje bez zmian
        private void saveScene(string path)
        {
            if (_scene == null)
                return;

            try
            {
                _scene.Validate();
                _scene.SaveToJson(path);
                _scenePath = path;
                _hasUnsavedChanges = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się zapisać sceny:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Także po błędzie: "Zapisz jako" zmienia nazwę nowej sceny jeszcze przed zapisem
            updateTitle();
        }

        // Nazwa programu bez sceny - tytuł okna z Designera
        private const string AppTitle = "SoundScenesGUI";

        // Tytuł okna: nazwa sceny i plik, z którego pochodzi, np. "07_przejscie (07_przejscie.json) – SoundScenesGUI".
        // Scena bez pliku (nowa albo z CSV) ma dopisek "bez pliku"; po zmianach z edytora dochodzi "nie zapisano",
        // które znika po udanym zapisie. Tytuł widać na pasku zadań, czyta go też czytnik ekranu
        private void updateTitle()
        {
            if (_scene == null)
            {
                Text = AppTitle;
                return;
            }
            string file = _scenePath != null ? Path.GetFileName(_scenePath) : "bez pliku";
            string unsaved = _hasUnsavedChanges ? " – nie zapisano" : "";
            Text = $"{_scene.Name} ({file}){unsaved} – {AppTitle}";
        }

        // Zmiana sceny w edytorze (dodanie, edycja, usunięcie źródła): oznaczenie "nie zapisano" w tytule
        private void markSceneChanged()
        {
            _hasUnsavedChanges = true;
            updateTitle();
        }

        // Sterowanie słuchaczem z klawiatury, te same klawisze co w konsoli.
        // ProcessCmdKey, a nie KeyDown: strzałki są w WinForms klawiszami nawigacji (przenoszą fokus między
        // kontrolkami) i nie docierają do KeyDown formularza. Tutaj formularz dostaje je przed kontrolkami.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Poza odtwarzaniem i przy otwartym menu klawisze działają normalnie (np. strzałki i Esc w menu)
            if (!_isPlaying || _scenePlayer == null || isMenuOpen())
                return base.ProcessCmdKey(ref msg, keyData);

            var listener = _scenePlayer.ListenerControl;
            // keyData zawiera też modyfikatory - np. Shift+Spacja czy Ctrl+W nie pasują do żadnego przypadku
            switch (keyData)
            {
                case Keys.Escape:
                    toolStripButtonStop.PerformClick();
                    return true;
                case Keys.Space:
                    pauzaToolStripMenuItem_Click(this, EventArgs.Empty);
                    return true;
                case Keys.W:
                case Keys.Up:
                    listener.MoveForward(ListenerControl.StepMetres);
                    return true;
                case Keys.S:
                case Keys.Down:
                    listener.MoveForward(-ListenerControl.StepMetres);
                    return true;
                case Keys.D:
                    listener.MoveRight(ListenerControl.StepMetres);
                    return true;
                case Keys.A:
                    listener.MoveRight(-ListenerControl.StepMetres);
                    return true;
                case Keys.Right:
                    listener.Turn(ListenerControl.TurnDegrees);
                    return true;
                case Keys.Left:
                    listener.Turn(-ListenerControl.TurnDegrees);
                    return true;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        // Czy rozwinięte jest któreś menu na pasku menu
        private bool isMenuOpen()
        {
            return menuStrip1.Items.OfType<ToolStripMenuItem>().Any(item => item.DropDown.Visible);
        }

        private void openDefaultScene()
        {
            string defaultScenePath = Path.Combine(ScenesDirectory, "scene_test.json");
            if (File.Exists(defaultScenePath))
            {
                // Uszkodzona scena domyślna: komunikat i program działa dalej bez sceny (można wczytać inną)
                try
                {
                    _scene = Scene.LoadFromJson(defaultScenePath);
                    _scenePath = defaultScenePath;
                    _hasUnsavedChanges = false;
                    setPlaybackButtons(isPlaying: false);
                    refreshSourceList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Nie udało się wczytać domyślnej sceny:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Nie znaleziono domyślnej sceny.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
