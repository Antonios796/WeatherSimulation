using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Pyramid : SceneObject
{
    private readonly Mesh _mesh;

    public Pyramid(float x, float baseY, float width, float height)
    {
        Position = new Vector2(x, baseY);

        var light = new Color4(0.95f, 0.80f, 0.48f, 1f); // sunlit face
        var shade = new Color4(0.72f, 0.55f, 0.28f, 1f); // shaded face
        float half = width / 2f;

        // two triangles sharing the apex edge; the right face is in shade
        _mesh = Register(new MeshBuilder()
            .Add(0f, height, light).Add(-half, 0f, light).Add(0f, 0f, light)
            .Add(0f, height, shade).Add(0f, 0f, shade).Add(half, 0f, shade)
            .Build(PrimitiveType.Triangles));
    }

    public override void Draw(Shader shader) => DrawMesh(shader, _mesh, ModelMatrix);
}