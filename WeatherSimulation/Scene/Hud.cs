using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Panel in the top-left corner with icons only: weather, day or night, wind, location, pause and sound.
// Every icon is built from flat colored shapes inside a [-1, 1] square and scaled into its slot.
public class Hud : SceneObject
{
    private const float Margin = 0.03f;
    private const float Cell = 0.16f;      // width of one slot
    private const float Pad = 0.03f;
    private const float IconScale = 0.06f; // half the size of an icon, in world units
    private const int Slots = 6;

    private static readonly Color4 PanelColor = new Color4(0.05f, 0.07f, 0.12f, 0.55f);
    private static readonly Color4 BorderColor = new Color4(1f, 1f, 1f, 0.30f);
    private static readonly Color4 Yellow = new Color4(1f, 0.82f, 0.2f, 1f);
    private static readonly Color4 White = new Color4(0.95f, 0.96f, 1f, 1f);
    private static readonly Color4 LightCloud = new Color4(0.85f, 0.88f, 0.92f, 1f);
    private static readonly Color4 DarkCloud = new Color4(0.50f, 0.53f, 0.60f, 1f);
    private static readonly Color4 Blue = new Color4(0.45f, 0.70f, 1f, 1f);
    private static readonly Color4 Sand = new Color4(0.95f, 0.62f, 0.25f, 1f);

    // one piece of an icon: a mesh, its place inside the icon square, and its color
    private readonly record struct Part(Mesh Mesh, Matrix4 Local, Vector4 Color);

    private readonly WeatherManager _weather;
    private readonly Mesh _disc; // white circle with diameter 1, scaled and colored per use
    private readonly Mesh _panel;
    private readonly Mesh _border;

    private readonly List<Part> _sunny = new();
    private readonly List<Part> _cloudy = new();
    private readonly List<Part> _rain = new();
    private readonly List<Part> _storm = new();
    private readonly List<Part> _khamsin = new();
    private readonly List<Part> _day = new();
    private readonly List<Part> _night = new();
    private readonly List<Part> _arrow = new();
    private readonly List<Part> _calm = new();
    private readonly List<Part> _desert = new();
    private readonly List<Part> _sea = new();
    private readonly List<Part> _city = new();
    private readonly List<Part> _pause = new();
    private readonly List<Part> _soundOn = new();
    private readonly List<Part> _soundOff = new();

    // set by the game every frame
    public float Aspect = 16f / 9f;
    public int LocationIndex;
    public bool Paused;
    public bool Muted;
    public bool Visible = true;

    public Hud(WeatherManager weather)
    {
        Lit = false;
        _weather = weather;
        _disc = Register(ShapeFactory.CircleFilled(0f, 0f, 0.5f, Color4.White));

        float width = Pad * 2f + Cell * Slots;
        float height = Pad * 2f + Cell;
        var outline = RoundedRectangle(width, height, 0.04f);

        // the panel is built with its top-left corner at the origin
        var fill = new MeshBuilder().Add(width / 2f, -height / 2f, PanelColor);
        var border = new MeshBuilder();
        foreach (var p in outline)
        {
            fill.Add(p.X, p.Y, PanelColor);
            border.Add(p.X, p.Y, BorderColor);
        }
        fill.Add(outline[0].X, outline[0].Y, PanelColor);
        _panel = Register(fill.Build(PrimitiveType.TriangleFan));
        _border = Register(border.Build(PrimitiveType.LineLoop));

        BuildWeatherIcons();
        BuildTimeAndWindIcons();
        BuildLocationIcons();
        BuildStatusIcons();
    }

    public override void Draw(Shader shader)
    {
        if (!Visible) return;

        // the panel sits in the screen corner, so it ignores the scene's light and mirror settings
        shader.SetMatrix4("uWorld", Matrix4.Identity);
        shader.SetVector3("uLight", Vector3.One);
        shader.SetVector4("uTint", Vector4.One);

        var panel = Matrix4.CreateTranslation(-Aspect + Margin, 1f - Margin, 0f);
        DrawMesh(shader, _panel, panel);
        DrawMesh(shader, _border, panel);

        DrawIcon(shader, WeatherIcon(), 0, 1f, 1f, panel);

        // sun and moon fade into each other with the time of day
        float day = _weather.Daylight;
        DrawIcon(shader, _day, 1, day, 1f, panel);
        DrawIcon(shader, _night, 1, 1f - day, 1f, panel);

        // wind: the arrow points the way it blows and gets shorter when it is weaker
        float wind = _weather.Wind;
        if (MathF.Abs(wind) < 0.05f)
            DrawIcon(shader, _calm, 2, 1f, 1f, panel);
        else
            DrawIcon(shader, _arrow, 2, 1f, MathF.Sign(wind) * (0.35f + 0.65f * MathF.Abs(wind)), panel);

        DrawIcon(shader, LocationIcon(), 3, 1f, 1f, panel);
        DrawIcon(shader, _pause, 4, Paused ? 1f : 0.25f, 1f, panel);
        DrawIcon(shader, Muted ? _soundOff : _soundOn, 5, 1f, 1f, panel);

        shader.SetVector4("uTint", Vector4.One);
    }

