namespace WeatherSimulation;

// One-pole low-pass filter: each sample moves a fraction a of the way toward the input.
// A high-pass is the input minus the low-passed signal.
public class LowPass
{
    private float _y;

    // a from the cutoff frequency: small a = low cutoff = darker sound
    public static float Coefficient(float cutoff, int sampleRate) =>
        1f - MathF.Exp(-MathF.Tau * cutoff / sampleRate);

    public float Process(float x, float a)
    {
        _y += a * (x - _y);
        return _y;
    }
}