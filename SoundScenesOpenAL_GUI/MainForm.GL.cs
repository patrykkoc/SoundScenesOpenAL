using OpenTK.GLControl;
using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;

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
        private Point _lastMouse;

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
                Dock = DockStyle.Fill
            };
            Controls.Add(_gl);
            // Dock.Fill na wierzchu kolejności: wypełnia miejsce, które zostaje po menu, pasku narzędzi i pasku stanu,
            // zamiast wchodzić pod nie (WinForms układa dokowane kontrolki od końca kolekcji Controls)
            _gl.BringToFront();

            _gl.Load += (_, __) =>
            {
                GL.ClearColor(0.08f, 0.08f, 0.1f, 1f);
                GL.Enable(EnableCap.DepthTest);
            };

            _gl.Paint += (_, __) =>
            {
                // w Paint przed wywołaniem renderer
                float t = _scenePlayer?.CurrentTime ?? 0f;
                _renderer.Render(_scene, currentListener(), t, _gl.ClientSize.Width, _gl.ClientSize.Height,
                                _camYaw, _camPitch, _camDistance);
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
                if (e.Button != MouseButtons.Left)
                    return;

                // Tryb edycji (poza odtwarzaniem): lewy klik wybiera punkt na planszy zamiast obracać kamerę
                if (trybEdycjiToolStripMenuItem.Checked && !_isPlaying)
                {
                    pickFloorPoint(e.Location);
                    return;
                }

                _dragging = true;
                _lastMouse = e.Location;
            };
            _gl.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    _dragging = false;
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

        // W trakcie odtwarzania słuchacz z ListenerControl (ruch z klawiatury), poza nim pozycja startowa ze sceny.
        // Ten sam słuchacz przy rysowaniu i przy klikaniu - kamera krąży wokół niego
        private SoundScenesOpenAL_Library.Models.Listener? currentListener()
        {
            return _isPlaying && _scenePlayer != null
                ? _scenePlayer.ListenerControl.ToListener()
                : _scene?.Listener;
        }

        private void trybEdycjiToolStripMenuItem_CheckedChanged(object? sender, EventArgs e)
        {
            _dragging = false;
            statusLabel.Text = trybEdycjiToolStripMenuItem.Checked
                ? "Tryb edycji: kliknij na planszy, aby wybrać miejsce źródła (obracanie kamery wyłączone)."
                : "";
        }

        // Na razie tylko pokazuje wybrany punkt w pasku stanu - okienko "Dodaj źródło" to kolejny krok
        private void pickFloorPoint(Point mouse)
        {
            if (_renderer.TryPickFloor(currentListener(), mouse.X, mouse.Y, _gl.ClientSize.Width, _gl.ClientSize.Height,
                                       _camYaw, _camPitch, _camDistance, out var point))
                statusLabel.Text = $"Wybrany punkt: X = {point.X:0.00} m, Z = {point.Z:0.00} m";
            else
                statusLabel.Text = "Kliknięcie poza planszą (nad horyzontem) - wybierz punkt na podłodze.";
        }
    }
}