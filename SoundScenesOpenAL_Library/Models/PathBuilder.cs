using System.Numerics;

namespace SoundScenesOpenAL_Library.Models
{
    // Budowanie ścieżki (listy MovementPoint) z odcinków "kierunek + prędkość + czas końca".
    // Wspólne dla edytora graficznego w GUI i wczytywania sceny z CSV.
    // Kierunek to kąt w stopniach w płaszczyźnie poziomej, liczony zgodnie z ruchem wskazówek zegara
    // patrząc z góry na słuchacza (osie jak w MovementPoint):
    //   0 = przód (-Z), 90 = prawo (+X), 180 = tył (+Z), 270 = lewo (-X).
    public static class PathBuilder
    {
        // Wektor jednostkowy dla kąta w stopniach: (sin, 0, -cos).
        // SinPi/CosPi liczą sin(x*pi) i cos(x*pi); dla 90/180/270 stopni dają dokładne 0 i 1,
        // więc pozycje w JSON nie dostają szumu w stylu -8.7E-08.
        // Źródło: dokumentacja .NET, Single.SinPi / Single.CosPi (od .NET 7).
        public static Vector3 DirectionFromAngle(float angleDegrees)
        {
            if (!float.IsFinite(angleDegrees))
                throw new ArgumentException($"Kierunek {angleDegrees} musi być liczbą.", nameof(angleDegrees));

            float halfTurns = angleDegrees / 180f;
            return new Vector3(float.SinPi(halfTurns), 0f, -float.CosPi(halfTurns));
        }

        // Dopisuje na końcu ścieżki jeden odcinek: źródło rusza z ostatniego punktu ścieżki
        // w kierunku angleDegrees z prędkością speed (m/s) i dojeżdża w chwili endTime (s od początku sceny).
        // speed = 0 oznacza postój do endTime (dwa punkty z tą samą pozycją).
        public static void AddSegment(List<MovementPoint> path, float angleDegrees, float speed, float endTime)
        {
            if (path == null || path.Count == 0)
                throw new ArgumentException("Ścieżka musi mieć punkt startowy, zanim dopisze się odcinek.", nameof(path));
            if (!float.IsFinite(speed) || speed < 0f)
                throw new ArgumentException($"Prędkość {speed} musi być liczbą >= 0.", nameof(speed));

            var last = path[path.Count - 1];
            if (!float.IsFinite(endTime) || endTime <= last.Time)
                throw new ArgumentException($"Czas końca odcinka {endTime} s musi być większy niż czas poprzedniego punktu ({last.Time} s).", nameof(endTime));

            float distance = speed * (endTime - last.Time);
            var end = last.Position + DirectionFromAngle(angleDegrees) * distance;
            path.Add(new MovementPoint { Position = end, Time = endTime });
        }
    }
}
