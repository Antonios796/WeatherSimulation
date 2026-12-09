using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Palm : SceneObject
{
    private const int TrunkSegments = 6;
    private const float Lean = 0.05f; // how far the top bends to the right

    private static readonly float[] FrondAngles = { -20f, 20f, 60f, 100f, 140f, 180f, 220f }; // degrees

    private readonly Mesh _trunk;
    private readonly Mesh _frond;
    private readonly Vector2 _crown; // where the fronds attach, relative to the base
    private readonly float _phase;   // keeps two palms from swaying in sync
    private float _time;
    private float _wind;

    public Palm(float x, float baseY, float height, float phase)
    {
        Position = new Vector2(x, baseY);
        _crown = new Vector2(Lean, height);
        _phase = phase;

        var dark = new Color4(0.33f, 0.19f, 0.08f, 1f);
        var light = new Color4(0.58f, 0.38f, 0.19f, 1f);

        // tapered trunk, two vertices per level; dark left edge and light right edge fake a round shape
        var trunk = new MeshBuilder();
        for (int i = 0; i <= TrunkSegments; i++)
        {
            float t = i / (float)TrunkSegments;
            float centerX = Lean * t * t;
            float halfWidth = 0.028f - 0.014f * t;

            trunk.Add(centerX - halfWidth, height * t, dark)
                 .Add(centerX + halfWidth, height * t, light);
        }
        _trunk = Register(trunk.Build(PrimitiveType.TriangleStrip));

        var root = new Color4(0.08f, 0.30f, 0.10f, 1f);
        var mid = new Color4(0.18f, 0.50f, 0.16f, 1f);
        var tip = new Color4(0.40f, 0.70f, 0.25f, 1f);

        // one leaf along +x that droops at the tip; every frond reuses it
        _frond = Register(new MeshBuilder()
            .Add(0f, 0f, root).Add(0.10f, 0.05f, mid).Add(0.10f, -0.015f, mid)
            .Add(0.10f, 0.05f, mid).Add(0.10f, -0.015f, mid).Add(0.27f, -0.04f, tip)
            .Build(PrimitiveType.Triangles));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _time += deltaTime;
        _wind = weather.Wind;

        // wind leans the whole palm; stronger wind also makes it flutter more
        float flutter = 0.02f + 0.03f * MathF.Abs(_wind);
        Shear = 0.04f + 0.14f * _wind + flutter * MathF.Sin(_time * 1.3f + _phase);
    }

    public override void Draw(Shader shader)
    {
        DrawMesh(shader, _trunk, ModelMatrix);

        // rotate each frond around its base, move it to the crown, then apply the palm's own transform
        var toCrown = Matrix4.CreateTranslation(_crown.X, _crown.Y, 0f);
        float swayRange = 4f + 10f * MathF.Abs(_wind);

        for (int i = 0; i < FrondAngles.Length; i++)
        {
            float sway = swayRange * MathF.Sin(_time * 2f + _phase + i * 0.6f) - 8f * _wind; // wind also blows the fronds sideways
            float angle = MathHelper.DegreesToRadians(FrondAngles[i] + sway);

            DrawMesh(shader, _frond, Matrix4.CreateRotationZ(angle) * toCrown * ModelMatrix);
        }
    }
}