    private List<Part> WeatherIcon() => _weather.Type switch
    {
        WeatherType.Sunny => _sunny,
        WeatherType.ScatteredClouds => _cloudy,
        WeatherType.Rain => _rain,
        WeatherType.Thunderstorm => _storm,
        _ => _khamsin
    };

    private List<Part> LocationIcon() => LocationIndex switch
    {
        0 => _desert,
        1 => _sea,
        _ => _city
    };

    // scaleX can be negative to mirror the icon
    private void DrawIcon(Shader shader, List<Part> icon, int slot, float alpha, float scaleX, Matrix4 panel)
    {
        if (alpha < 0.01f) return;

        float cx = Pad + Cell * (slot + 0.5f);
        float cy = -(Pad + Cell / 2f);
        var slotMatrix = Matrix4.CreateScale(IconScale * scaleX, IconScale, 1f)
                         * Matrix4.CreateTranslation(cx, cy, 0f)
                         * panel;

        foreach (var part in icon)
        {
            shader.SetVector4("uTint", new Vector4(part.Color.X, part.Color.Y, part.Color.Z, part.Color.W * alpha));
            DrawMesh(shader, part.Mesh, part.Local * slotMatrix);
        }
    }

    // ---- icons ----

    private void BuildWeatherIcons()
    {
        AddSunShape(_sunny, 0f, 0f, 1f);

        // sun behind a cloud
        AddSunShape(_cloudy, -0.28f, 0.30f, 0.6f);
        AddCloudShape(_cloudy, LightCloud, 0.08f, -0.18f, 0.95f);

        // cloud with three slanted drops
        AddCloudShape(_rain, LightCloud, 0f, 0.28f, 0.9f);
        foreach (float x in new[] { -0.40f, 0f, 0.40f })
            AddLine(_rain, Blue, 0.11f, true, new Vector2(x + 0.06f, -0.28f), new Vector2(x - 0.08f, -0.66f));

        // dark cloud with a lightning bolt
        AddCloudShape(_storm, DarkCloud, 0f, 0.32f, 0.9f);
        AddLine(_storm, Yellow, 0.15f, true,
            new Vector2(0.14f, -0.05f), new Vector2(-0.06f, -0.45f), new Vector2(0.12f, -0.45f), new Vector2(-0.10f, -0.92f));

        // wavy wind lines and sand grains
        for (int k = 0; k < 3; k++)
        {
            var points = new List<Vector2>();
            for (float x = -0.85f; x <= 0.851f; x += 0.1f)
                points.Add(new Vector2(x, 0.42f - 0.42f * k + 0.1f * MathF.Sin(x * 5f + k)));
            AddLine(_khamsin, Sand, 0.12f, false, points.ToArray());
        }
        foreach (var grain in new[] { new Vector2(-0.55f, 0.82f), new Vector2(0.2f, 0.78f), new Vector2(0.7f, 0.2f), new Vector2(-0.3f, -0.85f), new Vector2(0.5f, -0.8f) })
            AddDisc(_khamsin, grain.X, grain.Y, 0.07f, Sand);
    }

    private void BuildTimeAndWindIcons()
    {
        AddSunShape(_day, 0f, 0f, 1f);
        AddCrescent(_night, new Color4(0.88f, 0.92f, 1f, 1f));

        // arrow pointing right; the panel mirrors it for wind to the left
        var blueWhite = new Color4(0.70f, 0.88f, 1f, 1f);
        AddLine(_arrow, blueWhite, 0.16f, false, new Vector2(-0.9f, 0f), new Vector2(0.45f, 0f));
        AddPoly(_arrow, blueWhite, new Vector2(0.98f, 0f), new Vector2(0.40f, 0.44f), new Vector2(0.40f, -0.44f));

        AddDisc(_calm, 0f, 0f, 0.2f, blueWhite);
    }

