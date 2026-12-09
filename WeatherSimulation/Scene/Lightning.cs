using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// A jagged bolt (Line Strip) and a flash of the whole sky
public class Lightning : SceneObject
{
    private const int Segments = 14;
    private const float Duration = 0.4f;  // seconds a strike stays visible
    private const float TopY = 0.95f;     // the bolt starts in the clouds
    private const float GroundY = -0.15f; // and ends at the horizon

    private static readonly float[] GlowOffsets = { -0.006f, 0.006f };

    // the sound system listens to this and plays the thunder; the argument is the x of the bolt
    public static event Action<float>? Struck;

    private readonly Mesh _bolt;
    private readonly Mesh _flash;
    private float _age = Duration; // starts expired, so nothing is shown
    private float _intensity;
    private float _nextStrike = 2f; // countdown for random strikes in a thunderstorm

    public Lightning()
    {
        Lit = false;

        // the bolt's vertices are filled in by Strike
        _bolt = Register(new Mesh(new float[(Segments + 1) * 6], PrimitiveType.LineStrip, BufferUsageHint.DynamicDraw));

        var white = new Color4(0.9f, 0.93f, 1f, 1f);
        float w = WorldHalfWidth;
        _flash = Register(new MeshBuilder()
            .Add(-w, 1.2f, white).Add(w, 1.2f, white)
            .Add(-w, -1.2f, white).Add(w, -1.2f, white)
            .Build(PrimitiveType.TriangleStrip));
    }

    // builds a new bolt starting at x and starts the flash
    public void Strike(float x)
    {
        Struck?.Invoke(x);

        var builder = new MeshBuilder();
        var white = new Color4(1f, 1f, 1f, 1f);

        for (int i = 0; i <= Segments; i++)
        {
            float t = i / (float)Segments;
            builder.Add(x, TopY + (GroundY - TopY) * t, white);
            x += (Random.Shared.NextSingle() - 0.5f) * 0.2f; // random sideways step makes it jagged
        }

        _bolt.Update(builder.ToArray());
        _age = 0f;
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _age += deltaTime;

        float life = Math.Max(0f, 1f - _age / Duration);
        _intensity = life * (0.6f + 0.4f * MathF.Sin(_age * 70f)); // fades out with a quick flicker

        // in a thunderstorm a bolt strikes every few seconds
        if (weather.Type == WeatherType.Thunderstorm)
        {
            _nextStrike -= deltaTime;
            if (_nextStrike <= 0f)
            {
                Strike((Random.Shared.NextSingle() * 2f - 1f) * 1.6f);
                _nextStrike = 1.5f + Random.Shared.NextSingle() * 3.5f;
            }
        }
    }

    public override void Draw(Shader shader)
    {
        if (_age >= Duration) return;

        // the whole sky flashes
        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, 0.45f * _intensity));
        DrawMesh(shader, _flash, ModelMatrix);

        // two dim bluish copies shifted to each side make the thin line look thicker
        foreach (float offset in GlowOffsets)
        {
            shader.SetVector4("uTint", new Vector4(0.6f, 0.7f, 1f, 0.4f * _intensity));
            DrawMesh(shader, _bolt, Matrix4.CreateTranslation(offset, 0f, 0f));
        }

        // bright white core
        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, Math.Min(1f, 1.6f * _intensity)));
        DrawMesh(shader, _bolt, ModelMatrix);

        shader.SetVector4("uTint", Vector4.One);
    }
}