using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// One layer of sea: a Triangle Strip with a moving wave on top, rewritten every frame
public class Waves : SceneObject
{
    private const int Columns = 160;

    private readonly float _baseY;
    private readonly float _amplitude;
    private readonly float _wavelength;
    private readonly float _speed;   // how fast the waves travel, radians per second
    private readonly float _bottomY;
    private readonly Color4 _topColor;
    private readonly Color4 _bottomColor;
    private readonly Mesh _body;
    private readonly Mesh _crest;    // light line along the top edge
    private float _phase;
    private float _roughness = 1f;   // 1 = calm, higher in storms

    public Waves(float baseY, float amplitude, float wavelength, float speed, float bottomY,
        Color4 topColor, Color4 bottomColor)
    {
        _baseY = baseY;
        _amplitude = amplitude;
        _wavelength = wavelength;
        _speed = speed;
        _bottomY = bottomY;
        _topColor = topColor;
        _bottomColor = bottomColor;

        _body = Register(new Mesh(BodyVertices(), PrimitiveType.TriangleStrip, BufferUsageHint.DynamicDraw));
        _crest = Register(new Mesh(CrestVertices(), PrimitiveType.LineStrip, BufferUsageHint.DynamicDraw));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        // rain makes the waves taller; the wind pushes them (and can turn them around)
        _roughness = 1f + 1.5f * weather.Current.Rain;
        _phase += (_speed + 1.5f * weather.Wind) * deltaTime;

        _body.Update(BodyVertices());
        _crest.Update(CrestVertices());
    }

    // height of the wave edge at x: two sine waves with different wavelengths
    public float RidgeY(float x)
    {
        float k = MathHelper.TwoPi / _wavelength;
        float wave = MathF.Sin(k * x - _phase) + 0.4f * MathF.Sin(2.1f * k * x - 1.7f * _phase + 1.3f);
        return _baseY + _amplitude * _roughness * wave;
    }

    public override void Draw(Shader shader)
    {
        DrawMesh(shader, _body, ModelMatrix);

        // crest line, more visible in rough weather
        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, Math.Min(1f, 0.5f * _roughness)));
        DrawMesh(shader, _crest, ModelMatrix);
        shader.SetVector4("uTint", Vector4.One);
    }

    private float ColumnX(int i) => -WorldHalfWidth + 2f * WorldHalfWidth * i / Columns;

    // two vertices per column: the wave edge and the bottom
    private float[] BodyVertices()
    {
        var builder = new MeshBuilder();

        for (int i = 0; i <= Columns; i++)
        {
            float x = ColumnX(i);
            builder.Add(x, RidgeY(x), _topColor).Add(x, _bottomY, _bottomColor);
        }

        return builder.ToArray();
    }

    private float[] CrestVertices()
    {
        var builder = new MeshBuilder();
        var foam = new Color4(1f, 1f, 1f, 0.5f);

        for (int i = 0; i <= Columns; i++)
        {
            float x = ColumnX(i);
            builder.Add(x, RidgeY(x), foam);
        }

        return builder.ToArray();
    }
}