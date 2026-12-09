using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Sky : SceneObject
{
    private readonly Mesh _mesh;

    public Sky()
    {
        Lit = false; // the sky has its own colors

        _mesh = Register(new Mesh(
            Vertices(new Vector3(0.18f, 0.42f, 0.78f), new Vector3(0.98f, 0.86f, 0.62f)),
            PrimitiveType.TriangleStrip,
            BufferUsageHint.DynamicDraw));
    }

    // the colors follow the weather and the time of day, so the vertices are rewritten each frame
    public override void Update(float deltaTime, WeatherManager weather)
        => _mesh.Update(Vertices(weather.SkyTop, weather.SkyHorizon));

    public override void Draw(Shader shader) => DrawMesh(shader, _mesh, ModelMatrix);

    // three rows of two vertices: top color above, horizon color from the horizon down
    private static float[] Vertices(Vector3 topRgb, Vector3 horizonRgb)
    {
        var top = new Color4(topRgb.X, topRgb.Y, topRgb.Z, 1f);
        var horizon = new Color4(horizonRgb.X, horizonRgb.Y, horizonRgb.Z, 1f);
        float w = WorldHalfWidth;

        return new MeshBuilder()
            .Add(-w, 1.2f, top).Add(w, 1.2f, top)
            .Add(-w, -0.15f, horizon).Add(w, -0.15f, horizon)
            .Add(-w, -1.2f, horizon).Add(w, -1.2f, horizon)
            .ToArray();
    }
}