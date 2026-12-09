namespace WeatherSimulation;

// Wind: low-passed noise whose cutoff and loudness drift slowly, like gusts
public class WindGenerator
{
    private const float Gain = 0.85f;

    private readonly Random _random = new(2);
    private readonly LowPass _low1 = new();
    private readonly LowPass _low2 = new();
    private readonly int _sampleRate;
    private float _time;

    public WindGenerator(int sampleRate)
    {
        _sampleRate = sampleRate;
    }

    public float Next()
    {
        _time += 1f / _sampleRate;

        // two slow waves added together: 0 = lull, 1 = gust
        float gust = 0.5f + 0.25f * MathF.Sin(_time * 0.7f) + 0.25f * MathF.Sin(_time * 1.9f + 1f);
        float a = LowPass.Coefficient(180f + 520f * gust, _sampleRate);

        float noise = _random.NextSingle() * 2f - 1f;
        float filtered = _low2.Process(_low1.Process(noise, a), a); // two filters: steeper roll-off

        // the filter takes away level when the cutoff is low; dividing by sqrt(a) gives it back
        return filtered * (0.35f + 0.65f * gust) * Gain / MathF.Sqrt(a);
    }
}