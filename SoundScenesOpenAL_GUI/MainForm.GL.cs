using OpenTK.GLControl;
using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using System.Runtime.InteropServices;

namespace SoundScenesOpenAL_GUI
{
    public partial class MainForm
    {
        private GLControl _gl;
        private System.Windows.Forms.Timer _glTimer;
        private GlSceneRenderer _renderer = new GlSceneRenderer();

        // pola kamery
        private float _camYaw = 30f;      // stopnie
        private float _camPitch = 25f;    // stopnie
        // 46 m = dawne 70 m przybliżone o dwa ząbki kółka myszy (ząbek: Delta 120 * 0.1 = 12 m, patrz MouseWheel)
        private float _camDistance = 46f;
        private bool _dragging;
        // Przycisk, którym zaczęto obracanie (lewy albo środkowy) - obrót kończy puszczenie tego samego przycisku
        private MouseButtons _dragButton;
        private Point _lastMouse;

        // Kliknięty punkt podłogi, rysowany jako znacznik tylko na czas otwartego okienka "Dodaj źródło" (null = brak)
        private System.Numerics.Vector3? _pickMarker;

        // Nazwa i opis widoku 3D dla czytnika ekranu
        private const string GlViewAccessibleName = "Widok 3D sceny";
        private const string GlViewAccessibleDescription = "Tylko podgląd, obsługa myszą: obrót przeciąganiem, przybliżanie kółkiem.";

        // GetWindow: https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getwindow
        // GW_CHILD = 5 - pierwsze okno potomne (tu: okno GLFW, które GLControl tworzy w sobie)
        private const uint GW_CHILD = 5;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        // SetWindowTextW: https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-setwindowtextw
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowText(IntPtr hWnd, string lpString);

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            _gl = new GLControl(new GLControlSettings
            {
                API = ContextAPI.OpenGL,
                Profile = ContextProfile.Compatability, // potrzebne dla GL.Begin/End 
                NumberOfSamples = 4
            })
            {
                Dock = DockStyle.Fill,
                // Widok 3D ma w środku osobne okno natywne, które z fokusem przejmuje całą klawiaturę
                // (Tab, F5, Ctrl+S... nie docierają wtedy do formularza). Z klawiatury i tak nic się na nim nie robi,
                // więc nie dostaje fokusu - patrz focusSourceList
                TabStop = false,
                AccessibleName = GlViewAccessibleName,
                AccessibleDescription = GlViewAccessibleDescription
            };
            Controls.Add(_gl);
            // Dock.Fill na wierzchu kolejności: wypełnia miejsce, które zostaje po menu, pasku narzędzi i pasku stanu,
            // zamiast wchodzić pod nie (WinForms układa dokowane kontrolki od końca kolekcji Controls)
            _gl.BringToFront();
            // Czytnik ekranu (NVDA) czyta tytuł wewnętrznego okna GLFW - domyślnie "OpenTK Window".
            // GLControl 4.0.2 nie pozwala go ustawić, więc zmieniamy go przez WinAPI. Okno GLFW powstaje razem
            // z uchwytem kontrolki (_gl.Handle), więc już tu istnieje
            IntPtr nativeWindow = GetWindow(_gl.Handle, GW_CHILD);
            if (nativeWindow != IntPtr.Zero)
                SetWindowText(nativeWindow, GlViewAccessibleName);
            // Po starcie fokus na liście źródeł: działa Tab, skróty z menu i czytnik ekranu od razu czyta listę
            ActiveControl = listSources;
            // Zabezpieczenie, gdyby widok dostał fokus inną drogą. BeginInvoke - nie zmieniamy fokusu
            // w trakcie obsługi zdarzenia fokusu
            _gl.GotFocus += (_, _) => BeginInvoke(focusSourceList);

            _gl.Load += (_, __) =>
            {
                GL.ClearColor(0.08f, 0.08f, 0.1f, 1f);
                GL.Enable(EnableCap.DepthTest);
            };

            _gl.Paint += (_, __) =>
            {
                // w Paint przed wywołaniem renderer
                float t = _scenePlayer?.CurrentTime ?? 0f;
                // Źródło wybrane na liście wyróżnione na planszy (lista widoczna zawsze, także poza trybem edycji)
                var highlighted = selectedSource();
                _renderer.Render(_scene, currentListener(), t, _gl.ClientSize.Width, _gl.ClientSize.Height,
                                _camYaw, _camPitch, _camDistance, highlighted, _pickMarker);
                _gl.SwapBuffers();

               // GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
              //  _gl.SwapBuffers();
            };