    private void BuildLocationIcons()
    {
        // two pyramids, the big one in front; the right face is darker
        var sandLight = new Color4(0.93f, 0.78f, 0.45f, 1f);
        var sandDark = new Color4(0.75f, 0.58f, 0.30f, 1f);
        AddPoly(_desert, sandLight, new Vector2(0.15f, -0.55f), new Vector2(0.55f, -0.55f), new Vector2(0.55f, 0.05f));
        AddPoly(_desert, sandDark, new Vector2(0.55f, -0.55f), new Vector2(0.95f, -0.55f), new Vector2(0.55f, 0.05f));
        AddPoly(_desert, sandLight, new Vector2(-0.9f, -0.55f), new Vector2(-0.2f, -0.55f), new Vector2(-0.2f, 0.6f));
        AddPoly(_desert, sandDark, new Vector2(-0.2f, -0.55f), new Vector2(0.5f, -0.55f), new Vector2(-0.2f, 0.6f));

        // sailboat on two waves
        AddPoly(_sea, new Color4(0.55f, 0.35f, 0.20f, 1f),
            new Vector2(-0.45f, -0.05f), new Vector2(0.55f, -0.05f), new Vector2(0.35f, -0.28f), new Vector2(-0.25f, -0.28f));
        AddPoly(_sea, White, new Vector2(0.05f, 0.8f), new Vector2(0.05f, 0f), new Vector2(0.55f, 0f));
        AddPoly(_sea, new Color4(0.98f, 0.93f, 0.80f, 1f), new Vector2(-0.05f, 0.6f), new Vector2(-0.05f, 0f), new Vector2(-0.45f, 0f));
        for (int k = 0; k < 2; k++)
        {
            var points = new List<Vector2>();
            for (float x = -0.9f; x <= 0.901f; x += 0.1f)
                points.Add(new Vector2(x, -0.5f - 0.3f * k + 0.07f * MathF.Sin(x * 6f + k)));
            AddLine(_sea, Blue, 0.12f, false, points.ToArray());
        }

        // four buildings with a few lit windows
        var wall = new Color4(0.62f, 0.68f, 0.78f, 1f);
        AddRect(_city, wall, -0.95f, -0.7f, -0.55f, 0.0f);
        AddRect(_city, new Color4(0.52f, 0.58f, 0.70f, 1f), -0.5f, -0.7f, -0.05f, 0.65f);
        AddRect(_city, wall, 0.0f, -0.7f, 0.4f, 0.2f);
        AddRect(_city, new Color4(0.52f, 0.58f, 0.70f, 1f), 0.45f, -0.7f, 0.9f, 0.45f);
        foreach (var w in new[] { new Vector2(-0.4f, 0.4f), new Vector2(-0.22f, 0.4f), new Vector2(-0.4f, 0.1f), new Vector2(0.1f, -0.05f), new Vector2(0.6f, 0.15f) })
            AddRect(_city, Yellow, w.X, w.Y, w.X + 0.1f, w.Y + 0.12f);
    }

    private void BuildStatusIcons()
    {
        AddRect(_pause, White, -0.5f, -0.6f, -0.15f, 0.6f);
        AddRect(_pause, White, 0.15f, -0.6f, 0.5f, 0.6f);

        // loudspeaker, with sound waves when it is on and a red slash when it is muted
        foreach (var icon in new[] { _soundOn, _soundOff })
        {
            AddRect(icon, White, -0.9f, -0.22f, -0.5f, 0.22f);
            AddPoly(icon, White, new Vector2(-0.5f, -0.22f), new Vector2(-0.5f, 0.22f), new Vector2(-0.05f, 0.65f), new Vector2(-0.05f, -0.65f));
        }

        foreach (float radius in new[] { 0.45f, 0.85f })
        {
            var arc = new List<Vector2>();
            for (int i = 0; i <= 8; i++)
            {
                float angle = MathHelper.DegreesToRadians(-45f + 90f * i / 8f);
                arc.Add(new Vector2(0.05f + radius * MathF.Cos(angle) * 0.9f, radius * MathF.Sin(angle)));
            }
            AddLine(_soundOn, White, 0.1f, false, arc.ToArray());
        }

        AddLine(_soundOff, new Color4(1f, 0.30f, 0.30f, 1f), 0.16f, true, new Vector2(-0.8f, 0.8f), new Vector2(0.85f, -0.8f));
    }

    // ---- shape helpers: they add pieces to an icon ----

    private static Vector4 ToVector(Color4 c) => new Vector4(c.R, c.G, c.B, c.A);

    private void AddDisc(List<Part> icon, float x, float y, float radius, Color4 color)
    {
        var local = Matrix4.CreateScale(2f * radius) * Matrix4.CreateTranslation(x, y, 0f);
        icon.Add(new Part(_disc, local, ToVector(color)));
    }

    // convex polygon as a Triangle Fan
    private void AddPoly(List<Part> icon, Color4 color, params Vector2[] points)
    {
        var builder = new MeshBuilder();
        foreach (var p in points)
            builder.Add(p.X, p.Y, Color4.White);

        icon.Add(new Part(Register(builder.Build(PrimitiveType.TriangleFan)), Matrix4.Identity, ToVector(color)));
    }

