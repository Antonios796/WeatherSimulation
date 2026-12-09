using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Small car seen from the side. A negative speed drives left, so the car is mirrored.
public class Car : SceneObject
{
    private static readonly float[] WheelX = { -0.05f, 0.05f };

    private readonly Mesh _body;
    private readonly Mesh _wheel;
    private readonly Mesh _lights;
    private readonly float _speed; // world units per second
    private Vector3 _ambient = Vector3.One;
    private float _lightsOn;
    private float _traffic = 1f; // 1 = normal speed

    public Car(float x, float y, float size, float speed, Color4 bodyColor, Color4 roofColor)
    {
        Lit = false; // headlights must not be darkened, so the ambient light is applied through the tint
        Position = new Vector2(x, y);
        Scale = new Vector2(speed >= 0f ? size : -size, size);
        _speed = speed;

        var shade = new Color4(bodyColor.R * 0.7f, bodyColor.G * 0.7f, bodyColor.B * 0.7f, 1f);
        var roofShade = new Color4(roofColor.R * 0.7f, roofColor.G * 0.7f, roofColor.B * 0.7f, 1f);
        var glass = new Color4(0.35f, 0.45f, 0.55f, 1f);

        // lower body, cabin, window; later parts are drawn over earlier ones
        _body = Register(new MeshBuilder()
            .Trapezoid(0f, 0.012f, 0.08f, 0.045f, 0.08f, bodyColor, shade)
            .Trapezoid(-0.005f, 0.045f, 0.05f, 0.078f, 0.03f, roofColor, roofShade)
            .Trapezoid(-0.005f, 0.05f, 0.04f, 0.072f, 0.026f, glass, glass)
            .Build(PrimitiveType.Triangles));

        _wheel = Register(ShapeFactory.CircleFilled(0f, 0f, 0.014f, new Color4(0.08f, 0.08f, 0.09f, 1f)));

        // headlight beam in front (fades out), red tail light behind
        var beam = new Color4(1f, 0.95f, 0.70f, 0.6f);
        var beamEnd = new Color4(1f, 0.95f, 0.70f, 0f);
        var red = new Color4(1f, 0.1f, 0.1f, 1f);
        _lights = Register(new MeshBuilder()
            .Add(0.08f, 0.03f, beam).Add(0.34f, 0.055f, beamEnd).Add(0.34f, 0.005f, beamEnd)
            .Trapezoid(-0.081f, 0.028f, 0.004f, 0.042f, 0.004f, red, red)
            .Build(PrimitiveType.Triangles));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _ambient = weather.Ambient;
        _lightsOn = weather.LightsOn;
        _traffic = 1f - 0.4f * weather.Current.Rain; // slower in the rain

        Position.X += _speed * _traffic * deltaTime;
        WrapHorizontally();
    }

    public override void Draw(Shader shader)
    {
        var model = ModelMatrix;

        shader.SetVector4("uTint", new Vector4(_ambient.X, _ambient.Y, _ambient.Z, 1f));
        DrawMesh(shader, _body, model);
        foreach (float wx in WheelX)
            DrawMesh(shader, _wheel, Matrix4.CreateTranslation(wx, 0.014f, 0f) * model);

        if (_lightsOn > 0.01f)
        {
            shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _lightsOn));
            DrawMesh(shader, _lights, model);
        }

        shader.SetVector4("uTint", Vector4.One);
    }
}