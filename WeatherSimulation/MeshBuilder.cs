using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Collects vertices (x, y, color) and builds a Mesh from them
public class MeshBuilder
{
    private readonly List<float> _data = new();

    public MeshBuilder Add(float x, float y, Color4 color)
    {
        _data.AddRange(new[] { x, y, color.R, color.G, color.B, color.A });
        return this;
    }

    // trapezoid around cx, from (y0, half-width h0) up to (y1, h1), as two triangles; the left and right edges can have different colors
    public MeshBuilder Trapezoid(float cx, float y0, float h0, float y1, float h1, Color4 left, Color4 right)
    {
        return Add(cx - h0, y0, left).Add(cx + h0, y0, right).Add(cx - h1, y1, left)
              .Add(cx + h0, y0, right).Add(cx + h1, y1, right).Add(cx - h1, y1, left);
    }

    public float[] ToArray() => _data.ToArray();

    public Mesh Build(PrimitiveType primitive) => new(_data.ToArray(), primitive);
}