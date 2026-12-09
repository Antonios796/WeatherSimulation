using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Rock with a striped lighthouse on it; the origin is at the waterline
public class Lighthouse : SceneObject
{
    private const float TowerBase = 0.09f;   // the tower starts inside the rock
    private const float TowerHeight = 0.50f;
    private const float HalfWidthBottom = 0.07f;
    private const float HalfWidthTop = 0.045f;
    private const int Bands = 4;

    private readonly Mesh _rock;
    private readonly Mesh _tower;

    // center of the lamp room, in world coordinates
    public Vector2 LampPosition => Position + new Vector2(0f, TowerBase + TowerHeight + 0.05f);

    public Lighthouse(float x, float waterlineY)
    {
        Position = new Vector2(x, waterlineY);

        // rock outline from left to right over the top; a Triangle Fan from a point inside it
        float[,] outline =
        {
            { -0.34f, -0.025f }, { -0.30f, 0.020f }, { -0.24f, 0.045f }, { -0.17f, 0.060f },
            { -0.10f, 0.095f }, { -0.03f, 0.115f }, { 0.05f, 0.110f }, { 0.12f, 0.085f },
            { 0.19f, 0.060f }, { 0.26f, 0.035f }, { 0.33f, 0.000f }, { 0.30f, -0.025f },
            { -0.34f, -0.025f }
        };

        var rock = new MeshBuilder().Add(0f, 0.03f, RockColor(0.03f));
        for (int i = 0; i < outline.GetLength(0); i++)
            rock.Add(outline[i, 0], outline[i, 1], RockColor(outline[i, 1]));
        _rock = Register(rock.Build(PrimitiveType.TriangleFan));

        _tower = Register(BuildTower());
    }

    public override void Draw(Shader shader)
    {
        var model = ModelMatrix;
        DrawMesh(shader, _rock, model);
        DrawMesh(shader, _tower, model);
    }

    // darker at the waterline, lighter on top
    private static Color4 RockColor(float y)
    {
        float t = Math.Clamp((y + 0.025f) / 0.14f, 0f, 1f);
        return new Color4(0.28f + 0.24f * t, 0.25f + 0.22f * t, 0.24f + 0.18f * t, 1f);
    }

    // striped tower, gallery, lamp room and roof, all as triangles
    private static Mesh BuildTower()
    {
        var builder = new MeshBuilder();
        var white = new Color4(0.95f, 0.95f, 0.92f, 1f);
        var red = new Color4(0.80f, 0.16f, 0.14f, 1f);

        for (int b = 0; b < Bands; b++)
        {
            float t0 = b / (float)Bands;
            float t1 = (b + 1) / (float)Bands;
            var color = b % 2 == 0 ? white : red;

            Quad(builder,
                TowerBase + TowerHeight * t0, MathHelper.Lerp(HalfWidthBottom, HalfWidthTop, t0),
                TowerBase + TowerHeight * t1, MathHelper.Lerp(HalfWidthBottom, HalfWidthTop, t1),
                color);
        }

        float top = TowerBase + TowerHeight;
        Quad(builder, top, 0.070f, top + 0.02f, 0.070f, new Color4(0.22f, 0.22f, 0.25f, 1f)); // gallery
        Quad(builder, top + 0.02f, 0.040f, top + 0.08f, 0.040f, new Color4(1f, 0.93f, 0.65f, 1f)); // lamp room

        builder.Add(-0.05f, top + 0.08f, new Color4(0.55f, 0.10f, 0.10f, 1f)) // roof
               .Add(0.05f, top + 0.08f, new Color4(0.40f, 0.07f, 0.07f, 1f))
               .Add(0f, top + 0.15f, new Color4(0.55f, 0.10f, 0.10f, 1f));

        return builder.Build(PrimitiveType.Triangles);
    }

    // trapezoid from (y0, half-width h0) up to (y1, h1) as two triangles; the right side is a bit darker
    private static void Quad(MeshBuilder builder, float y0, float h0, float y1, float h1, Color4 color)
    {
        var right = new Color4(color.R * 0.78f, color.G * 0.78f, color.B * 0.78f, 1f);

        builder.Add(-h0, y0, color).Add(h0, y0, right).Add(-h1, y1, color)
               .Add(h0, y0, right).Add(h1, y1, right).Add(-h1, y1, color);
    }
}