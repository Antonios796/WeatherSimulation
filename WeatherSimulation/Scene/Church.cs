using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Church seen from the front: central dome and two bell towers, each with a cross. The origin is at the ground.
public class Church : SceneObject
{
    private const float NaveTop = 0.22f;
    private const float DrumTop = 0.31f;
    private const float TowerTop = 0.42f;

    private static readonly float[] TowerX = { -0.30f, 0.30f };

    // where the crosses cross; ChurchLights puts a glow here
    public static readonly Vector2[] CrossCenters =
    {
        new Vector2(0f, 0.46f), new Vector2(-0.30f, 0.51f), new Vector2(0.30f, 0.51f)
    };

    private readonly Mesh _dome;
    private readonly Mesh _towerDome;
    private readonly Mesh _ring;
    private readonly Mesh _body;

    public Church(float x, float groundY)
    {
        Position = new Vector2(x, groundY);

        var domeCenter = new Color4(0.98f, 0.96f, 0.91f, 1f);
        var domeEdge = new Color4(0.74f, 0.71f, 0.65f, 1f);
        _dome = Register(ShapeFactory.CircleFilled(0f, 0f, 0.09f, domeCenter, domeEdge));
        _towerDome = Register(ShapeFactory.CircleFilled(0f, 0f, 0.05f, domeCenter, domeEdge));

        // the circle around the crossing point of a Coptic cross
        _ring = Register(ShapeFactory.CircleOutline(0f, 0f, 0.02f, new Color4(0.95f, 0.80f, 0.30f, 1f)));

        var stone = new Color4(0.93f, 0.89f, 0.79f, 1f);
        var stoneShade = new Color4(0.78f, 0.73f, 0.63f, 1f);
        var ledge = new Color4(0.80f, 0.74f, 0.62f, 1f);
        var plinth = new Color4(0.65f, 0.60f, 0.52f, 1f);
        var gold = new Color4(0.95f, 0.80f, 0.30f, 1f);

        // later parts are drawn over earlier ones: walls first, then windows, then crosses
        var builder = new MeshBuilder()
            .Trapezoid(0f, 0f, 0.37f, 0.02f, 0.37f, plinth, plinth)
            .Trapezoid(0f, 0.02f, 0.28f, NaveTop, 0.28f, stone, stoneShade)
            .Trapezoid(0f, NaveTop, 0.10f, DrumTop, 0.09f, stone, stoneShade);

        foreach (float cx in TowerX)
        {
            builder.Trapezoid(cx, 0.02f, 0.058f, TowerTop, 0.05f, stone, stoneShade)
                   .Trapezoid(cx, 0.20f, 0.064f, 0.212f, 0.064f, ledge, ledge)
                   .Trapezoid(cx, 0.41f, 0.062f, 0.425f, 0.062f, ledge, ledge);
        }

        AddWindows(builder, new Color4(0.18f, 0.22f, 0.32f, 1f), new Color4(0.30f, 0.20f, 0.14f, 1f));

        // crosses: a thin upright bar and a short cross bar (the central cross is bigger)
        builder.Trapezoid(0f, 0.395f, 0.004f, 0.50f, 0.004f, gold, gold)
               .Trapezoid(0f, 0.455f, 0.026f, 0.465f, 0.026f, gold, gold);
        foreach (float cx in TowerX)
        {
            builder.Trapezoid(cx, 0.47f, 0.0035f, 0.55f, 0.0035f, gold, gold)
                   .Trapezoid(cx, 0.505f, 0.022f, 0.514f, 0.022f, gold, gold);
        }

        _body = Register(builder.Build(PrimitiveType.Triangles));
    }

    public override void Draw(Shader shader)
    {
        var model = ModelMatrix;

        // domes first: the drum and the towers drawn after them hide their lower halves
        foreach (float cx in TowerX)
            DrawMesh(shader, _towerDome, Matrix4.CreateTranslation(cx, 0.425f, 0f) * model);
        DrawMesh(shader, _dome, Matrix4.CreateTranslation(0f, DrumTop, 0f) * model);

        DrawMesh(shader, _body, model);

        foreach (var center in CrossCenters)
            DrawMesh(shader, _ring, Matrix4.CreateTranslation(center.X, center.Y, 0f) * model);
    }

    // door, nave windows, drum windows, and in each tower a lower window and a belfry opening;
    // ChurchLights calls this too, with glowing colors
    public static void AddWindows(MeshBuilder builder, Color4 window, Color4 door)
    {
        AddWindow(builder, 0f, 0.02f, 0.10f, 0.04f, door);
        AddWindow(builder, -0.14f, 0.09f, 0.16f, 0.016f, window);
        AddWindow(builder, 0.14f, 0.09f, 0.16f, 0.016f, window);

        foreach (float x in new[] { -0.05f, 0f, 0.05f })
            AddWindow(builder, x, 0.235f, 0.275f, 0.009f, window);

        foreach (float cx in TowerX)
        {
            AddWindow(builder, cx, 0.10f, 0.16f, 0.014f, window);
            AddWindow(builder, cx, 0.29f, 0.36f, 0.02f, window);
        }
    }

    // pointed arch: a rectangle with a triangle on top
    private static void AddWindow(MeshBuilder builder, float cx, float y0, float y1, float halfWidth, Color4 color)
    {
        builder.Trapezoid(cx, y0, halfWidth, y1, halfWidth, color, color)
               .Add(cx - halfWidth, y1, color).Add(cx + halfWidth, y1, color).Add(cx, y1 + halfWidth * 1.2f, color);
    }
}