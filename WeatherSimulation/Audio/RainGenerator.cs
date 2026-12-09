namespace WeatherSimulation;

// Rain: white noise with the lows and the highest highs cut, plus random louder drops
public class RainGenerator
{
    private const float Gain = 0.5f;
    private const float DropChance = 0.002f; // per sample

    private readonly Random _random = new(1);
    private readonly LowPass _lowCut = new();
    private readonly LowPass _highCut = new();
    private readonly float _lowCutCoef;
    private readonly float _highCutCoef;

    public RainGenerator(int sampleRate)
    {
        _lowCutCoef = LowPass.Coefficient(1500f, sampleRate); // everything below this is removed
        _highCutCoef = LowPass.Coefficient(9000f, sampleRate); // everything above this is softened
    }

    public float Next()
    {
        float noise = _random.NextSingle() * 2f - 1f;
        if (_random.NextSingle() < DropChance)
            noise += (_random.NextSingle() * 2f - 1f) * 2f;

        float bright = noise - _lowCut.Process(noise, _lowCutCoef); // high-pass
        return _highCut.Process(bright, _highCutCoef) * Gain;
    }
}