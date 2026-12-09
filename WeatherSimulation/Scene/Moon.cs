using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Moon : SceneObject
{
    // each crater: x and y offset in moon radii, scale relative to the base crater mesh
    private static readonly (float dx, float dy, float scale)[] Craters =
    {
        (-0.30f, 0.25f, 1.0f),
        (0.28f, -0.22f, 1.4f),
        (0.12f, 0.42f, 0.7f)
    };

    private readonly Mesh _disc;
    private readonly Mesh _crater;
    private readonly float _radius;
    private float _alpha;

    public Moon(float x, float y, float radius)
    {
        Lit = false;
        Position = new Vector2(x, y);
        _radius = radius;

        _disc = Register(ShapeFactory.CircleFilled(0f, 0f, radius,
            new Color4(0.97f, 0.97f, 1f, 1f), new Color4(0.78f, 0.80f, 0.92f, 1f)));
        _crater = Register(ShapeFactory.CircleFilled(0f, 0f, radius * 0.18f,
            new Color4(0.66f, 0.68f, 0.82f, 0.9f)));
    }

    // can be picked up only while it is visible
    public override float PickRadius => _alpha > 0.3f ? _radius * 1.2f : 0f;

    public override void Update(float deltaTime, WeatherManager weather)
    {
        // visible at night, dimmer behind heavy cloud
        _alpha = (1f - weather.Daylight) * (1f - 0.6f * weather.Current.CloudCover);
    }

    public override void Draw(Shader shader)
    {
        if (_alpha < 0.01f) return;

        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _alpha));

        DrawMesh(shader, _disc, ModelMatrix);
        foreach (var (dx, dy, scale) in Craters)
        {
            var crater = Matrix4.CreateScale(scale) * Matrix4.CreateTranslation(dx * _radius, dy * _radius, 0f);
            DrawMesh(shader, _crater, crater * ModelMatrix);
        }

        shader.SetVector4("uTint", Vector4.One);
    }
}