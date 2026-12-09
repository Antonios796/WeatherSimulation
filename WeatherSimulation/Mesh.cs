using OpenTK.Graphics.OpenGL4;

namespace WeatherSimulation;

// Holds one set of vertices on the GPU. Vertex layout: x, y, r, g, b, a
public class Mesh : IDisposable
{
    private const int FloatsPerVertex = 6;

    private readonly int _vao;
    private readonly int _vbo;
    private readonly int _vertexCount;
    private readonly PrimitiveType _primitive;

    public Mesh(float[] vertices, PrimitiveType primitive, BufferUsageHint usage = BufferUsageHint.StaticDraw)
    {
        _primitive = primitive;
        _vertexCount = vertices.Length / FloatsPerVertex;

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, usage);

        int stride = FloatsPerVertex * sizeof(float);

        // attribute 0 = position (2 floats), attribute 1 = color (4 floats)
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, stride, 2 * sizeof(float));
        GL.EnableVertexAttribArray(1);

        GL.BindVertexArray(0);
    }

    // replaces the vertex data of a mesh that changes over time (same vertex count)
    public void Update(float[] vertices)
    {
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, vertices.Length * sizeof(float), vertices);
    }

    public void Draw() => Draw(_vertexCount);

    // draws only the first vertexCount vertices (used by particle systems)
    public void Draw(int vertexCount)
    {
        GL.BindVertexArray(_vao);
        GL.DrawArrays(_primitive, 0, Math.Min(vertexCount, _vertexCount));
    }

    public void Dispose()
    {
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
    }
}