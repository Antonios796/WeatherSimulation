using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Builds meshes with the midpoint algorithms. Each shape is computed on an integer grid
// (GridPerUnit cells per world unit) and then converted back to world coordinates.
public static class ShapeFactory
{
    private const int GridPerUnit = 500;

    // ---------- Public shapes ----------

    public static Mesh Line(float x1, float y1, float x2, float y2, Color4 startColor, Color4 endColor)
    {
        var points = MidpointLine(ToGrid(x1), ToGrid(y1), ToGrid(x2), ToGrid(y2));
        var vertices = new List<float>();

        for (int i = 0; i < points.Count; i++)
        {
            float t = points.Count > 1 ? i / (float)(points.Count - 1) : 0f;
            AddVertex(vertices, ToWorld(points[i].x), ToWorld(points[i].y), Lerp(startColor, endColor, t));
        }

        return new Mesh(vertices.ToArray(), PrimitiveType.LineStrip);
    }

    public static Mesh CircleFilled(float cx, float cy, float radius, Color4 centerColor, Color4 edgeColor)
        => BuildFan(cx, cy, MirrorQuadrant(CircleQuadrant(ToGrid(radius))), centerColor, edgeColor);

    public static Mesh CircleFilled(float cx, float cy, float radius, Color4 color)
        => CircleFilled(cx, cy, radius, color, color);

    public static Mesh CircleOutline(float cx, float cy, float radius, Color4 color)
        => BuildLoop(cx, cy, MirrorQuadrant(CircleQuadrant(ToGrid(radius))), color);

    public static Mesh EllipseFilled(float cx, float cy, float rx, float ry, Color4 centerColor, Color4 edgeColor)
        => BuildFan(cx, cy, MirrorQuadrant(EllipseQuadrant(ToGrid(rx), ToGrid(ry))), centerColor, edgeColor);

    public static Mesh EllipseFilled(float cx, float cy, float rx, float ry, Color4 color)
        => EllipseFilled(cx, cy, rx, ry, color, color);

    public static Mesh EllipseOutline(float cx, float cy, float rx, float ry, Color4 color)
        => BuildLoop(cx, cy, MirrorQuadrant(EllipseQuadrant(ToGrid(rx), ToGrid(ry))), color);

    // ---------- Midpoint algorithms ----------

    // midpoint line for all slopes; "steep" swaps the roles of x and y
    private static List<(int x, int y)> MidpointLine(int x1, int y1, int x2, int y2)
    {
        var points = new List<(int x, int y)>();

        int dx = Math.Abs(x2 - x1);
        int dy = Math.Abs(y2 - y1);
        int sx = x1 < x2 ? 1 : -1;
        int sy = y1 < y2 ? 1 : -1;

        bool steep = dy > dx;
        if (steep) (dx, dy) = (dy, dx); // dx is now the longer side

        int d = 2 * dy - dx; // decision parameter
        int x = x1, y = y1;

        for (int i = 0; i <= dx; i++)
        {
            points.Add((x, y));

            if (d > 0) // midpoint is below the line: step on the short axis too
            {
                if (steep) x += sx; else y += sy;
                d += 2 * (dy - dx);
            }
            else
            {
                d += 2 * dy;
            }

            if (steep) y += sy; else x += sx; // always step on the long axis
        }

        return points;
    }

    // first quadrant of a circle, from the top (0, r) to the right (r, 0)
    private static List<(int x, int y)> CircleQuadrant(int r)
    {
        var octant = new List<(int x, int y)>();
        int x = 0, y = r;
        int p = 1 - r; // decision parameter

        while (x <= y)
        {
            octant.Add((x, y));
            x++;
            if (p < 0)
            {
                p += 2 * x + 1;
            }
            else
            {
                y--;
                p += 2 * (x - y) + 1;
            }
        }

        // second octant = first one mirrored over y = x (skip the diagonal point, it's already there)
        var quadrant = new List<(int x, int y)>(octant);
        for (int i = octant.Count - 1; i >= 0; i--)
        {
            if (octant[i].x == octant[i].y) continue;
            quadrant.Add((octant[i].y, octant[i].x));
        }

        return quadrant;
    }

    // first quadrant of an ellipse, from the top (0, ry) to the right (rx, 0)
    private static List<(int x, int y)> EllipseQuadrant(int rx, int ry)
    {
        var quadrant = new List<(int x, int y)>();
        double rx2 = (double)rx * rx;
        double ry2 = (double)ry * ry;
        int x = 0, y = ry;

        // region 1: slope is shallower than 1, so step in x
        double p1 = ry2 - rx2 * ry + 0.25 * rx2;
        while (2 * ry2 * x < 2 * rx2 * y)
        {
            quadrant.Add((x, y));
            x++;
            if (p1 < 0)
            {
                p1 += 2 * ry2 * x + ry2;
            }
            else
            {
                y--;
                p1 += 2 * ry2 * x - 2 * rx2 * y + ry2;
            }
        }

        // region 2: slope is steeper than 1, so step in y
        double p2 = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - rx2 * ry2;
        while (y >= 0)
        {
            quadrant.Add((x, y));
            y--;
            if (p2 > 0)
            {
                p2 += rx2 - 2 * rx2 * y;
            }
            else
            {
                x++;
                p2 += 2 * ry2 * x - 2 * rx2 * y + rx2;
            }
        }

        return quadrant;
    }

    // ---------- Helpers ----------

    // mirrors one quadrant into a full ring, clockwise from the top, with no duplicate points
    private static List<(int x, int y)> MirrorQuadrant(List<(int x, int y)> q)
    {
        var ring = new List<(int x, int y)>(q); // top -> right
        for (int i = q.Count - 2; i >= 0; i--) ring.Add((q[i].x, -q[i].y));  // right -> bottom
        for (int i = 1; i < q.Count; i++) ring.Add((-q[i].x, -q[i].y));      // bottom -> left
        for (int i = q.Count - 2; i >= 1; i--) ring.Add((-q[i].x, q[i].y));  // left -> top
        return ring;
    }

    // center vertex + ring, closed by repeating the first ring point
    private static Mesh BuildFan(float cx, float cy, List<(int x, int y)> ring, Color4 centerColor, Color4 edgeColor)
    {
        var vertices = new List<float>();
        AddVertex(vertices, cx, cy, centerColor);
        foreach (var p in ring)
            AddVertex(vertices, cx + ToWorld(p.x), cy + ToWorld(p.y), edgeColor);
        AddVertex(vertices, cx + ToWorld(ring[0].x), cy + ToWorld(ring[0].y), edgeColor);

        return new Mesh(vertices.ToArray(), PrimitiveType.TriangleFan);
    }

    private static Mesh BuildLoop(float cx, float cy, List<(int x, int y)> ring, Color4 color)
    {
        var vertices = new List<float>();
        foreach (var p in ring)
            AddVertex(vertices, cx + ToWorld(p.x), cy + ToWorld(p.y), color);

        return new Mesh(vertices.ToArray(), PrimitiveType.LineLoop);
    }

    private static void AddVertex(List<float> vertices, float x, float y, Color4 c)
    {
        vertices.Add(x);
        vertices.Add(y);
        vertices.Add(c.R);
        vertices.Add(c.G);
        vertices.Add(c.B);
        vertices.Add(c.A);
    }

    private static Color4 Lerp(Color4 a, Color4 b, float t)
        => new(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t, a.A + (b.A - a.A) * t);

    private static int ToGrid(float worldValue) => (int)MathF.Round(worldValue * GridPerUnit);

    private static float ToWorld(int gridValue) => gridValue / (float)GridPerUnit;
}