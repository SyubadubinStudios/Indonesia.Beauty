using Blitz.Net.Audio;

namespace IndonesianBeauty.Engine;

/// <summary>
/// Cross-platform Procedural Nusantara Audio Engine built on Blitz.Net.Audio.
/// Desktop passes OpenALAudioOutput; Android passes AndroidAudioOutput (Blitz.Net.Android).
/// </summary>
public sealed class NusantaraAudioEngine : IDisposable
{
    private const int Rate = 44100;
    private readonly AudioMixer _mixer;
    private IAudioOutput? _output;
    private readonly AudioClip _bgmClip;
    private readonly AudioClip _clickClip;
    private readonly AudioClip _sparkleClip;
    private readonly AudioClip _brushClip;
    private readonly AudioClip _shutterClip;
    private readonly AudioClip _fanfareClip;
    private bool _musicEnabled = true;
    private bool _sfxEnabled = true;
    private bool _disposed;

    public NusantaraAudioEngine(Func<AudioMixer, IAudioOutput?>? outputFactory = null, bool silent = false)
    {
        _mixer = new AudioMixer(sampleRate: Rate, maxVoices: 32, masterLimiter: true);
        _bgmClip = BuildPelogGamelanLoop();
        _clickClip = BuildChime(880f, 1320f, 0.08f, 0.35f);
        _sparkleClip = BuildArpeggio([587.33f, 783.99f, 1046.50f, 1318.51f], 0.065f, 0.36f);
        _brushClip = BuildSoftBrushSwoosh();
        _shutterClip = BuildCameraShutter();
        _fanfareClip = BuildArpeggio([523.25f, 659.25f, 783.99f, 1046.50f, 1318.51f], 0.095f, 0.45f);

        if (!silent && outputFactory is not null)
        {
            try
            {
                _output = outputFactory(_mixer);
                _mixer.PlayMusic(_bgmClip, crossfadeSeconds: 0.8f, volume: 0.22f, loop: true);
            }
            catch
            {
                // Run safely in headless/no-audio environments.
            }
        }
    }

    public AudioMixer Mixer => _mixer;

    public bool MusicEnabled
    {
        get => _musicEnabled;
        set
        {
            _musicEnabled = value;
            if (_musicEnabled)
                _mixer.PlayMusic(_bgmClip, crossfadeSeconds: 0.4f, volume: 0.22f, loop: true);
            else
                _mixer.StopMusic(0.3f);
        }
    }

    public bool SfxEnabled
    {
        get => _sfxEnabled;
        set => _sfxEnabled = value;
    }

    public void PlayClick()
    {
        if (_sfxEnabled && !_disposed)
            _mixer.Play(_clickClip, volume: 0.32f, pitch: 1f, pan: 0f, loop: false, bus: _mixer.Ui);
    }

    public void PlaySparkle()
    {
        if (_sfxEnabled && !_disposed)
            _mixer.Play(_sparkleClip, volume: 0.40f, pitch: 1f, pan: 0f, loop: false, bus: _mixer.Sfx);
    }

    public void PlayBrush()
    {
        if (_sfxEnabled && !_disposed)
            _mixer.Play(_brushClip, volume: 0.25f, pitch: 1f, pan: 0f, loop: false, bus: _mixer.Sfx);
    }

    public void PlayShutter()
    {
        if (_sfxEnabled && !_disposed)
            _mixer.Play(_shutterClip, volume: 0.45f, pitch: 1f, pan: 0f, loop: false, bus: _mixer.Sfx);
    }

    public void PlayFanfare()
    {
        if (_sfxEnabled && !_disposed)
            _mixer.Play(_fanfareClip, volume: 0.48f, pitch: 1f, pan: 0f, loop: false, bus: _mixer.Sfx);
    }

