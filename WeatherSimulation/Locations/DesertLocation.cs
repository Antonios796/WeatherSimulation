using OpenTK.Mathematics;

namespace WeatherSimulation;

public class DesertLocation : Location
{
    private const float RiverTop = -0.28f;

    private readonly Lightning _lightning = new();

    public DesertLocation(WeatherManager weather) : base(weather)
    {
        Objects.Add(new Sky());
        Objects.Add(new Stars(120));
        Objects.Add(new Sun(-1.1f, 0.55f, 0.13f));
        Objects.Add(new Moon(1.1f, 0.62f, 0.11f));

        // seven clouds; the cloud cover of the weather decides how many are shown
        Objects.Add(new Cloud(-0.40f, 0.62f, 1.0f, 0.050f, 0.05f));
        Objects.Add(new Cloud(0.90f, 0.80f, 1.3f, 0.030f, 0.20f));
        Objects.Add(new Cloud(-1.60f, 0.42f, 0.8f, 0.070f, 0.35f));
        Objects.Add(new Cloud(1.50f, 0.55f, 1.1f, 0.040f, 0.50f));
        Objects.Add(new Cloud(-0.10f, 0.88f, 1.5f, 0.025f, 0.65f));
        Objects.Add(new Cloud(0.40f, 0.40f, 0.9f, 0.060f, 0.80f));
        Objects.Add(new Cloud(-1.00f, 0.78f, 1.2f, 0.035f, 0.95f));

        // pyramid bases sit below the back dunes so the dunes hide them
        var pyramids = new[]
        {
            new Pyramid(-0.35f, -0.22f, 0.55f, 0.46f),
            new Pyramid(0.85f, -0.22f, 0.40f, 0.36f),
            new Pyramid(0.25f, -0.22f, 0.70f, 0.56f)
        };
        foreach (var pyramid in pyramids)
            Objects.Add(pyramid);

        // the river is drawn before the back dunes, which cover anything that pokes above the water
        Objects.Add(new River(RiverTop, -0.90f));

        var backDunes = new Dunes(-0.10f, 0.035f, 2.2f, 0.5f, -0.30f,
            new Color4(0.93f, 0.77f, 0.46f, 1f), new Color4(0.86f, 0.66f, 0.36f, 1f));

        // each pyramid is mirrored so that the visible part (from the ridge up) starts at the water's edge
        foreach (var pyramid in pyramids)
        {
            float ridge = backDunes.RidgeY(pyramid.Position.X);
            Objects.Add(new WaterReflection((ridge + RiverTop) / 2f, pyramid));
        }

        var boat = new Boat(-0.60f, -0.47f);
        Objects.Add(new WaterReflection(-0.50f, boat)); // mirrored around the keel
        Objects.Add(backDunes);
        Objects.Add(boat);

        Objects.Add(new Dunes(-0.72f, 0.04f, 1.6f, 2.0f, -1.2f,
            new Color4(0.80f, 0.60f, 0.30f, 1f), new Color4(0.62f, 0.44f, 0.20f, 1f)));

        Objects.Add(new Palm(1.15f, -0.80f, 0.55f, 0f));
        Objects.Add(new Palm(-1.30f, -0.82f, 0.45f, 1.7f));

        // weather effects go in front of everything; the lightning flash is last
        Objects.Add(new Rain());
        Objects.Add(new Sandstorm());
        Objects.Add(_lightning);
    }

    // a click makes a bolt strike at that x
    public override void OnClick(float worldX, float worldY) => _lightning.Strike(worldX);
}