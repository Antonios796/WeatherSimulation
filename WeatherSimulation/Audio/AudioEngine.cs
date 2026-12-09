using NAudio.Wave;

namespace WeatherSimulation;

// Starts the sound output and connects it to the game: rain and wind follow the weather,
// thunder follows the lightning. Without a sound device the simulation just stays silent.
public class AudioEngine : IDisposable
{
    private Soundscape? _soundscape;
    private WaveOut? _output;

    public bool Muted;

    public AudioEngine()
    {
        try
        {
            _soundscape = new Soundscape();
            _output = new WaveOut { BufferMilliseconds = 50 }; // two buffers of 50 ms, so thunder follows the flash closely
            _output.Init(_soundscape);
            _output.Play();

            Lightning.Struck += OnLightning;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Audio disabled: {ex.Message}");
            _output?.Dispose();
            _output = null;
            _soundscape = null;
        }
    }

    // called every frame
    public void Update(WeatherManager weather, bool paused)
    {
        if (_soundscape == null) return;

        _soundscape.MasterVolume = paused || Muted ? 0f : 1f;
        _soundscape.RainVolume = weather.Current.Rain;

        // a light breeze always, more with wind, sand and rain
        _soundscape.WindVolume = Math.Min(1f,
            0.08f + 0.6f * MathF.Abs(weather.Wind) + 0.7f * weather.Current.Sand + 0.3f * weather.Current.Rain);
    }

    // a bolt at x: the thunder comes later and quieter the farther to the side it is
    private void OnLightning(float x)
    {
        if (_soundscape == null) return;

        float distance = Math.Min(MathF.Abs(x) / 2f, 1f); // 0 = in the middle, 1 = far to the side
        float delay = 0.2f + 0.6f * distance + Random.Shared.NextSingle() * 0.3f;
        float loudness = 1f - 0.4f * distance;

        _soundscape.AddThunder(new ThunderGenerator(Soundscape.SampleRate, delay, loudness, Random.Shared.Next()));
    }

    public void Dispose()
    {
        Lightning.Struck -= OnLightning;
        _output?.Stop();
        _output?.Dispose();
    }
}