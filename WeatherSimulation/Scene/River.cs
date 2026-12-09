using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

public class River : SceneObject
{
    private readonly Mesh _mesh;

    public River(float topY, float bottomY)
    {
        var surface = new Color4(0.45f, 0.72f, 0.88f, 1f);
        var deep = new Color4(0.12f, 0.35f, 0.60f, 1f);
        float w = WorldHalfWidth;

        // one strip across the whole width, lighter at the surface and darker toward the bottom
        _mesh = Register(new MeshBuilder()
            .Add(-w, topY, surface).Add(-w, bottomY, deep)
            .Add(w, topY, surface).Add(w, bottomY, deep)
            .Build(PrimitiveType.TriangleStrip));
    }

    public override void Draw(Shader shader) => DrawMesh(shader, _mesh, ModelMatrix);
}