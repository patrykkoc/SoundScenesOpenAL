using NAudio.Wave;
using OpenTK.Audio.OpenAL;
using SoundScenesOpenAL_Library.Models;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace SoundScenesOpenAL_Library.Audio
{
    // Zapis sceny do pliku WAV (stereo, binauralnie z HRTF) bez odtwarzania przez głośniki.
    // Rozszerzenie ALC_SOFT_loopback z OpenAL Soft: urządzenie "loopback" nie gra do karty dźwiękowej,
    // tylko oddaje wymiksowane próbki programowi, a stan sceny postępuje wyłącznie przy renderowaniu.
    // Dzięki temu czas sceny liczymy z liczby wyrenderowanych próbek, a eksport trwa krócej niż scena.
    //  - specyfikacja: https://openal-soft.org/openal-extensions/SOFT_loopback.txt
    // Słuchacz stoi w miejscu zapisanym w scenie (Scene.Listener) - plik ma być tłem do innych aplikacji.
    public static class SceneWavExporter
    {
        public const string ExtensionName = "ALC_SOFT_loopback";

        // Format pliku: 44 100 Hz (jakość CD), 16 bitów, stereo (lewe i prawe ucho - wymagane dla HRTF)
        public const int SampleRate = 44100;
        private const int ChannelCount = 2;
        private const int BitsPerSample = 16;

        // Co tyle próbek (na kanał) źródła dostają nową pozycję: 441 = 10 ms przy 44 100 Hz.
        // Odtwarzanie (ScenePlayer) przestawia źródła co 50 ms, więc ruch w pliku jest co najmniej tak płynny.
        private const int FramesPerBlock = SampleRate / 100;

        // Lista atrybutów dla alcCreateContext kończy się zerem
        private const int AttributeListEnd = 0;

        // Renderuje całą scenę do pliku WAV. Zwraca faktyczny stan HRTF zgłoszony przez OpenAL Soft
        // (null, gdy brak ALC_SOFT_HRTF). progress dostaje postęp 0..1. Po błędzie lub anulowaniu
        // niedokończony plik jest usuwany.
        public static HrtfStatus? Export(Scene scene, string outputPath,
            IProgress<double>? progress = null, CancellationToken cancellationToken = default)
        {
            // Wspólny kontekst OpenAL w procesie - eksport nie może iść równocześnie z odtwarzaniem
            lock (ScenePlayer.PlaybackLock)
            {
                try
                {
                    return ExportLocked(scene, outputPath, progress, cancellationToken);
                }
                catch
                {
                    TryDelete(outputPath);
                    throw;
                }
            }
        }

        private static HrtfStatus? ExportLocked(Scene scene, string outputPath,
            IProgress<double>? progress, CancellationToken cancellationToken)
        {
            // Sprawdzane przed otwarciem urządzenia (ALDevice.Null), bo samo otwarcie wymaga tego rozszerzenia
            if (!ALC.Loopback.IsExtensionPresent(ALDevice.Null))
                throw new InvalidOperationException($"OpenAL nie obsługuje rozszerzenia {ExtensionName}.");

            // null = domyślne urządzenie implementacji (spec alcLoopbackOpenDeviceSOFT)
            ALDevice device = ALC.Loopback.LoopbackOpenDeviceSOFT(null);
            if (device == ALDevice.Null)
                throw new InvalidOperationException("Nie udało się otworzyć urządzenia OpenAL loopback.");

            ALContext context = ALContext.Null;
            try
            {
                if (!ALC.Loopback.IsRenderFormatSupportedSOFT(device, SampleRate, Channels.StereoSOFT, RenderFormat.ShortSOFT))
                    throw new InvalidOperationException("OpenAL nie obsługuje formatu 44 100 Hz, 16 bitów, stereo.");

                context = ALC.CreateContext(device, BuildContextAttributes(device));
                if (context == ALContext.Null)
                    throw new InvalidOperationException($"Nie udało się utworzyć kontekstu OpenAL loopback ({ALC.GetError(device)}).");

                if (!ALC.MakeContextCurrent(context))
                    throw new InvalidOperationException("Nie udało się ustawić kontekstu OpenAL loopback.");

                HrtfStatus? hrtfStatus = SoftHrtf.ReadStatus(device);
                Render(scene, device, outputPath, progress, cancellationToken);
                return hrtfStatus;
            }
            finally
            {
                if (context != ALContext.Null)
                {
                    if (ALC.GetCurrentContext() == context)
                        ALC.MakeContextCurrent(ALContext.Null);
                    ALC.DestroyContext(context);
                }
                ALC.CloseDevice(device);
            }
        }

        // Spec: na urządzeniu loopback kontekst musi podać format renderowania - wszystkie trzy atrybuty
        // ALC_FREQUENCY, ALC_FORMAT_CHANNELS_SOFT, ALC_FORMAT_TYPE_SOFT. Do tego HRTF zawsze włączony.
        private static int[] BuildContextAttributes(ALDevice device)
        {
            // SoftHrtf zwraca { ALC_HRTF_SOFT, ALC_TRUE, 0 } - bez końcowego zera, bo dokładamy je sami
            int[] hrtf = SoftHrtf.BuildContextAttributes(device, HrtfMode.Enabled)!;

            return new[]
            {
                (int)AlcContextAttributes.Frequency, SampleRate,
                (int)AlcContextAttributes.FormatChannelsSOFT, (int)Channels.StereoSOFT,
                (int)AlcContextAttributes.FormatTypeSOFT, (int)RenderFormat.ShortSOFT,
                hrtf[0], hrtf[1],
                AttributeListEnd
            };
        }

        private static void Render(Scene scene, ALDevice device, string outputPath,
            IProgress<double>? progress, CancellationToken cancellationToken)
        {
            // Długość pliku = czas sceny zaokrąglony w górę do pełnej próbki
            long totalFrames = (long)Math.Ceiling(scene.Duration * SampleRate);

            using var sources = new SceneSources(scene);
            ALListenerHelper.Apply(scene.Listener);

            // Próbki z kanałów przeplatane: L, P, L, P... (kolejność kanałów stereo wg specyfikacji)
            var buffer = new short[FramesPerBlock * ChannelCount];

            using var writer = new WaveFileWriter(outputPath, new WaveFormat(SampleRate, BitsPerSample, ChannelCount));

            long framesDone = 0;
            while (framesDone < totalFrames)
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Czas sceny na początku bloku - z liczby próbek, nie z zegara
                float time = (float)framesDone / SampleRate;
                sources.Update(time);

                int frames = (int)Math.Min(FramesPerBlock, totalFrames - framesDone);
                // Trzeci argument to liczba ramek (próbka na każdy kanał), nie bajtów
                alcRenderSamplesSOFT(device.Handle, buffer, frames);
                writer.WriteSamples(buffer, 0, frames * ChannelCount);

                framesDone += frames;
                progress?.Report((double)framesDone / totalFrames);
            }
        }

        // Funkcja z rozszerzenia wołana bezpośrednio z openal32.dll (OpenAL Soft eksportuje ją z biblioteki),
        // a nie przez ALC.Loopback.RenderSamplesSOFT z OpenTK 4.9.4: sprawdzone testem, że wywołanie przez
        // OpenTK nic nie renderuje (bufor zostaje zerami, pozycja źródła nie rośnie), a bezpośrednie działa.
        // Prototyp ze specyfikacji: void alcRenderSamplesSOFT(ALCdevice *device, ALCvoid *buffer, ALCsizei samples);
        // ALC_APIENTRY na Windows = __cdecl. Tablica short[] jest przypinana na czas wywołania, więc OpenAL pisze
        // prosto do niej.
        [DllImport("openal32", CallingConvention = CallingConvention.Cdecl)]
        private static extern void alcRenderSamplesSOFT(IntPtr device, short[] buffer, int samples);

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (IOException)
            {
                // Plik zajęty przez inny program - zostaje; ważniejszy jest pierwotny błąd
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
