using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Khamsin: an orange veil over the scene plus grains of sand blown sideways
public class Sandstorm : SceneObject
{
    private const int MaxGrains = 700;
    private const int FloatsPerGrain = 6;

    private readonly float[] _x = new float[MaxGrains];
    private readonly float[] _y = new float[MaxGrains];
    private readonly float[] _speed = new float[MaxGrains]; // own speed, world units per second
    private readonly float[] _phase = new float[MaxGrains]; // offsets the swirl of each grain
    private readonly float[] _vertices = new float[MaxGrains * FloatsPerGrain];
    private readonly Mesh _grains;
    private readonly Mesh _haze;
    private int _activeGrains;
    private float _hazeAlpha;
    private float _time;

    public Sandstorm()
    {
        Lit = false;

        for (int i = 0; i < MaxGrains; i++)
        {
            _x[i] = (Random.Shared.NextSingle() * 2f - 1f) * WrapX;
            _y[i] = Random.Shared.NextSingle() * 2f - 1f;
            _speed[i] = 0.8f + Random.Shared.NextSingle();
            _phase[i] = Random.Shared.NextSingle() * MathHelper.TwoPi;

            // sandy color with a little brightness variation; written once
            float shade = 0.8f + 0.2f * Random.Shared.NextSingle();
            int v = i * FloatsPerGrain;
            _vertices[v + 2] = 0.95f * shade;
            _vertices[v + 3] = 0.78f * shade;
            _vertices[v + 4] = 0.45f * shade;
            _vertices[v + 5] = 0.8f;
        }

        _grains = Register(new Mesh(_vertices, PrimitiveType.Points, BufferUsageHint.DynamicDraw));

        // full-screen orange veil, its opacity follows the strength of the storm
        var dust = new Color4(0.92f, 0.62f, 0.28f, 1f);
        float w = WorldHalfWidth;
        _haze = Register(new MeshBuilder()
            .Add(-w, 1.2f, dust).Add(w, 1.2f, dust)
            .Add(-w, -1.2f, dust).Add(w, -1.2f, dust)
            .Build(PrimitiveType.TriangleStrip));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _time += deltaTime;

        float strength = weather.Current.Sand;
        _activeGrains = Math.Min(MaxGrains, (int)(MaxGrains * strength));
        _hazeAlpha = 0.30f * strength * (0.85f + 0.15f * MathF.Sin(_time * 0.9f)); // slow gusts

        for (int i = 0; i < _activeGrains; i++)
        {
            // blows to the right even with no wind set; the wind keys speed it up or slow it down
            _x[i] += (_speed[i] + 1.2f * weather.Wind) * deltaTime;
            _y[i] += 0.25f * MathF.Sin(_time * 2f + _phase[i]) * deltaTime; // swirl

            if (_x[i] > WrapX) _x[i] = -WrapX;
            else if (_x[i] < -WrapX) _x[i] = WrapX;

            _vertices[i * FloatsPerGrain] = _x[i];
            _vertices[i * FloatsPerGrain + 1] = _y[i];
        }

        if (_activeGrains > 0)
            _grains.Update(_vertices);
    }

    public override void Draw(Shader shader)
    {
        if (_hazeAlpha > 0.005f)
        {
            shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _hazeAlpha));
            DrawMesh(shader, _haze, ModelMatrix);
            shader.SetVector4("uTint", Vector4.One);
        }

        if (_activeGrains > 0)
        {
            shader.SetFloat("uPointSize", 2.5f);
            shader.SetMatrix4("uModel", ModelMatrix);
            _grains.Draw(_activeGrains);
        }
    }
}