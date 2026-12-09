namespace WeatherSimulation;

// One thunder clap: a short bright crack, then a deep rumble that swells and fades.
// It stays silent for a delay first, because sound travels slower than light.
public class ThunderGenerator
{
    private const float Duration = 5f;       // seconds, after the delay
    private const float CrackGain = 0.8f;
    private const float RumbleGain = 6.5f;
    private const float CrackCutoff = 2500f; // the crack keeps only what is above this
    private const float RumbleCutoff = 260f; // the rumble keeps only what is below this

    private readonly Random _random;
    private readonly int _sampleRate;
    private readonly int _delaySamples;
    private readonly float _loudness; // 1 = close, lower = far away
    private readonly float _phase;    // makes every clap roll differently
    private readonly float _crackCoef;
    private readonly float _rumbleCoef;
    private readonly LowPass _crackLow = new();
    private readonly LowPass _rumbleLow1 = new();
    private readonly LowPass _rumbleLow2 = new();
    private int _sample;

    public bool Finished { get; private set; }

    public ThunderGenerator(int sampleRate, float delaySeconds, float loudness, int seed)
    {
        _random = new Random(seed);
        _sampleRate = sampleRate;
        _delaySamples = (int)(delaySeconds * sampleRate);
        _loudness = loudness;
        _phase = _random.NextSingle() * MathF.Tau;
        _crackCoef = LowPass.Coefficient(CrackCutoff, sampleRate);
        _rumbleCoef = LowPass.Coefficient(RumbleCutoff, sampleRate);
    }

    public float Next()
    {
        int n = _sample++ - _delaySamples;
        if (n < 0) return 0f; // the sound is still on its way

        float t = n / (float)_sampleRate;
        if (t > Duration)
        {
            Finished = true;
            return 0f;
        }

        // crack: high-passed noise that dies out in a few hundredths of a second
        float noise = _random.NextSingle() * 2f - 1f;
        float crack = (noise - _crackLow.Process(noise, _crackCoef)) * MathF.Exp(-t / 0.04f) * CrackGain;

        // rumble: low-passed noise, quick swell, slow fade, slowly rolling louder and quieter
        float deepNoise = _random.NextSingle() * 2f - 1f;
        float deep = _rumbleLow2.Process(_rumbleLow1.Process(deepNoise, _rumbleCoef), _rumbleCoef);
        float swell = (1f - MathF.Exp(-t / 0.12f)) * MathF.Exp(-t / 1.6f);
        float roll = 0.7f + 0.3f * MathF.Sin(t * 8f + _phase);

        return (crack + deep * swell * roll * RumbleGain) * _loudness;
    }
}