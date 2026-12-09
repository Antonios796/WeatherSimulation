using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Side view of a suspension bridge: deck, two towers, a cable (Line Strip) and hangers (Lines)
public class Bridge : SceneObject
{
    private const float TowerX = 1.15f;
    private const float TowerTop = -0.02f;
    private const float Sag = 0.07f;        // lowest point of the cable above the deck
    private const float DeckThickness = 0.055f;
    private const float RiverBottom = -0.80f;
    private const float HangerGap = 0.12f;

    private static readonly float[] CableOffsets = { -0.003f, 0f, 0.003f }; // a 1 px line is too thin, so draw it three times

    private readonly float _deckTop;
    private readonly Mesh _structure;
    private readonly Mesh _cable;
    private readonly Mesh _hangers;
    private readonly Mesh _lamps;
    private Vector3 _ambient = Vector3.One;
    private float _lightsOn;

    public Bridge(float deckY)
    {
        Lit = false; // it has lit and glowing parts, so it applies the ambient light itself
        _deckTop = deckY + 0.02f;
        float w = WorldHalfWidth;

        var steel = new Color4(0.34f, 0.36f, 0.42f, 1f);
        var steelDark = new Color4(0.18f, 0.19f, 0.24f, 1f);
        var builder = new MeshBuilder();

        // deck
        builder.Add(-w, _deckTop, steel).Add(-w, _deckTop - DeckThickness, steelDark).Add(w, _deckTop, steel)
               .Add(w, _deckTop, steel).Add(-w, _deckTop - DeckThickness, steelDark).Add(w, _deckTop - DeckThickness, steelDark);

        // pier in the water, tower above the deck, small cap on top
        foreach (float side in new[] { -1f, 1f })
        {
            float cx = side * TowerX;
            builder.Trapezoid(cx, RiverBottom, 0.06f, _deckTop - DeckThickness, 0.06f, steel, steelDark)
                   .Trapezoid(cx, _deckTop - DeckThickness, 0.04f, TowerTop, 0.03f, steel, steelDark)
                   .Trapezoid(cx, TowerTop, 0.045f, TowerTop + 0.02f, 0.045f, steel, steelDark);
        }
        _structure = Register(builder.Build(PrimitiveType.Triangles));

        var cableColor = new Color4(0.22f, 0.24f, 0.30f, 1f);

        var cable = new MeshBuilder();
        for (float x = -w; x <= w; x += 0.05f)
            cable.Add(x, CableY(x), cableColor);
        _cable = Register(cable.Build(PrimitiveType.LineStrip));

        var hangers = new MeshBuilder();
        var lamps = new MeshBuilder();
        var warm = new Color4(1f, 0.88f, 0.55f, 1f);
        for (float x = -w + 0.04f; x <= w - 0.04f; x += HangerGap)
        {
            lamps.Add(x, _deckTop + 0.012f, warm);

            if (MathF.Abs(MathF.Abs(x) - TowerX) < 0.06f) continue; // none at the towers
            hangers.Add(x, CableY(x), cableColor).Add(x, _deckTop, cableColor);
        }
        _hangers = Register(hangers.Build(PrimitiveType.Lines));
        _lamps = Register(lamps.Build(PrimitiveType.Points));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _ambient = weather.Ambient;
        _lightsOn = weather.LightsOn;
    }

    public override void Draw(Shader shader)
    {
        // the ambient light goes in through the tint, because the lamps must not be darkened
        shader.SetVector4("uTint", new Vector4(_ambient.X, _ambient.Y, _ambient.Z, 1f));
        DrawMesh(shader, _structure, ModelMatrix);

        foreach (float dy in CableOffsets)
            DrawMesh(shader, _cable, Matrix4.CreateTranslation(0f, dy, 0f) * ModelMatrix);
        DrawMesh(shader, _hangers, ModelMatrix);

        if (_lightsOn > 0.01f)
        {
            shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _lightsOn));
            shader.SetFloat("uPointSize", 4f);
            DrawMesh(shader, _lamps, ModelMatrix);
            shader.SetFloat("uPointSize", 2f);
        }

        shader.SetVector4("uTint", Vector4.One);
    }

    // main span: a parabola between the towers; side spans: straight down to the deck
    private float CableY(float x)
    {
        float ax = MathF.Abs(x);

        if (ax <= TowerX)
        {
            float t = ax / TowerX;
            return _deckTop + Sag + (TowerTop - _deckTop - Sag) * t * t;
        }

        float s = (ax - TowerX) / (WorldHalfWidth - TowerX);
        return TowerTop + (_deckTop + 0.12f - TowerTop) * s;
    }
}