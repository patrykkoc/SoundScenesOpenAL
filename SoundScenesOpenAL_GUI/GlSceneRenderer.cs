using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using SoundScenesOpenAL_Library.Models;
using System.Linq;
using System.Numerics;

// Oddzielne aliasy: modelowe wektory (System.Numerics) vs wektory OpenTK do macierzy
using ModelVector3 = System.Numerics.Vector3;
using TKVector3 = OpenTK.Mathematics.Vector3;

namespace SoundScenesOpenAL_GUI
{
    public class GlSceneRenderer
    {
        // Długość każdej połowy osi w metrach (od 0 do +15 i od 0 do -15)
        private const float AxisLength = 15f;

        // Wysokość litery przy końcu osi w metrach - przy domyślnej odległości kamery (70 m) dobrze widoczna
        private const float AxisLetterSize = 1.5f;

        // Ujemne połowy osi rysowane ciemniej: mnożnik jasności koloru
        private const float NegativeAxisDim = 0.4f;

        // Litery z odcinków (stary OpenGL nie ma czcionek). Współrzędne w kwadracie 0..1:
        // u = w prawo, v = w górę; każde 4 liczby to jeden odcinek (u1, v1, u2, v2)
        private static readonly Dictionary<char, float[]> Glyphs = new()
        {
            ['X'] = new[] { 0f, 0f, 1f, 1f,   0f, 1f, 1f, 0f },
            ['Y'] = new[] { 0f, 1f, 0.5f, 0.5f,   1f, 1f, 0.5f, 0.5f,   0.5f, 0.5f, 0.5f, 0f },
            ['Z'] = new[] { 0f, 1f, 1f, 1f,   1f, 1f, 0f, 0f,   0f, 0f, 1f, 0f },
            ['-'] = new[] { 0f, 0.5f, 0.7f, 0.5f },
            // Cyfry do opisów siatki - kształt jak na wyświetlaczu siedmiosegmentowym (prostokąt dzielony w połowie wysokości)
            ['0'] = new[] { 0f, 0f, 1f, 0f,   1f, 0f, 1f, 1f,   1f, 1f, 0f, 1f,   0f, 1f, 0f, 0f },
            ['1'] = new[] { 0.5f, 0f, 0.5f, 1f,   0.2f, 0.7f, 0.5f, 1f },
            ['2'] = new[] { 0f, 1f, 1f, 1f,   1f, 1f, 1f, 0.5f,   1f, 0.5f, 0f, 0.5f,   0f, 0.5f, 0f, 0f,   0f, 0f, 1f, 0f },
            ['3'] = new[] { 0f, 1f, 1f, 1f,   1f, 1f, 1f, 0f,   1f, 0f, 0f, 0f,   0f, 0.5f, 1f, 0.5f },
            ['4'] = new[] { 0f, 1f, 0f, 0.5f,   0f, 0.5f, 1f, 0.5f,   1f, 1f, 1f, 0f },
            ['5'] = new[] { 1f, 1f, 0f, 1f,   0f, 1f, 0f, 0.5f,   0f, 0.5f, 1f, 0.5f,   1f, 0.5f, 1f, 0f,   1f, 0f, 0f, 0f },
            ['6'] = new[] { 1f, 1f, 0f, 1f,   0f, 1f, 0f, 0f,   0f, 0f, 1f, 0f,   1f, 0f, 1f, 0.5f,   1f, 0.5f, 0f, 0.5f },
            ['7'] = new[] { 0f, 1f, 1f, 1f,   1f, 1f, 1f, 0f },
            ['8'] = new[] { 0f, 0f, 1f, 0f,   1f, 0f, 1f, 1f,   1f, 1f, 0f, 1f,   0f, 1f, 0f, 0f,   0f, 0.5f, 1f, 0.5f },
            ['9'] = new[] { 1f, 0.5f, 0f, 0.5f,   0f, 0.5f, 0f, 1f,   0f, 1f, 1f, 1f,   1f, 1f, 1f, 0f,   1f, 0f, 0f, 0f },
        };
        // listener: bieżący słuchacz (w trakcie odtwarzania przesuwany klawiszami), a nie ten zapisany w scenie;
        // highlighted: źródło zaznaczone na liście w trybie edycji (null = żadne) - ścieżka i punkt w innym kolorze, punkt większy;
        // pickMarker: kliknięty punkt podłogi, gdy otwarte jest okienko "Dodaj źródło" (null = brak znacznika)
        public void Render(Scene? scene, Listener? listener, float currentTime, int width, int height,
                           float yawDeg, float pitchDeg, float distance, Source? highlighted = null,
                           ModelVector3? pickMarker = null)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            ComputeCamera(listener, width, height, yawDeg, pitchDeg, distance,
                          out var projection, out var view, out var camPos, out var target);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref view);

