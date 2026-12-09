using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Sun : SceneObject
{
    private const int RayCount = 12;
    private const float RaySpeed = 0.3f; // radians per second

    private readonly Mesh _disc;
    private readonly Mesh _ray;
    private float _time;
    private readonly float _radius;
    private float _alpha;

    public Sun(float x, float y, float radius)
    {
        Lit = false;
        Position = new Vector2(x, y);
        _radius = radius;

        _disc = Register(ShapeFactory.CircleFilled(0f, 0f, radius,
            new Color4(1f, 1f, 0.85f, 1f), new Color4(1f, 0.85f, 0.35f, 1f)));

        // one ray pointing up, fading out; the other rays reuse it rotated
        _ray = Register(ShapeFactory.Line(0f, radius * 1.25f, 0f, radius * 1.75f,
            new Color4(1f, 0.9f, 0.4f, 1f), new Color4(1f, 0.9f, 0.4f, 0f)));
    }

    // can be picked up only while it is visible
    public override float PickRadius => _alpha > 0.3f ? _radius * 1.3f : 0f;

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _time += deltaTime;

        Rotation += RaySpeed * deltaTime; // rays turn
        float pulse = 1f + 0.06f * MathF.Sin(_time * 2f); // whole sun grows and shrinks
        Scale = new Vector2(pulse, pulse);

        // fades with the weather and disappears at night
        _alpha = weather.Current.SunVisibility * weather.Daylight;
    }

    public override void Draw(Shader shader)
    {
        if (_alpha < 0.01f) return;

        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _alpha));

        DrawMesh(shader, _disc, ModelMatrix);
        for (int i = 0; i < RayCount; i++)
        {
            float angle = i * MathHelper.TwoPi / RayCount;
            DrawMesh(shader, _ray, Matrix4.CreateRotationZ(angle) * ModelMatrix);
        }

        shader.SetVector4("uTint", Vector4.One);
    }
}