    private void AddRect(List<Part> icon, Color4 color, float x0, float y0, float x1, float y1) =>
        AddPoly(icon, color, new Vector2(x0, y0), new Vector2(x1, y0), new Vector2(x1, y1), new Vector2(x0, y1));

    // thick line through the points: one quad per segment; round joints and ends are small discs
    private void AddLine(List<Part> icon, Color4 color, float width, bool round, params Vector2[] points)
    {
        var builder = new MeshBuilder();
        float half = width / 2f;

        for (int i = 0; i + 1 < points.Length; i++)
        {
            var a = points[i];
            var b = points[i + 1];
            var dir = Vector2.Normalize(b - a);
            var n = new Vector2(-dir.Y, dir.X) * half;

            builder.Add(a.X + n.X, a.Y + n.Y, Color4.White).Add(a.X - n.X, a.Y - n.Y, Color4.White).Add(b.X + n.X, b.Y + n.Y, Color4.White)
                   .Add(a.X - n.X, a.Y - n.Y, Color4.White).Add(b.X - n.X, b.Y - n.Y, Color4.White).Add(b.X + n.X, b.Y + n.Y, Color4.White);
        }

        icon.Add(new Part(Register(builder.Build(PrimitiveType.Triangles)), Matrix4.Identity, ToVector(color)));

        if (round)
            foreach (var p in points)
                AddDisc(icon, p.X, p.Y, half, color);
    }

    // three circles and a flat base
    private void AddCloudShape(List<Part> icon, Color4 color, float x, float y, float s)
    {
        AddDisc(icon, x - 0.32f * s, y - 0.02f * s, 0.30f * s, color);
        AddDisc(icon, x, y + 0.14f * s, 0.38f * s, color);
        AddDisc(icon, x + 0.36f * s, y - 0.04f * s, 0.28f * s, color);
        AddRect(icon, color, x - 0.60f * s, y - 0.32f * s, x + 0.64f * s, y);
    }

    // disc with eight rays
    private void AddSunShape(List<Part> icon, float x, float y, float s)
    {
        AddDisc(icon, x, y, 0.42f * s, Yellow);

        for (int k = 0; k < 8; k++)
        {
            float angle = k * MathF.PI / 4f;
            var dir = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            AddLine(icon, Yellow, 0.12f * s, false, new Vector2(x, y) + dir * (0.62f * s), new Vector2(x, y) + dir * (0.92f * s));
        }
    }

    // big circle minus a smaller one: a Triangle Strip between the outer arc and the inner arc,
    // both going from one crossing point of the circles to the other
    private void AddCrescent(List<Part> icon, Color4 color)
    {
        const float outerRadius = 0.62f;
        const float cutRadius = 0.52f;
        const int steps = 24;
        var cut = new Vector2(0.28f, 0.16f); // center of the circle that is cut away

        float d = cut.Length;
        float dirAngle = MathF.Atan2(cut.Y, cut.X);
        float outerSpan = MathF.Acos((outerRadius * outerRadius - cutRadius * cutRadius + d * d) / (2f * d * outerRadius));
        float innerSpan = MathF.Acos((d * d + cutRadius * cutRadius - outerRadius * outerRadius) / (2f * d * cutRadius));

        var builder = new MeshBuilder();
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            float outer = dirAngle + outerSpan + (MathF.Tau - 2f * outerSpan) * t; // the long way around, away from the cut
            float inner = dirAngle + MathF.PI - innerSpan + 2f * innerSpan * t;    // the arc of the cut circle that faces the middle

            builder.Add(outerRadius * MathF.Cos(outer), outerRadius * MathF.Sin(outer), Color4.White)
                   .Add(cut.X + cutRadius * MathF.Cos(inner), cut.Y + cutRadius * MathF.Sin(inner), Color4.White);
        }

        icon.Add(new Part(Register(builder.Build(PrimitiveType.TriangleStrip)), Matrix4.Identity, ToVector(color)));
    }

    // outline from the top-right corner clockwise, with a quarter circle at each corner
    private static List<Vector2> RoundedRectangle(float width, float height, float radius)
    {
        var points = new List<Vector2>();
        var corners = new (Vector2 Center, float StartDegrees)[]
        {
            (new Vector2(width - radius, -radius), 90f),
            (new Vector2(width - radius, -height + radius), 0f),
            (new Vector2(radius, -height + radius), -90f),
            (new Vector2(radius, -radius), -180f)
        };

        foreach (var (center, start) in corners)
        {
            for (int s = 0; s <= 6; s++)
            {
                float angle = MathHelper.DegreesToRadians(start - 90f * s / 6f);
                points.Add(center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius);
            }
        }

        return points;
    }
}