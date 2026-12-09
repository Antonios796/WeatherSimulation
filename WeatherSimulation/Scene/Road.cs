using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Quay and road at the bottom of the city: sidewalk, asphalt and dashed lane line (Lines)
public class Road : SceneObject
{
    private const float SidewalkHeight = 0.08f;
    private const float BottomY = -1.2f;

    private readonly Mesh _ground;
    private readonly Mesh _dashes;

    public Road(float topY)
    {
        float w = WorldHalfWidth;
        float curbY = topY - SidewalkHeight;

        var walkTop = new Color4(0.64f, 0.62f, 0.58f, 1f);
        var walkBottom = new Color4(0.48f, 0.46f, 0.43f, 1f);
        var asphaltTop = new Color4(0.26f, 0.26f, 0.29f, 1f);
        var asphaltBottom = new Color4(0.12f, 0.12f, 0.14f, 1f);

        // two strips one above the other, written as triangles
        _ground = Register(new MeshBuilder()
            .Add(-w, topY, walkTop).Add(-w, curbY, walkBottom).Add(w, topY, walkTop)
            .Add(w, topY, walkTop).Add(-w, curbY, walkBottom).Add(w, curbY, walkBottom)
            .Add(-w, curbY, asphaltTop).Add(-w, BottomY, asphaltBottom).Add(w, curbY, asphaltTop)
            .Add(w, curbY, asphaltTop).Add(-w, BottomY, asphaltBottom).Add(w, BottomY, asphaltBottom)
            .Build(PrimitiveType.Triangles));

        var dashes = new MeshBuilder();
        var white = new Color4(0.9f, 0.9f, 0.85f, 0.7f);
        float laneY = (curbY + BottomY) / 2f - 0.02f;
        for (float x = -w; x < w; x += 0.4f)
            dashes.Add(x, laneY, white).Add(x + 0.2f, laneY, white);
        _dashes = Register(dashes.Build(PrimitiveType.Lines));
    }

    public override void Draw(Shader shader)
    {
        DrawMesh(shader, _ground, ModelMatrix);
        DrawMesh(shader, _dashes, ModelMatrix);
    }
}