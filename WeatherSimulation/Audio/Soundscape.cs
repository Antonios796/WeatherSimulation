using NAudio.Wave;

namespace WeatherSimulation;

// Mixes the rain and wind loops and the thunder claps into one mono stream.
// NAudio (version 3) calls Read on its own thread whenever the sound card needs more samples.
public class Soundscape : ISampleProvider
{
    public const int SampleRate = 44100;

    private const float OutputGain = 0.9f;
    private const float Smoothing = 0.0003f; // volume changes fade in about a tenth of a second

    // written by the game thread, read by the audio thread
    public volatile float RainVolume;
    public volatile float WindVolume;
    public volatile float MasterVolume = 1f;

    private readonly RainGenerator _rain = new(SampleRate);
    private readonly WindGenerator _wind = new(SampleRate);
    private readonly List<ThunderGenerator> _thunder = new();
    private readonly object _lock = new();
    private float _rainNow;
    private float _windNow;
    private float _masterNow;

    public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(SampleRate, 1);

    public void AddThunder(ThunderGenerator thunder)
    {
        lock (_lock)
            _thunder.Add(thunder);
    }

    public int Read(Span<float> buffer)
    {
        lock (_lock)
        {
            for (int i = 0; i < buffer.Length; i++)
            {
                // move the real volumes toward the wanted ones, so nothing clicks
                _rainNow += (RainVolume - _rainNow) * Smoothing;
                _windNow += (WindVolume - _windNow) * Smoothing;
                _masterNow += (MasterVolume - _masterNow) * Smoothing;

                float sample = _rain.Next() * _rainNow + _wind.Next() * _windNow;
                foreach (var thunder in _thunder)
                    sample += thunder.Next();

                // tanh squeezes loud peaks softly instead of cutting them off
                buffer[i] = MathF.Tanh(sample * _masterNow * OutputGain);
            }

            _thunder.RemoveAll(t => t.Finished);
        }

        return buffer.Length; // the stream never ends
    }
}