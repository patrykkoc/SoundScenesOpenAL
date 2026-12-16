using OpenTK.Audio.OpenAL;
using SoundScenesOpenAL_Library.Models;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace SoundScenesOpenAL_Library
{
    // Źródła OpenAL jednej sceny i ich stan w danej chwili sceny. Wspólne dla odtwarzania (ScenePlayer, czas z zegara)
    // i eksportu do pliku (czas liczony z liczby wyrenderowanych próbek), żeby oba słyszały scenę tak samo.
    // Wymaga bieżącego kontekstu OpenAL (SoundDevice) przez cały czas życia obiektu.
    internal sealed class SceneSources : IDisposable
    {
        private readonly List<ALSource> _alSources = new();

        // Czy źródło zostało już uruchomione - każde startuje raz, w chwili aktywacji
        private readonly bool[] _started;
        private readonly List<int> _toStart = new();

        public IReadOnlyList<ALSource> Sources => _alSources;

        public SceneSources(Scene scene)
        {
            // Model odległości: głośność maleje odwrotnie proporcjonalnie do odległości (domyślny model OpenAL).
            // Ustawiony jawnie, żeby zachowanie sceny nie zależało od domyślnych ustawień implementacji.
            AL.DistanceModel(ALDistanceModel.InverseDistanceClamped);

            // Utworzenie ALSource dla każdego Source. Błąd w połowie (np. brak pliku WAV) zwalnia już utworzone
            try
            {
                foreach (var src in scene.Sources)
                    _alSources.Add(new ALSource(src));
            }
            catch
            {
                Dispose();
                throw;
            }

            _started = new bool[_alSources.Count];
        }

        // Ustawia źródła na chwilę sceny 'time': pozycja i prędkość z PathInterpolator, start w chwili aktywacji,
        // stop po końcu ścieżki
        public void Update(float time)
        {
            _toStart.Clear();
            for (int i = 0; i < _alSources.Count; i++)
            {
                var alSource = _alSources[i];

                if (PathInterpolator.TryGetState(alSource.Path, time, out Vector3 position, out Vector3 velocity))
                {
                    alSource.SetPositionAndVelocity(position, velocity);

                    // Loop=true zapętla się w OpenAL, Loop=false gra jednorazowo (bez restartu po zakończeniu)
                    if (!_started[i])
                    {
                        _toStart.Add(alSource.SourceId);
                        _started[i] = true;
                    }
                }
                else if (_started[i])
                {
                    alSource.Stop();
                }
            }

            // Źródła aktywowane w tym kroku startują jednym wywołaniem - w tym samym cyklu miksera
            if (_toStart.Count > 0)
                AL.SourcePlay(_toStart.Count, _toStart.ToArray());
        }

        public void Dispose()
        {
            foreach (var alSource in _alSources)
                alSource.Dispose();
            _alSources.Clear();
        }
    }
}
