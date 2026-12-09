using OpenTK.Mathematics;

namespace WeatherSimulation;

// One shared weather system: current weather, day/night and wind
public class WeatherManager
{
    private const float WeatherEase = 1.5f;  // higher = faster blending
    private const float DayNightEase = 0.8f;
    private const float WindEase = 2f;

    private static readonly Vector3 NightSkyTop = new(0.02f, 0.04f, 0.12f);
    private static readonly Vector3 NightSkyHorizon = new(0.08f, 0.12f, 0.26f);
    private static readonly Vector3 NightAmbient = new(0.30f, 0.34f, 0.55f);

    private static readonly Dictionary<WeatherType, WeatherProfile> Profiles = new()
    {
        [WeatherType.Sunny] = new WeatherProfile(
            new Vector3(0.18f, 0.42f, 0.78f), new Vector3(0.98f, 0.86f, 0.62f),
            new Vector3(1f, 1f, 1f), new Vector3(1f, 1f, 1f), 0.10f, 1.0f, 0f, 0f),

        [WeatherType.ScatteredClouds] = new WeatherProfile(
            new Vector3(0.30f, 0.50f, 0.80f), new Vector3(0.90f, 0.86f, 0.72f),
            new Vector3(0.95f, 0.95f, 0.97f), new Vector3(0.96f, 0.96f, 0.98f), 0.55f, 0.85f, 0f, 0f),

        [WeatherType.Rain] = new WeatherProfile(
            new Vector3(0.30f, 0.36f, 0.44f), new Vector3(0.62f, 0.65f, 0.68f),
            new Vector3(0.72f, 0.76f, 0.82f), new Vector3(0.55f, 0.58f, 0.64f), 0.85f, 0.15f, 0.5f, 0f),

        [WeatherType.Thunderstorm] = new WeatherProfile(
            new Vector3(0.10f, 0.12f, 0.18f), new Vector3(0.34f, 0.36f, 0.42f),
            new Vector3(0.52f, 0.55f, 0.65f), new Vector3(0.28f, 0.30f, 0.38f), 1.0f, 0.0f, 1f, 0f),

        [WeatherType.Khamsin] = new WeatherProfile(
            new Vector3(0.78f, 0.46f, 0.14f), new Vector3(0.95f, 0.70f, 0.34f),
            new Vector3(1.00f, 0.80f, 0.55f), new Vector3(0.85f, 0.62f, 0.38f), 0.30f, 0.45f, 0f, 1f)
    };

    private float _daylightTarget = 1f;
    private float _windTarget;

    public WeatherType Type { get; private set; } = WeatherType.Sunny;
    public WeatherProfile Current { get; private set; } = Profiles[WeatherType.Sunny]; // blended, not the target
    public float Daylight { get; private set; } = 1f; // 1 = day, 0 = night
    public float Wind { get; private set; }           // -1 = strong to the left, 1 = strong to the right

    // sky and lighting blend between the weather's day colors and fixed night colors
    public Vector3 SkyTop => Vector3.Lerp(NightSkyTop, Current.SkyTop, Daylight);
    public Vector3 SkyHorizon => Vector3.Lerp(NightSkyHorizon, Current.SkyHorizon, Daylight);
    public Vector3 Ambient => Vector3.Lerp(NightAmbient, Current.Ambient, Daylight);

    // 0..1, how much artificial light is on: full at night, partly on in heavy rain or sand
    public float LightsOn => MathF.Max(1f - Daylight, 0.6f * MathF.Max(Current.Rain, Current.Sand));

    public void SetWeather(WeatherType type) => Type = type;

    public void SetDay(bool day) => _daylightTarget = day ? 1f : 0f;

    public void ChangeWind(float step) => _windTarget = Math.Clamp(_windTarget + step, -1f, 1f);

    public void Update(float deltaTime)
    {
        Current = WeatherProfile.Lerp(Current, Profiles[Type], Ease(WeatherEase, deltaTime));
        Daylight = MathHelper.Lerp(Daylight, _daylightTarget, Ease(DayNightEase, deltaTime));
        Wind = MathHelper.Lerp(Wind, _windTarget, Ease(WindEase, deltaTime));
    }

    // exponential easing: the blend looks the same at any frame rate
    private static float Ease(float speed, float deltaTime) => 1f - MathF.Exp(-speed * deltaTime);
}