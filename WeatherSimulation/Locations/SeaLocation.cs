using OpenTK.Mathematics;

namespace WeatherSimulation;

public class SeaLocation : Location
{
    private const float Waterline = -0.31f; // the middle wave layer; the island rock meets the water here

    private readonly Lightning _lightning = new();

    public SeaLocation(WeatherManager weather) : base(weather)
    {
        Objects.Add(new Sky());
        Objects.Add(new Stars(120));
        Objects.Add(new Sun(-1.1f, 0.55f, 0.13f));
        Objects.Add(new Moon(0.2f, 0.62f, 0.11f));

        // seven clouds; the cloud cover of the weather decides how many are shown
        Objects.Add(new Cloud(-0.80f, 0.60f, 1.0f, 0.045f, 0.05f));
        Objects.Add(new Cloud(0.60f, 0.82f, 1.3f, 0.030f, 0.20f));
        Objects.Add(new Cloud(-1.50f, 0.40f, 0.8f, 0.065f, 0.35f));
        Objects.Add(new Cloud(1.40f, 0.58f, 1.1f, 0.040f, 0.50f));
        Objects.Add(new Cloud(-0.20f, 0.90f, 1.5f, 0.025f, 0.65f));
        Objects.Add(new Cloud(0.20f, 0.45f, 0.9f, 0.055f, 0.80f));
        Objects.Add(new Cloud(-1.10f, 0.80f, 1.2f, 0.035f, 0.95f));

        // far waves first, then the lighthouse island, then the nearer waves in front of its base
        Objects.Add(new Waves(-0.17f, 0.006f, 0.45f, 0.8f, -0.45f,
            new Color4(0.40f, 0.68f, 0.82f, 1f), new Color4(0.22f, 0.52f, 0.72f, 1f)));

        var lighthouse = new Lighthouse(1.05f, Waterline);
        Objects.Add(lighthouse);
        Objects.Add(new LighthouseBeam(lighthouse));

        Objects.Add(new Waves(Waterline, 0.012f, 0.75f, 1.1f, -0.75f,
            new Color4(0.26f, 0.58f, 0.76f, 1f), new Color4(0.12f, 0.40f, 0.62f, 1f)));

        // drawn after the middle waves so it shows on the water; the front waves cover its lower part
        Objects.Add(new WaterReflection(Waterline, lighthouse));

        // the boat rides the front wave and is drawn before it, so the wave hides the bottom of the hull
        var frontWaves = new Waves(-0.66f, 0.022f, 1.10f, 1.4f, -1.2f,
            new Color4(0.14f, 0.46f, 0.66f, 1f), new Color4(0.05f, 0.24f, 0.46f, 1f));
        Objects.Add(new Sailboat(-0.50f, frontWaves));
        Objects.Add(frontWaves);

        Objects.Add(new Seagull(-0.90f, 0.50f, 0.8f, 0.10f, 7.0f, 0f));
        Objects.Add(new Seagull(0.10f, 0.38f, 0.6f, 0.07f, 8.5f, 2.1f));
        Objects.Add(new Seagull(-0.30f, 0.70f, 0.5f, 0.12f, 9.0f, 4.0f));

        // weather effects go in front of everything; the lightning flash is last
        Objects.Add(new Rain());
        Objects.Add(new Sandstorm());
        Objects.Add(_lightning);
    }

    // a click makes a bolt strike at that x
    public override void OnClick(float worldX, float worldY) => _lightning.Strike(worldX);
}