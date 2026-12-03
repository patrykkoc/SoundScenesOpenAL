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
                throw new ArgumentException($"Kierunek {angleDegrees} musi być liczbą.");

            float halfTurns = angleDegrees / 180f;
            return new Vector3(float.SinPi(halfTurns), 0f, -float.CosPi(halfTurns));
        }

        // Dopisuje na końcu ścieżki jeden odcinek: źródło rusza z ostatniego punktu ścieżki
        // w kierunku angleDegrees z prędkością speed (m/s) i dojeżdża w chwili endTime (s od początku sceny).
        // speed = 0 oznacza postój do endTime (dwa punkty z tą samą pozycją).
        public static void AddSegment(List<MovementPoint> path, float angleDegrees, float speed, float endTime)
        {
            if (path == null || path.Count == 0)
                throw new ArgumentException("Ścieżka musi mieć punkt startowy, zanim dopisze się odcinek.");
            if (!float.IsFinite(speed) || speed < 0f)
                throw new ArgumentException($"Prędkość {speed} musi być liczbą >= 0.");

            var last = path[path.Count - 1];
            if (!float.IsFinite(endTime) || endTime <= last.Time)
                throw new ArgumentException($"Czas końca odcinka {endTime} s musi być większy niż czas poprzedniego punktu ({last.Time} s).");

            float distance = speed * (endTime - last.Time);
            var end = last.Position + DirectionFromAngle(angleDegrees) * distance;
            path.Add(new MovementPoint { Position = end, Time = endTime });
        }

        // Odwrotność AddSegment: każda para kolejnych punktów -> jeden odcinek (edycja istniejącego źródła w GUI).
        // Ruch między punktami jest zawsze liniowy, więc działa dla każdej sceny z JSON, z dwoma wyjątkami
        // (wtedy false i powód w reason):
        //  - punkt z wysokością Y != 0 - odcinki opisują ruch tylko po podłodze;
        //  - skok: dwa punkty w tej samej chwili w różnych miejscach - żadna prędkość tego nie opisze.
        // Kąt odwrotny do DirectionFromAngle: (sin a, -cos a) = (dx, dz) / długość, więc a = atan2(dx, -dz).
        public static bool TryGetSegments(List<MovementPoint> path, out List<PathSegment> segments, out string? reason)
        {
            segments = new List<PathSegment>();
            reason = null;
            if (path == null || path.Count == 0)
            {
                reason = "ścieżka nie ma punktów";
                return false;
            }

            for (int i = 0; i < path.Count; i++)
            {
                if (path[i].Position.Y != 0f)
                {
                    reason = $"punkt {i} ma wysokość Y = {path[i].Position.Y}";
                    return false;
                }
                if (i == 0)
                    continue;

                var delta = path[i].Position - path[i - 1].Position;
                float duration = path[i].Time - path[i - 1].Time;
                float distance = delta.Length();

                if (duration <= 0f)
                {
                    // Powtórzony punkt (to samo miejsce i chwila) niczego nie zmienia w ruchu - pomijamy go
                    if (distance == 0f)
                        continue;
                    reason = $"punkt {i} to skok w chwili {path[i].Time} s";
                    return false;
                }

                if (distance == 0f)
                {
                    segments.Add(new PathSegment(null, 0f, path[i].Time));
                    continue;
                }

                double angle = Math.Atan2(delta.X, -delta.Z) * 180.0 / Math.PI;
                if (angle < 0)
                    angle += 360.0;
                segments.Add(new PathSegment((float)angle, distance / duration, path[i].Time));
            }
            return true;
        }
    }

    // Jeden odcinek ruchu: kierunek w stopniach (null = postój), prędkość w m/s, czas końca w s od początku sceny
    public readonly record struct PathSegment(float? AngleDegrees, float Speed, float EndTime);
}
