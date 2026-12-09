using OpenTK.Mathematics;

namespace WeatherSimulation;

public abstract class SceneObject : IDisposable
{
    // backgrounds are wider than any window we expect
    protected const float WorldHalfWidth = 4f;

    // moving objects reappear on the other side after passing this x
    protected const float WrapX = 2.4f;

    private readonly List<Mesh> _meshes = new();

    public Vector2 Position;
    public float Rotation; // radians
    public Vector2 Scale = Vector2.One;
    public float Shear;    // x += y * Shear

    // lit objects are multiplied by the ambient light; the sky, sun, moon and stars are not
    public bool Lit = true;

    // how close (world units) the mouse must be to pick this object up; 0 = it can't be dragged
    public virtual float PickRadius => 0f;

    // true while the mouse holds the object, so its own movement stops
    public bool Held;

    public virtual void Update(float deltaTime, WeatherManager weather) { }

    public abstract void Draw(Shader shader);

    // scale, then shear, then rotate, then move
    protected Matrix4 ModelMatrix =>
        Matrix4.CreateScale(Scale.X, Scale.Y, 1f)
        * new Matrix4(1f, 0f, 0f, 0f,
                      Shear, 1f, 0f, 0f,
                      0f, 0f, 1f, 0f,
                      0f, 0f, 0f, 1f)
        * Matrix4.CreateRotationZ(Rotation)
        * Matrix4.CreateTranslation(Position.X, Position.Y, 0f);

    protected void WrapHorizontally()
    {
        if (Position.X > WrapX) Position.X = -WrapX;
        else if (Position.X < -WrapX) Position.X = WrapX;
    }

    // meshes registered here are freed in Dispose
    protected Mesh Register(Mesh mesh)
    {
        _meshes.Add(mesh);
        return mesh;
    }

    protected static void DrawMesh(Shader shader, Mesh mesh, Matrix4 model)
    {
        shader.SetMatrix4("uModel", model);
        mesh.Draw();
    }

    public void Dispose()
    {
        foreach (var mesh in _meshes)
            mesh.Dispose();
    }
}