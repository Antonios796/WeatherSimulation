using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Mosque with three domes and a minaret; the origin is at the ground
public class Mosque : SceneObject
{
    private const float WallTop = 0.16f;

    private readonly Mesh _bigDome;
    private readonly Mesh _smallDome;
    private readonly Mesh _body;
    private readonly Mesh _finial;
    private readonly Mesh _crescent;

    public Mosque(float x, float groundY)
    {
        Position = new Vector2(x, groundY);

        var domeCenter = new Color4(0.62f, 0.72f, 0.66f, 1f);
        var domeEdge = new Color4(0.35f, 0.45f, 0.42f, 1f);
        _bigDome = Register(ShapeFactory.CircleFilled(0f, 0f, 0.15f, domeCenter, domeEdge));
        _smallDome = Register(ShapeFactory.CircleFilled(0f, 0f, 0.07f, domeCenter, domeEdge));

        var stone = new Color4(0.86f, 0.76f, 0.58f, 1f);
        var stoneShade = new Color4(0.68f, 0.58f, 0.42f, 1f);
        var cap = new Color4(0.45f, 0.55f, 0.48f, 1f);
        const float m = 0.20f; // minaret x

        // prayer hall, then the minaret from the bottom up: shaft, balcony, shaft, balcony, shaft, cap
        _body = Register(new MeshBuilder()
            .Trapezoid(-0.15f, 0f, 0.25f, WallTop, 0.25f, stone, stoneShade)
            .Trapezoid(m, 0f, 0.034f, 0.32f, 0.028f, stone, stoneShade)
            .Trapezoid(m, 0.32f, 0.055f, 0.345f, 0.055f, stoneShade, stoneShade)
            .Trapezoid(m, 0.345f, 0.024f, 0.52f, 0.020f, stone, stoneShade)
            .Trapezoid(m, 0.52f, 0.040f, 0.54f, 0.040f, stoneShade, stoneShade)
            .Trapezoid(m, 0.54f, 0.016f, 0.64f, 0.016f, stone, stoneShade)
            .Add(m - 0.024f, 0.64f, cap).Add(m + 0.024f, 0.64f, cap).Add(m, 0.78f, cap)
            .Build(PrimitiveType.Triangles));

        var gold = new Color4(0.95f, 0.80f, 0.30f, 1f);
        _finial = Register(ShapeFactory.Line(m, 0.78f, m, 0.83f, gold, gold));
        _crescent = Register(ShapeFactory.CircleOutline(m, 0.845f, 0.014f, gold));
    }

    public override void Draw(Shader shader)
    {
        var model = ModelMatrix;

        // domes first: the wall drawn after them hides their lower halves
        DrawMesh(shader, _smallDome, Matrix4.CreateTranslation(-0.34f, WallTop, 0f) * model);
        DrawMesh(shader, _smallDome, Matrix4.CreateTranslation(0.04f, WallTop, 0f) * model);
        DrawMesh(shader, _bigDome, Matrix4.CreateTranslation(-0.15f, WallTop, 0f) * model);

        DrawMesh(shader, _body, model);
        DrawMesh(shader, _finial, model);
        DrawMesh(shader, _crescent, model);
    }
}