            _glTimer = new System.Windows.Forms.Timer { Interval = 16 }; // ~60 FPS
            _glTimer.Tick += (_, __) => _gl.Invalidate();
            _glTimer.Start();

            // w OnLoad (po utworzeniu _gl):
            _gl.MouseDown += (s, e) =>
            {
                // Tryb edycji (poza odtwarzaniem): lewy klik wybiera punkt na planszy zamiast obracać kamerę
                // (nie w trakcie eksportu do WAV - scena nie może się wtedy zmienić)
                if (e.Button == MouseButtons.Left && isEditMode() && !_isPlaying)
                {
                    if (_exportCts != null)
                        return;
                    pickFloorPoint(e.Location);
                    return;
                }

                // Obracanie: lewy przycisk (poza trybem edycji) albo środkowy (zawsze, także w trybie edycji)
                if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Middle)
                    return;

                _dragging = true;
                _dragButton = e.Button;
                _lastMouse = e.Location;
            };
            _gl.MouseUp += (s, e) =>
            {
                if (e.Button == _dragButton)
                    _dragging = false;
                // Kliknięcie oddaje fokus oknu natywnemu widoku - zabieramy go z powrotem, żeby klawiatura dalej działała
                focusSourceList();
            };
            _gl.MouseMove += (s, e) =>
            {
                if (_dragging)
                {
                    var dx = e.X - _lastMouse.X;
                    var dy = e.Y - _lastMouse.Y;
                    _camYaw   += dx * 0.4f;
                    _camPitch -= dy * 0.4f;
                    _camPitch = Math.Clamp(_camPitch, -85f, 85f);
                    _lastMouse = e.Location;
                }
            };
            _gl.MouseWheel += (s, e) =>
            {
                _camDistance -= e.Delta * 0.1f;
                _camDistance = Math.Clamp(_camDistance, 10f, 300f);
            };
        }

        // Fokus na liście źródeł - jedynym miejscu okna obsługiwanym samą klawiaturą
        private void focusSourceList()
        {
            if (!listSources.Focused)
                listSources.Focus();
        }

        // Edycja → Lista źródeł (Ctrl+L): przejście do listy z dowolnego miejsca. Bez zaznaczenia czytnik ekranu
        // nie miałby czego przeczytać, więc wtedy zaznaczamy pierwsze źródło
        private void listaZrodelToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            focusSourceList();
            if (listSources.SelectedIndex < 0 && listSources.Items.Count > 0)
                listSources.SelectedIndex = 0;
        }

        // W trakcie odtwarzania słuchacz z ListenerControl (ruch z klawiatury), poza nim pozycja startowa ze sceny.
        // Ten sam słuchacz przy rysowaniu i przy klikaniu - kamera krąży wokół niego
        private SoundScenesOpenAL_Library.Models.Listener? currentListener()
        {
            return _isPlaying && _scenePlayer != null
                ? _scenePlayer.ListenerControl.ToListener()
                : _scene?.Listener;
        }

        // Tryb edycji ("Dodawanie źródeł myszą") przełączany z trzech miejsc: przycisk "Dodaj myszą" na pasku narzędzi,
        // menu Edycja i Ctrl+E.
        // Wspólna obsługa: drugi przełącznik dostaje ten sam stan (zmiana na tę samą wartość nie wywołuje zdarzenia ponownie).
        private void editMode_CheckedChanged(object? sender, EventArgs e)
        {
            bool on = sender == toolStripButtonEdit ? toolStripButtonEdit.Checked : trybEdycjiToolStripMenuItem.Checked;
            toolStripButtonEdit.Checked = on;
            trybEdycjiToolStripMenuItem.Checked = on;

            _dragging = false;
            statusLabel.Text = on
                ? "Kliknij na planszy, aby dodać źródło (obracanie kamery: środkowy przycisk myszy)."
                : "";
            updateEditModeView();
        }

        private bool isEditMode() => trybEdycjiToolStripMenuItem.Checked;

        // Widoczne oznaczenie trybu: pomarańczowa etykieta "DODAWANIE MYSZĄ" w pasku stanu i celownik nad planszą.
        // W trakcie odtwarzania klik obraca kamerę, więc wtedy zwykła strzałka. Wołane też z setPlaybackButtons.
        private void updateEditModeView()
        {
            editModeLabel.Visible = isEditMode();
            // Edytuj/Usuń zależą od odtwarzania (setPlaybackButtons woła tę metodę), nie od trybu edycji
            updateSourceButtons();
            // _gl powstaje w OnLoad, a setPlaybackButtons bywa wołane wcześniej (wczytanie sceny w konstruktorze)
            if (_gl != null)
                _gl.Cursor = isEditMode() && !_isPlaying ? Cursors.Cross : Cursors.Default;
        }

        // Kliknięty punkt na podłodze (tryb edycji) otwiera okienko "Dodaj źródło" z tym punktem jako pozycją startową
        private void pickFloorPoint(Point mouse)
        {
            if (_scene == null)
            {
                statusLabel.Text = "Brak sceny - utwórz nową (Ctrl+N) albo wczytaj istniejącą (Ctrl+O).";
                return;
            }

            if (!_renderer.TryPickFloor(currentListener(), mouse.X, mouse.Y, _gl.ClientSize.Width, _gl.ClientSize.Height,
                                        _camYaw, _camPitch, _camDistance, out var point))
            {
                statusLabel.Text = "Kliknięcie poza planszą (nad horyzontem) - wybierz punkt na podłodze.";
                return;
            }

            addSourceAt(point.X, point.Z);
        }

        // Edycja → Dodaj źródło (Ctrl+D): to samo okienko bez klikania na planszy, działa też poza trybem edycji
        // (obsługa samą klawiaturą). Pozycja startowa = X/Z słuchacza sceny, do zmiany w okienku.
        private void dodajZrodloToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (_scene == null)
            {
                statusLabel.Text = "Brak sceny - utwórz nową (Ctrl+N) albo wczytaj istniejącą (Ctrl+O).";
                return;
            }

            var listenerPosition = _scene.Listener.Position;
            addSourceAt(listenerPosition.X, listenerPosition.Z);
        }

        // Wspólne dla kliknięcia na planszy i menu: okienko "Dodaj źródło" z pozycją startową (x, z);
        // po OK źródło trafia do sceny (zapis: Plik → Zapisz)
        private void addSourceAt(float x, float z)
        {
            // Znacznik widoczny, dopóki okienko jest otwarte (timer odświeża planszę także w trakcie ShowDialog)
            // i przesuwa się razem ze zmianą X/Z w okienku; po OK źródło rysuje się już normalnie, po Anuluj nic nie zostaje.
            // Pozycja znacznika brana z pól, bo pole mogło przyciąć punkt startowy do swojego zakresu
            using var form = new AddSourceForm(x, z);
            form.StartPositionChanged += (_, _) => _pickMarker = new System.Numerics.Vector3(form.StartX, 0f, form.StartZ);
            DialogResult result;
            _pickMarker = new System.Numerics.Vector3(form.StartX, 0f, form.StartZ);
            try
            {
                result = form.ShowDialog(this);
            }
            finally
            {
                _pickMarker = null;
                // Po zamknięciu okienka fokus wraca tam, skąd je otwarto - przy kliknięciu na planszy byłby to widok 3D
                focusSourceList();
            }
            if (result != DialogResult.OK || form.CreatedSource == null)
                return;

            // Ta sama kontrola co przy wczytywaniu i zapisie; błędne źródło nie zostaje w scenie
            var source = form.CreatedSource;
            _scene.AddSource(source);
            try
            {
                _scene.Validate();
                statusLabel.Text = $"Dodano źródło \"{source.Name}\". Zapisz scenę: Ctrl+S.";
                refreshSourceList(source);
                markSceneChanged();
            }
            catch (Exception ex)
            {
                _scene.RemoveSource(source);
                MessageBox.Show($"Nie dodano źródła:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---- Lista źródeł (panel po prawej, widoczny zawsze) ----
        // Pozycja na liście = indeks w _scene.Sources (nazwy źródeł mogą się powtarzać, więc nie szukamy po nazwie).

        // Odświeżenie po każdej zmianie sceny (wczytanie, nowa scena, dodanie, edycja, usunięcie); select = źródło do zaznaczenia
        private void refreshSourceList(SoundScenesOpenAL_Library.Models.Source? select = null)
        {
            listSources.BeginUpdate();
            listSources.Items.Clear();
            if (_scene != null)
            {
                // Numer przed nazwą = numer rysowany przy punkcie źródła na planszy (GlSceneRenderer.DrawSourceNumber)
                for (int i = 0; i < _scene.Sources.Count; i++)
                    listSources.Items.Add($"{i + 1}. {_scene.Sources[i].Name}");
                if (select != null)
                    listSources.SelectedIndex = _scene.Sources.IndexOf(select);
            }
            listSources.EndUpdate();
            updateSourceButtons();
            // Wołane przy każdej zmianie sceny, więc tytuł okna zawsze pokazuje bieżącą scenę
            updateTitle();
        }

        private SoundScenesOpenAL_Library.Models.Source? selectedSource()
        {
            int index = listSources.SelectedIndex;
            return _scene != null && index >= 0 && index < _scene.Sources.Count ? _scene.Sources[index] : null;
        }

        // Edytować i usuwać można zawsze, gdy scena nie gra (bez włączania trybu edycji - obsługa samą klawiaturą) -
        // edycja i usuwanie zmieniają listę źródeł, którą czyta wątek odtwarzania.
        // Wspólny warunek dla przycisków, menu, podwójnego kliknięcia i klawiszy Enter/Delete
        private bool canChangeSources() => !_isPlaying && selectedSource() != null;

        // W trakcie odtwarzania i bez zaznaczenia przyciski są wyszarzone, a nie ukryte (jak pozostałe wyłączone polecenia).
        // Ten sam stan mają pozycje w menu Edycja i w menu kontekstowym listy
        private void updateSourceButtons()
        {
            bool enabled = canChangeSources();
            buttonEditSource.Enabled = enabled;
            buttonDeleteSource.Enabled = enabled;
            edytujZrodloToolStripMenuItem.Enabled = enabled;
            usunZrodloToolStripMenuItem.Enabled = enabled;
            edytujZrodloContextMenuItem.Enabled = enabled;
            usunZrodloContextMenuItem.Enabled = enabled;
        }

        // ListBox sam nie zaznacza elementu prawym przyciskiem - bez tego menu kontekstowe działałoby
        // na poprzednio zaznaczonym źródle, a nie na tym pod kursorem
        private void listSources_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;
            int index = listSources.IndexFromPoint(e.Location);
            if (index != ListBox.NoMatches)
                listSources.SelectedIndex = index;
        }

        private void listSources_SelectedIndexChanged(object? sender, EventArgs e)
        {
            updateSourceButtons();
        }

        // Enter lub E = Edytuj, Delete lub U = Usuń (jak przyciski pod listą; litery jak w menu kontekstowym,
        // ale bez jego otwierania). KeyData bez modyfikatorów, więc Alt+E dalej otwiera menu Edycja.
        // Menu kontekstowe (prawy przycisk, klawisz menu, Shift+F10) obsługuje sam ListBox przez ContextMenuStrip
        private void listSources_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter || e.KeyData == Keys.E)
                buttonEditSource_Click(sender, e);
            else if (e.KeyData == Keys.Delete || e.KeyData == Keys.U)
                buttonDeleteSource_Click(sender, e);
            else
                return;
            e.Handled = true;
            // bez tego litera trafiłaby jeszcze do ListBox jako wyszukiwanie pozycji po pierwszej literze
            e.SuppressKeyPress = true;
        }

        // To samo okienko co przy dodawaniu, wypełnione danymi źródła; po OK nowe źródło zastępuje stare w tym samym miejscu listy
        private void buttonEditSource_Click(object? sender, EventArgs e)
        {
            if (!canChangeSources())
                return;
            var old = selectedSource()!;

            using var form = new AddSourceForm(old);
            if (form.ShowDialog(this) != DialogResult.OK || form.CreatedSource == null)
                return;

            int index = _scene.Sources.IndexOf(old);
            var edited = form.CreatedSource;
            _scene.Sources[index] = edited;
            try
            {
                _scene.Validate();
                statusLabel.Text = $"Zmieniono źródło \"{edited.Name}\". Zapisz scenę: Ctrl+S.";
                refreshSourceList(edited);
                markSceneChanged();
            }
            catch (Exception ex)
            {
                _scene.Sources[index] = old;
                MessageBox.Show($"Nie zmieniono źródła:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteSource_Click(object? sender, EventArgs e)
        {
            if (!canChangeSources())
                return;
            var source = selectedSource()!;

            if (MessageBox.Show($"Usunąć źródło \"{source.Name}\"?", "Usuń źródło",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Po usunięciu zaznaczenie przechodzi na następne źródło (albo ostatnie), żeby można było usuwać po kolei
            int index = _scene.Sources.IndexOf(source);
            _scene.RemoveSource(source);
            var next = _scene.Sources.Count > 0 ? _scene.Sources[Math.Min(index, _scene.Sources.Count - 1)] : null;
            refreshSourceList(next);
            markSceneChanged();
            statusLabel.Text = $"Usunięto źródło \"{source.Name}\". Zapisz scenę: Ctrl+S.";
        }
    }
}