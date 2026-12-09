using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Street lamp: pole, arm and lamp head, with a glow and a cone of light when it is on
public class StreetLight : SceneObject
{
    private const float Height = 0.42f;
    private const float ArmLength = 0.11f;

    private readonly Mesh _pole;
    private readonly Mesh _head;
    private readonly Mesh _glow;
    private readonly Mesh _cone;
    private Vector3 _ambient = Vector3.One;
    private float _lightsOn;

    // facingLeft mirrors the lamp so the arm points the other way
    public StreetLight(float x, float baseY, bool facingLeft)
    {
        Lit = false; // the light must not be darkened, so the ambient light is applied through the tint
        Position = new Vector2(x, baseY);
        Scale = new Vector2(facingLeft ? -1f : 1f, 1f);

        var steel = new Color4(0.20f, 0.22f, 0.26f, 1f);
        var steelDark = new Color4(0.12f, 0.13f, 0.16f, 1f);

        _pole = Register(new MeshBuilder()
            .Trapezoid(0f, 0f, 0.014f, Height, 0.008f, steel, steelDark)
            .Trapezoid(ArmLength / 2f, Height - 0.004f, ArmLength / 2f, Height + 0.006f, ArmLength / 2f, steel, steelDark)
            .Build(PrimitiveType.Triangles));

        _head = Register(ShapeFactory.EllipseFilled(ArmLength, Height - 0.008f, 0.024f, 0.009f,
            new Color4(0.80f, 0.80f, 0.76f, 1f)));

        float lampY = Height - 0.016f;
        _glow = Register(ShapeFactory.CircleFilled(ArmLength, lampY, 0.09f,
            new Color4(1f, 0.92f, 0.60f, 0.8f), new Color4(1f, 0.92f, 0.60f, 0f)));

        // light falling to the ground, fading out
        var top = new Color4(1f, 0.90f, 0.55f, 0.35f);
        var ground = new Color4(1f, 0.90f, 0.55f, 0f);
        _cone = Register(new MeshBuilder()
            .Add(ArmLength, lampY, top).Add(ArmLength - 0.22f, 0.01f, ground).Add(ArmLength + 0.22f, 0.01f, ground)
            .Build(PrimitiveType.Triangles));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _ambient = weather.Ambient;
        _lightsOn = weather.LightsOn;
    }

    public override void Draw(Shader shader)
    {
        var model = ModelMatrix;

        shader.SetVector4("uTint", new Vector4(_ambient.X, _ambient.Y, _ambient.Z, 1f));
        DrawMesh(shader, _pole, model);
        DrawMesh(shader, _head, model);

        if (_lightsOn > 0.01f)
        {
            shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _lightsOn));
            DrawMesh(shader, _cone, model);
            DrawMesh(shader, _glow, model);
        }

        shader.SetVector4("uTint", Vector4.One);
    }
}