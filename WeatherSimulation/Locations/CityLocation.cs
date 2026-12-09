using OpenTK.Mathematics;

namespace WeatherSimulation;

public class CityLocation : Location
{
    private const float Waterline = -0.45f; // river surface; the near skyline and the mosque stand on it
    private const float DeckY = -0.62f;
    private const float QuayTop = -0.80f;

    private static readonly Color4[] FarPalette =
    {
        new(0.66f, 0.66f, 0.72f, 1f), new(0.62f, 0.64f, 0.70f, 1f), new(0.70f, 0.68f, 0.70f, 1f)
    };

    private static readonly Color4[] NearPalette =
    {
        new(0.55f, 0.45f, 0.36f, 1f), new(0.62f, 0.52f, 0.40f, 1f),
        new(0.50f, 0.48f, 0.46f, 1f), new(0.45f, 0.40f, 0.38f, 1f)
    };

    private readonly Lightning _lightning = new();

    public CityLocation(WeatherManager weather) : base(weather)
    {
        Objects.Add(new Sky());
        Objects.Add(new Stars(120));
        Objects.Add(new Sun(0.40f, 0.58f, 0.13f));
        Objects.Add(new Moon(-0.30f, 0.65f, 0.11f));

        // seven clouds; the cloud cover of the weather decides how many are shown
        Objects.Add(new Cloud(-0.60f, 0.70f, 1.0f, 0.045f, 0.05f));
        Objects.Add(new Cloud(1.00f, 0.80f, 1.3f, 0.030f, 0.20f));
        Objects.Add(new Cloud(-1.40f, 0.52f, 0.8f, 0.065f, 0.35f));
        Objects.Add(new Cloud(1.60f, 0.62f, 1.1f, 0.040f, 0.50f));
        Objects.Add(new Cloud(0.00f, 0.90f, 1.5f, 0.025f, 0.65f));
        Objects.Add(new Cloud(0.50f, 0.48f, 0.9f, 0.055f, 0.80f));
        Objects.Add(new Cloud(-1.00f, 0.84f, 1.2f, 0.035f, 0.95f));

        // far skyline: tall, hazy, mostly hidden by the near one
        var farSkyline = new Skyline(-0.50f, 0.30f, 0.62f, 0.18f, 0.34f, 11, FarPalette, 0.25f);
        Objects.Add(farSkyline);
        Objects.Add(new SkylineWindows(farSkyline));

        var nearSkyline = new Skyline(Waterline, 0.12f, 0.42f, 0.14f, 0.32f, 23, NearPalette, 0.6f);
        Objects.Add(nearSkyline);
        Objects.Add(new SkylineWindows(nearSkyline));

        var mosque = new Mosque(-0.55f, Waterline);
        Objects.Add(mosque);

        // church on the other side of the bridge span; its lights are a separate object because they glow
        var church = new Church(0.55f, Waterline);
        Objects.Add(church);
        Objects.Add(new ChurchLights(church));

        // the river covers the bottom of the far buildings
        Objects.Add(new River(Waterline, QuayTop));

        // reflections: buildings flipped around the waterline, and the windows mirrored dimmer
        Objects.Add(new WaterReflection(Waterline, nearSkyline, mosque, church));
        Objects.Add(new SkylineWindows(nearSkyline, Waterline));

        Objects.Add(new Bridge(DeckY));

        // the lane going left is farther away, so it is drawn first
        Objects.Add(new Car(1.50f, DeckY + 0.012f, 0.7f, -0.28f, new Color4(0.95f, 0.95f, 0.95f, 1f), new Color4(0.95f, 0.95f, 0.95f, 1f)));
        Objects.Add(new Car(-0.40f, DeckY + 0.012f, 0.7f, -0.20f, new Color4(0.95f, 0.80f, 0.15f, 1f), new Color4(0.95f, 0.80f, 0.15f, 1f)));
        Objects.Add(new Car(-1.20f, DeckY, 0.8f, 0.32f, new Color4(0.10f, 0.10f, 0.12f, 1f), new Color4(0.95f, 0.95f, 0.95f, 1f))); // black and white taxi
        Objects.Add(new Car(0.60f, DeckY, 0.8f, 0.22f, new Color4(0.75f, 0.15f, 0.15f, 1f), new Color4(0.75f, 0.15f, 0.15f, 1f)));

        Objects.Add(new Road(QuayTop));

        float lampBase = QuayTop - 0.06f;
        Objects.Add(new StreetLight(-1.50f, lampBase, false));
        Objects.Add(new StreetLight(-0.50f, lampBase, true));
        Objects.Add(new StreetLight(0.50f, lampBase, false));
        Objects.Add(new StreetLight(1.50f, lampBase, true));

        // weather effects go in front of everything; the lightning flash is last
        Objects.Add(new Rain());
        Objects.Add(new Sandstorm());
        Objects.Add(_lightning);
    }

    // a click makes a bolt strike at that x
    public override void OnClick(float worldX, float worldY) => _lightning.Strike(worldX);
}