            // Kierunki "w prawo" i "w górę" ekranu - litery osi rysowane w tej płaszczyźnie są zawsze zwrócone do kamery
            var camForward = ModelVector3.Normalize(target - camPos);
            var screenRight = ModelVector3.Normalize(ModelVector3.Cross(camForward, ModelVector3.UnitY));
            var screenUp = ModelVector3.Cross(screenRight, camForward);

            float gridExtent = GridExtent(scene);
            DrawGrid(gridExtent);
            DrawAxes(screenRight, screenUp);
            DrawGridLabels(gridExtent, screenRight, screenUp);
            if (pickMarker.HasValue)
                DrawPickMarker(pickMarker.Value, distance);
            if (scene == null) return;

            if (listener != null)
                DrawListener(listener);
            for (int i = 0; i < scene.Sources.Count; i++)
            {
                var src = scene.Sources[i];
                bool isHighlighted = src == highlighted;
                DrawPath(src, isHighlighted);
                bool active = PathInterpolator.TryGetState(src.Path, currentTime, out var p, out _);
                DrawSourcePoint(p, active, isHighlighted);
                // Numer jak na liście źródeł w trybie edycji ("1. nazwa") - od 1, nie od 0
                DrawSourceNumber(i + 1, p, isHighlighted, screenRight, screenUp);
            }
        }

        // Kolor zaznaczonego źródła: jasny błękit - odróżnia się od pomarańczowych ścieżek, żółtego słuchacza i osi
        private const float HighlightR = 0.3f, HighlightG = 0.9f, HighlightB = 1f;

        // Kamera w jednym miejscu - używana przy rysowaniu (Render) i przy klikaniu na planszy (TryPickFloor),
        // żeby punkt kliknięcia zawsze zgadzał się z tym, co widać
        private static void ComputeCamera(Listener? listener, int width, int height, float yawDeg, float pitchDeg, float distance,
                                          out Matrix4 projection, out Matrix4 view, out ModelVector3 camPos, out ModelVector3 target)
        {
            float aspect = width > 0 && height > 0 ? width / (float)height : 1f;
            projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(60f), aspect, 0.1f, 2000f);

            // Kamera krąży wokół słuchacza, więc podąża za nim, gdy się porusza
            target = listener?.Position ?? ModelVector3.Zero;

            // konwersja kątów do radianów
            float yaw = MathHelper.DegreesToRadians(yawDeg);
            float pitch = MathHelper.DegreesToRadians(pitchDeg);

            // sferycznie: obrót wokół celu
            var camOffset = new ModelVector3(
                distance * (float)(Math.Cos(pitch) * Math.Cos(yaw)),
                distance * (float)(Math.Sin(pitch)),
                distance * (float)(Math.Cos(pitch) * Math.Sin(yaw))
            );
            camPos = target + camOffset;

            view = Matrix4.LookAt(
                new TKVector3(camPos.X, camPos.Y, camPos.Z),
                new TKVector3(target.X, target.Y, target.Z),
                TKVector3.UnitY);
        }

        // Punkt na podłodze (Y = 0) pod kursorem: promień z kamery przez piksel (mouseX, mouseY) przecięty z płaszczyzną Y = 0.
        // false, gdy promień nie trafia w podłogę przed kamerą (kursor nad horyzontem albo kamera pod podłogą patrzy w dół).
        public bool TryPickFloor(Listener? listener, int mouseX, int mouseY, int width, int height,
                                 float yawDeg, float pitchDeg, float distance, out ModelVector3 point)
        {
            point = ModelVector3.Zero;
            if (width <= 0 || height <= 0)
                return false;

            ComputeCamera(listener, width, height, yawDeg, pitchDeg, distance, out var projection, out var view, out _, out _);

            // Piksel -> współrzędne znormalizowane -1..1 (oś Y ekranu rośnie w dół, w OpenGL w górę)
            float ndcX = 2f * mouseX / width - 1f;
            float ndcY = 1f - 2f * mouseY / height;

            // OpenTK mnoży wektor-wiersz przez macierz (v * view * projection), więc odwracamy ten sam iloczyn.
            // Punkty na bliskiej (-1) i dalekiej (1) płaszczyźnie widoku leżą na promieniu przez kursor
            var inverse = Matrix4.Invert(view * projection);
            var near = new OpenTK.Mathematics.Vector4(ndcX, ndcY, -1f, 1f) * inverse;
            var far = new OpenTK.Mathematics.Vector4(ndcX, ndcY, 1f, 1f) * inverse;
            var origin = near.Xyz / near.W;
            var direction = far.Xyz / far.W - origin;

            // Promień równoległy do podłogi nigdy jej nie przetnie
            if (direction.Y == 0f)
                return false;

            // origin + t * direction ma Y = 0; t w 0..1 = przecięcie między bliską a daleką płaszczyzną widoku
            float t = -origin.Y / direction.Y;
            if (t < 0f || t > 1f)
                return false;

            var hit = origin + direction * t;
            point = new ModelVector3(hit.X, 0f, hit.Z);
            return true;
        }

        // Siatka na podłodze: linia co GridStep, co GridMajorEvery-ta linia jaśniejsza (co 5 m)
        private const float GridStep = 1f;
        private const int GridMajorEvery = 5;

        // Jasność linii siatki (szarość 0..1) - tło ma ok. 0,08 (GL.ClearColor w MainForm.GL),
        // więc siatka jest subtelna i nie zasłania pomarańczowych ścieżek
        private const float GridMinorGray = 0.18f;
        private const float GridMajorGray = 0.32f;

        // Zasięg siatki w metrach (od -R do +R w X i Z): długość osi albo najdalszy punkt ścieżek sceny,
        // co większe, zaokrąglone w górę do pełnych 5 m - siatka zawsze obejmuje całą scenę
        private static float GridExtent(Scene? scene)
        {
            float farthest = AxisLength;
            if (scene != null)
            {
                foreach (var src in scene.Sources)
                {
                    if (src.Path == null) continue;
                    foreach (var mp in src.Path)
                        farthest = Math.Max(farthest, Math.Max(Math.Abs(mp.Position.X), Math.Abs(mp.Position.Z)));
                }
            }
            float major = GridStep * GridMajorEvery;
            return MathF.Ceiling(farthest / major) * major;
        }

        // Siatka leży na Y = 0, tam gdzie osie i ścieżki. Rysowana jako pierwsza bez zapisu głębi (DepthMask false),
        // więc wszystko rysowane później wychodzi na wierzch i linie nie migają w miejscach przecięć
        private void DrawGrid(float extent)
        {
            int lines = (int)MathF.Round(extent / GridStep);

            GL.DepthMask(false);
            GL.Begin(PrimitiveType.Lines);
            for (int i = -lines; i <= lines; i++)
            {
                float gray = i % GridMajorEvery == 0 ? GridMajorGray : GridMinorGray;
                GL.Color3(gray, gray, gray);
                float c = i * GridStep;
                // linia równoległa do Z (stałe X) i linia równoległa do X (stałe Z)
                GL.Vertex3(c, 0f, -extent); GL.Vertex3(c, 0f, extent);
                GL.Vertex3(-extent, 0f, c); GL.Vertex3(extent, 0f, c);
            }
            GL.End();
            GL.DepthMask(true);
        }

        // Opisy siatki: liczby mniejsze od liter osi (1 m zamiast 1,5 m), żeby ich nie zasłaniały,
        // i jaśniejsze od linii siatki co 5 m (0,32), żeby dało się je odczytać na ciemnym tle
        private const float GridLabelSize = 1f;
        private const float GridLabelGray = 0.6f;

        // Liczby co 5 m wzdłuż osi X i Z (np. "10" i "-10"). Napis stoi pod osią (przesunięty w dół ekranu o swoją
        // wysokość i trochę odstępu), bo nad końcem osi jest już jej litera - inaczej "15" nachodziłoby na "X"
        private void DrawGridLabels(float extent, ModelVector3 screenRight, ModelVector3 screenUp)
        {
            float major = GridStep * GridMajorEvery;
            int count = (int)MathF.Round(extent / major);
            var below = -screenUp * (GridLabelSize * 1.3f);

            for (int i = -count; i <= count; i++)
            {
                if (i == 0) continue;   // zero w środku zasłoniłby słuchacza
                float c = i * major;
                string text = ((int)c).ToString(System.Globalization.CultureInfo.InvariantCulture);
                DrawText(text, new ModelVector3(c, 0f, 0f) + below, GridLabelGray, GridLabelGray, GridLabelGray,
                         screenRight, screenUp, GridLabelSize);
                DrawText(text, new ModelVector3(0f, 0f, c) + below, GridLabelGray, GridLabelGray, GridLabelGray,
                         screenRight, screenUp, GridLabelSize);
            }
        }

        // Osie OpenAL: X - prawo (czerwona), Y - góra (zielona), Z - tył (niebieska); przód słuchacza to -Z
        private void DrawAxes(ModelVector3 screenRight, ModelVector3 screenUp)
        {
            DrawAxis(ModelVector3.UnitX, "X", 1f, 0f, 0f, screenRight, screenUp);
            DrawAxis(ModelVector3.UnitY, "Y", 0f, 1f, 0f, screenRight, screenUp);
            DrawAxis(ModelVector3.UnitZ, "Z", 0f, 0.5f, 1f, screenRight, screenUp);
        }

        // Dodatnia połowa w pełnym kolorze, ujemna przyciemniona; podpisy "X" i "-X" przy końcach
        private void DrawAxis(ModelVector3 direction, string name, float r, float g, float b,
                              ModelVector3 screenRight, ModelVector3 screenUp)
        {
            var positiveEnd = direction * AxisLength;
            var negativeEnd = -positiveEnd;

            GL.Begin(PrimitiveType.Lines);
            GL.Color3(r, g, b);
            GL.Vertex3(0, 0, 0); GL.Vertex3(positiveEnd.X, positiveEnd.Y, positiveEnd.Z);
            GL.Color3(r * NegativeAxisDim, g * NegativeAxisDim, b * NegativeAxisDim);
            GL.Vertex3(0, 0, 0); GL.Vertex3(negativeEnd.X, negativeEnd.Y, negativeEnd.Z);
            GL.End();

            DrawText(name, positiveEnd, r, g, b, screenRight, screenUp);
            DrawText("-" + name, negativeEnd, r * NegativeAxisDim, g * NegativeAxisDim, b * NegativeAxisDim, screenRight, screenUp);
        }

        // Tekst z odcinków; lewy dolny róg pierwszej litery w punkcie anchor; size = wysokość litery w metrach
        private void DrawText(string text, ModelVector3 anchor, float r, float g, float b,
                              ModelVector3 screenRight, ModelVector3 screenUp, float size = AxisLetterSize)
        {
            // Litera węższa niż wysoka (proporcje zwykłej czcionki), z odstępem między literami
            float letterWidth = size * 0.6f;
            float advance = size * 0.9f;

            GL.Color3(r, g, b);
            GL.Begin(PrimitiveType.Lines);
            float offset = 0f;
            foreach (char c in text)
            {
                if (Glyphs.TryGetValue(c, out var segments))
                {
                    for (int i = 0; i < segments.Length; i += 2)
                    {
                        var p = anchor
                              + screenRight * (offset + segments[i] * letterWidth)
                              + screenUp * (segments[i + 1] * size);
                        GL.Vertex3(p.X, p.Y, p.Z);
                    }
                }
                offset += advance;
            }
            GL.End();
        }

        private void DrawListener(Listener l)
        {
            var p = l.Position;
            GL.PointSize(10f);
            GL.Begin(PrimitiveType.Points);
            GL.Color3(1f, 1f, 0.2f);
            GL.Vertex3(p.X, p.Y, p.Z);
            GL.End();

            var fwd = l.OrientationForward;
            var end = new ModelVector3(p.X + fwd.X, p.Y + fwd.Y, p.Z + fwd.Z);
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(1f, 1f, 0.2f);
            GL.Vertex3(p.X, p.Y, p.Z);
            GL.Vertex3(end.X, end.Y, end.Z);
            GL.End();
        }

        private void DrawPath(Source src, bool highlighted)
        {
            if (src.Path == null || src.Path.Count == 0) return;
            GL.Begin(PrimitiveType.LineStrip);
            if (highlighted) GL.Color3(HighlightR, HighlightG, HighlightB); else GL.Color3(0.9f, 0.7f, 0.3f);
            foreach (var mp in src.Path)
                GL.Vertex3(mp.Position.X, mp.Position.Y, mp.Position.Z);
            GL.End();
        }

        private void DrawSourcePoint(ModelVector3 p, bool active, bool highlighted)
        {
            // Zaznaczone źródło większe (12 zamiast 8 pikseli), żeby było widać je także na tle innych punktów
            GL.PointSize(highlighted ? 12f : 8f);
            GL.Begin(PrimitiveType.Points);
            if (highlighted) GL.Color3(HighlightR, HighlightG, HighlightB);
            else if (active) GL.Color3(1f, 0.5f, 0.2f);
            else GL.Color3(0.5f, 0.5f, 0.5f);
            GL.Vertex3(p.X, p.Y, p.Z);
            GL.End();
        }

        // Numer źródła: tej samej wysokości co opisy siatki (1 m), biały, a dla zaznaczonego źródła w kolorze zaznaczenia.
        // Stoi na prawo i w górę od punktu (o pół wysokości), żeby nie zasłaniał samego punktu.
        // Rysowany przy bieżącej pozycji źródła, więc w trakcie odtwarzania jedzie razem z nim
        private void DrawSourceNumber(int number, ModelVector3 p, bool highlighted,
                                      ModelVector3 screenRight, ModelVector3 screenUp)
        {
            var anchor = p + (screenRight + screenUp) * (GridLabelSize * 0.5f);
            string text = number.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (highlighted)
                DrawText(text, anchor, HighlightR, HighlightG, HighlightB, screenRight, screenUp, GridLabelSize);
            else
                DrawText(text, anchor, 1f, 1f, 1f, screenRight, screenUp, GridLabelSize);
        }

        // Promień znacznika jako ułamek odległości kamery: przy domyślnych 46 m to ok. 0,9 m,
        // a po przybliżeniu/oddaleniu kółkiem myszy znacznik ma na ekranie podobną wielkość
        private const float PickMarkerRadiusFraction = 0.02f;

        // Liczba odcinków, z których składa się okrąg - przy tej wielkości na ekranie wygląda gładko
        private const int PickMarkerSegments = 32;

        // Tymczasowy znacznik klikniętego miejsca: magenta okrąg na podłodze z krzyżykiem w środku.
        // Magenta odróżnia się od pomarańczowych ścieżek, żółtego słuchacza, błękitnego zaznaczenia i kolorów osi
        private void DrawPickMarker(ModelVector3 p, float cameraDistance)
        {
            float radius = cameraDistance * PickMarkerRadiusFraction;
            GL.Color3(1f, 0.3f, 1f);

            GL.Begin(PrimitiveType.LineLoop);
            for (int i = 0; i < PickMarkerSegments; i++)
            {
                float angle = MathF.Tau * i / PickMarkerSegments;
                GL.Vertex3(p.X + radius * MathF.Cos(angle), p.Y, p.Z + radius * MathF.Sin(angle));
            }
            GL.End();

            // Krzyżyk wzdłuż osi X i Z, połowa promienia w każdą stronę
            float half = radius / 2f;
            GL.Begin(PrimitiveType.Lines);
            GL.Vertex3(p.X - half, p.Y, p.Z);
            GL.Vertex3(p.X + half, p.Y, p.Z);
            GL.Vertex3(p.X, p.Y, p.Z - half);
            GL.Vertex3(p.X, p.Y, p.Z + half);
            GL.End();
        }
    }
}