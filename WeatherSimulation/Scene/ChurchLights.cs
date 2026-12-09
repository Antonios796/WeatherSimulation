using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// The glowing part of the church: lit windows and a soft glow around the crosses
public class ChurchLights : SceneObject
{
    private readonly Mesh _windows;
    private readonly Mesh _halo;
    private float _lightsOn;

    public ChurchLights(Church church)
    {
        Lit = false; // light sources are not darkened by the ambient light
        Position = church.Position;

        var builder = new MeshBuilder();
        Church.AddWindows(builder, new Color4(1f, 0.78f, 0.35f, 1f), new Color4(1f, 0.86f, 0.55f, 1f));
        _windows = Register(builder.Build(PrimitiveType.Triangles));

        _halo = Register(ShapeFactory.CircleFilled(0f, 0f, 0.07f,
            new Color4(0.75f, 0.88f, 1f, 0.55f), new Color4(0.75f, 0.88f, 1f, 0f)));
    }

    public override void Update(float deltaTime, WeatherManager weather) => _lightsOn = weather.LightsOn;

    public override void Draw(Shader shader)
    {
        if (_lightsOn < 0.01f) return;

        var model = ModelMatrix;
        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _lightsOn));

        DrawMesh(shader, _windows, model);
        foreach (var center in Church.CrossCenters)
            DrawMesh(shader, _halo, Matrix4.CreateTranslation(center.X, center.Y, 0f) * model);

        shader.SetVector4("uTint", Vector4.One);
    }
}