using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Lamp glow and a sweeping beam; on at night and in storms or sand
public class LighthouseBeam : SceneObject
{
    private const float Length = 1.9f;
    private const float Spread = 0.07f;
    private const float TurnSpeed = 0.8f; // radians per second

    private readonly Mesh _beam;
    private readonly Mesh _glow;
    private float _angle = 0.5f;
    private float _intensity;

    public LighthouseBeam(Lighthouse lighthouse)
    {
        Lit = false; // it is a light source, not lit by the ambient light
        Position = lighthouse.LampPosition;

        // one triangle pointing right that fades out at the far end
        _beam = Register(new MeshBuilder()
            .Add(0f, 0f, new Color4(1f, 0.95f, 0.7f, 0.85f))
            .Add(Length, Spread, new Color4(1f, 0.95f, 0.7f, 0f))
            .Add(Length, -Spread, new Color4(1f, 0.95f, 0.7f, 0f))
            .Build(PrimitiveType.Triangles));

        _glow = Register(ShapeFactory.CircleFilled(0f, 0f, 0.12f,
            new Color4(1f, 0.95f, 0.6f, 0.9f), new Color4(1f, 0.95f, 0.6f, 0f)));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        // a beam turning in 3D, seen from the front: it shrinks to nothing, then comes out on the other side
        _angle += TurnSpeed * deltaTime;
        Scale.X = MathF.Cos(_angle);

        _intensity = weather.LightsOn;
    }

    public override void Draw(Shader shader)
    {
        if (_intensity < 0.01f) return;

        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _intensity));
        DrawMesh(shader, _glow, Matrix4.CreateTranslation(Position.X, Position.Y, 0f)); // glow is not squeezed by Scale
        DrawMesh(shader, _beam, ModelMatrix);
        shader.SetVector4("uTint", Vector4.One);
    }
}