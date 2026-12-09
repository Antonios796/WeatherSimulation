using OpenTK.Mathematics;

namespace WeatherSimulation;

public enum WeatherType
{
    Sunny,
    ScatteredClouds,
    Rain,
    Thunderstorm,
    Khamsin
}

// Everything that changes with the weather; blended smoothly when the weather switches
public readonly record struct WeatherProfile(
    Vector3 SkyTop,
    Vector3 SkyHorizon,
    Vector3 Ambient,      // multiplies the color of lit objects
    Vector3 CloudColor,
    float CloudCover,     // 0 = clear sky, 1 = fully overcast
    float SunVisibility,
    float Rain,           // 0 = dry, 1 = downpour
    float Sand)           // 0 = clear air, 1 = full sandstorm
{
    public static WeatherProfile Lerp(WeatherProfile a, WeatherProfile b, float t) => new(
        Vector3.Lerp(a.SkyTop, b.SkyTop, t),
        Vector3.Lerp(a.SkyHorizon, b.SkyHorizon, t),
        Vector3.Lerp(a.Ambient, b.Ambient, t),
        Vector3.Lerp(a.CloudColor, b.CloudColor, t),
        MathHelper.Lerp(a.CloudCover, b.CloudCover, t),
        MathHelper.Lerp(a.SunVisibility, b.SunVisibility, t),
        MathHelper.Lerp(a.Rain, b.Rain, t),
        MathHelper.Lerp(a.Sand, b.Sand, t));
}