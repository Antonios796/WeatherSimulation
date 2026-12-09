using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Felucca: hull, one tall triangular sail and a mast
public class Boat : SceneObject
{
    private const float DriftSpeed = 0.06f; // river current, world units per second
    private const float WindSpeed = 0.10f;  // extra speed at full wind

    private readonly Mesh _hull;
    private readonly Mesh _sail;
    private readonly Mesh _mast;
    private float _time;

    public Boat(float x, float y)
    {
        Position = new Vector2(x, y);

        var deck = new Color4(0.58f, 0.34f, 0.16f, 1f);
        var keel = new Color4(0.36f, 0.20f, 0.09f, 1f);
        var cream = new Color4(0.97f, 0.94f, 0.84f, 1f);

        // wide at the deck, narrower at the keel
        _hull = Register(new MeshBuilder()
            .Add(-0.22f, 0.04f, deck).Add(-0.12f, -0.03f, keel)
            .Add(0.22f, 0.04f, deck).Add(0.12f, -0.03f, keel)
            .Build(PrimitiveType.TriangleStrip));

        _sail = Register(new MeshBuilder()
            .Add(0.02f, 0.40f, cream).Add(-0.16f, 0.04f, cream).Add(0.20f, 0.04f, cream)
            .Build(PrimitiveType.Triangles));

        _mast = Register(ShapeFactory.Line(0f, 0.04f, 0.02f, 0.40f, keel, keel));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _time += deltaTime;

        Position.X += (DriftSpeed + WindSpeed * weather.Wind) * deltaTime;
        Rotation = 0.04f * MathF.Sin(_time * 1.8f); // gentle rocking
        WrapHorizontally();
    }

    public override void Draw(Shader shader)
    {
        var model = ModelMatrix;
        DrawMesh(shader, _hull, model);
        DrawMesh(shader, _sail, model);
        DrawMesh(shader, _mast, model);
    }
}