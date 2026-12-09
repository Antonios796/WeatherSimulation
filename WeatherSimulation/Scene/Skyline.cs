using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// A row of random buildings (Triangles). It also makes the window positions for SkylineWindows.
public class Skyline : SceneObject
{
    public const int LightGroups = 4;

    private const float WindowDx = 0.045f; // distance between windows
    private const float WindowDy = 0.055f;

    private readonly Mesh _mesh;

    // window positions split into groups, so the lights switch on a few at a time
    public IReadOnlyList<float[]> WindowGroups { get; }

    public Skyline(float baseY, float minHeight, float maxHeight, float minWidth, float maxWidth,
        int seed, Color4[] palette, float windowChance)
    {
        var random = new Random(seed); // fixed seed: the same city on every run
        var body = new MeshBuilder();
        var groups = new MeshBuilder[LightGroups];
        for (int g = 0; g < LightGroups; g++)
            groups[g] = new MeshBuilder();

        float x = -WorldHalfWidth;
        while (x < WorldHalfWidth)
        {
            float width = minWidth + random.NextSingle() * (maxWidth - minWidth);
            float height = minHeight + random.NextSingle() * (maxHeight - minHeight);
            var color = palette[random.Next(palette.Length)];

            AddBox(body, x, baseY, width, height, color);

            // some roofs have a smaller block on top, some an antenna
            if (random.NextSingle() < 0.45f)
                AddBox(body, x + width * 0.25f, baseY + height, width * 0.5f,
                    0.04f + random.NextSingle() * 0.06f, Darken(color, 0.9f));

            if (random.NextSingle() < 0.3f)
                AddBox(body, x + width * (0.1f + 0.8f * random.NextSingle()), baseY + height, 0.008f,
                    0.04f + random.NextSingle() * 0.05f, Darken(color, 0.6f));

            // a grid of windows; each one is lit or not, and belongs to a random light group
            int cols = (int)((width - 0.03f) / WindowDx);
            int rows = (int)((height - 0.04f) / WindowDy);
            float startX = x + (width - (cols - 1) * WindowDx) / 2f;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (random.NextSingle() > windowChance) continue;

                    groups[random.Next(LightGroups)].Add(
                        startX + c * WindowDx, baseY + 0.035f + r * WindowDy, WindowColor(random));
                }
            }

            x += width + random.NextSingle() * 0.01f;
        }

        _mesh = Register(body.Build(PrimitiveType.Triangles));

        var arrays = new float[LightGroups][];
        for (int g = 0; g < LightGroups; g++)
            arrays[g] = groups[g].ToArray();
        WindowGroups = arrays;
    }

    public override void Draw(Shader shader) => DrawMesh(shader, _mesh, ModelMatrix);

    // rectangle with a darker bottom
    private static void AddBox(MeshBuilder builder, float x, float y, float w, float h, Color4 color)
    {
        var bottom = Darken(color, 0.75f);

        builder.Add(x, y, bottom).Add(x + w, y, bottom).Add(x, y + h, color)
               .Add(x + w, y, bottom).Add(x + w, y + h, color).Add(x, y + h, color);
    }

    private static Color4 Darken(Color4 c, float factor) => new Color4(c.R * factor, c.G * factor, c.B * factor, c.A);

    // mostly warm light, sometimes the blue of a TV
    private static Color4 WindowColor(Random random)
    {
        float roll = random.NextSingle();
        if (roll < 0.15f) return new Color4(0.70f, 0.85f, 1f, 1f);
        return roll < 0.6f ? new Color4(1f, 0.86f, 0.50f, 1f) : new Color4(1f, 0.95f, 0.78f, 1f);
    }
}