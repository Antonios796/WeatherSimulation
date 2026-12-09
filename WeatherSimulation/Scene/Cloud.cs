using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Cloud : SceneObject
{
    // each puff: x offset, y offset, scale relative to the base puff mesh
    private static readonly (float dx, float dy, float scale)[] Puffs =
    {
        (-0.16f, -0.01f, 0.8f),
        (-0.06f, 0.04f, 1.1f),
        (0.06f, 0.05f, 1.3f),
        (0.17f, 0.00f, 0.9f),
        (0.00f, -0.02f, 1.0f)
    };

    private readonly Mesh _puff;
    private readonly float _speed;     // own drift, world units per second
    private readonly float _threshold; // shown only when the cloud cover is above this
    private float _visibility;         // 0..1, eased so clouds fade in and out
    private Vector3 _color = Vector3.One;

    public Cloud(float x, float y, float size, float speed, float threshold)
    {
        Position = new Vector2(x, y);
        Scale = new Vector2(size, size);
        _speed = speed;
        _threshold = threshold;

        // soft puff: mostly opaque in the middle, fully transparent at the edge
        _puff = Register(ShapeFactory.CircleFilled(0f, 0f, 0.1f,
            new Color4(1f, 1f, 1f, 0.9f), new Color4(1f, 1f, 1f, 0f)));
    }

    // only a cloud that can be seen can be picked up
    public override float PickRadius => _visibility > 0.3f ? 0.22f * Scale.X : 0f;

    public override void Update(float deltaTime, WeatherManager weather)
    {
        // the wind pushes the cloud along (and can reverse it), but not while the mouse holds it
        if (!Held)
        {
            Position.X += (_speed + weather.Wind * 0.15f) * deltaTime;
            WrapHorizontally();
        }

        float target = weather.Current.CloudCover > _threshold ? 1f : 0f;
        _visibility = MathHelper.Lerp(_visibility, target, 1f - MathF.Exp(-2f * deltaTime));
        _color = weather.Current.CloudColor;
    }

    public override void Draw(Shader shader)
    {
        if (_visibility < 0.01f) return;

        shader.SetVector4("uTint", new Vector4(_color.X, _color.Y, _color.Z, _visibility));

        foreach (var (dx, dy, scale) in Puffs)
        {
            var puff = Matrix4.CreateScale(scale) * Matrix4.CreateTranslation(dx, dy, 0f);
            DrawMesh(shader, _puff, puff * ModelMatrix);
        }

        shader.SetVector4("uTint", Vector4.One);
    }
}