    private static AudioClip BuildPelogGamelanLoop()
    {
        float[] notes = [293.66f, 329.63f, 349.23f, 440.00f, 466.16f, 587.33f, 659.25f, 880.00f];
        int[] melody = [0, 3, 5, 6, 5, 3, 2, 3, 5, 7, 6, 5, 3, 1, 2, 0];
        float stepSec = 0.48f;
        int totalSamples = (int)(melody.Length * stepSec * Rate);
        var buf = new float[totalSamples];

        for (int n = 0; n < melody.Length; n++)
        {
            float freq = notes[melody[n]];
            int start = (int)(n * stepSec * Rate);
            int dur = (int)(stepSec * 2.2f * Rate);
            for (int i = 0; i < dur; i++)
            {
                int idx = (start + i) % totalSamples;
                float t = (float)i / Rate;
                float env = MathF.Exp(-t * 3.4f) * MathF.Min(1f, t * 90f);
                float s = MathF.Sin(2f * MathF.PI * freq * t) * 0.65f
                        + MathF.Sin(2f * MathF.PI * freq * 2.005f * t) * 0.22f
                        + MathF.Sin(2f * MathF.PI * freq * 3.92f * t) * 0.08f * MathF.Exp(-t * 7f);
                buf[idx] += s * env * 0.28f;
            }
        }

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / Rate;
            float swell = 0.55f + 0.45f * MathF.Sin(2f * MathF.PI * t / (melody.Length * stepSec));
            buf[i] += (MathF.Sin(2f * MathF.PI * 146.83f * t) + MathF.Sin(2f * MathF.PI * 220f * t) * 0.6f) * 0.06f * swell;
            buf[i] = Math.Clamp(buf[i], -0.95f, 0.95f);
        }

        return new AudioClip(buf, channels: 1, sampleRate: Rate, name: "PelogGamelanBgm");
    }

    private static AudioClip BuildChime(float f0, float f1, float durationSec, float gain)
    {
        int len = (int)(durationSec * Rate);
        var buf = new float[len];
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / Rate;
            float k = (float)i / len;
            float f = f0 + (f1 - f0) * k;
            float env = MathF.Exp(-t * 28f) * MathF.Min(1f, t * 250f);
            buf[i] = MathF.Sin(2f * MathF.PI * f * t) * env * gain;
        }
        return new AudioClip(buf, 1, Rate, "UiChime");
    }

    private static AudioClip BuildArpeggio(float[] freqs, float stepSec, float gain)
    {
        int total = (int)((freqs.Length * stepSec + 0.35f) * Rate);
        var buf = new float[total];
        for (int n = 0; n < freqs.Length; n++)
        {
            int start = (int)(n * stepSec * Rate);
            int dur = Math.Min(total - start, (int)(0.38f * Rate));
            for (int i = 0; i < dur; i++)
            {
                float t = (float)i / Rate;
                float env = MathF.Exp(-t * 9.5f) * MathF.Min(1f, t * 180f);
                float s = MathF.Sin(2f * MathF.PI * freqs[n] * t) * 0.7f
                        + MathF.Sin(2f * MathF.PI * freqs[n] * 2f * t) * 0.25f;
                buf[start + i] = Math.Clamp(buf[start + i] + s * env * gain, -0.95f, 0.95f);
            }
        }
        return new AudioClip(buf, 1, Rate, "SparkleArpeggio");
    }

    private static AudioClip BuildSoftBrushSwoosh()
    {
        int len = (int)(0.11f * Rate);
        var buf = new float[len];
        var rng = new Random(42);
        float lp = 0f;
        for (int i = 0; i < len; i++)
        {
            float k = (float)i / len;
            float env = MathF.Sin(k * MathF.PI) * 0.26f;
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp = lp * 0.86f + noise * 0.14f;
            buf[i] = lp * env;
        }
        return new AudioClip(buf, 1, Rate, "BrushSwoosh");
    }

    private static AudioClip BuildCameraShutter()
    {
        int len = (int)(0.16f * Rate);
        var buf = new float[len];
        var rng = new Random(77);
        for (int i = 0; i < len; i++)
        {
            float t = (float)i / Rate;
            float click1 = t < 0.025f ? MathF.Exp(-t * 140f) : 0f;
            float click2 = t >= 0.055f && t < 0.09f ? MathF.Exp(-(t - 0.055f) * 110f) * 0.7f : 0f;
            float chime = t >= 0.06f ? MathF.Sin(2f * MathF.PI * 1567.98f * t) * MathF.Exp(-(t - 0.06f) * 24f) * 0.35f : 0f;
            float n = (float)(rng.NextDouble() * 2.0 - 1.0);
            buf[i] = Math.Clamp(n * (click1 + click2) * 0.45f + chime, -0.95f, 0.95f);
        }
        return new AudioClip(buf, 1, Rate, "CameraShutter");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _output?.Dispose();
        _output = null;
    }
}
