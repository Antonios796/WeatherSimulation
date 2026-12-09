using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Sailboat that rides the wave under it: sits on the ridge and tilts with its slope
public class Sailboat : SceneObject
{
    private const float DriftSpeed = 0.05f; // world units per second without wind
    private const float WindSpeed = 0.14f;  // extra speed at full wind
    private const float SlopeStep = 0.05f;  // distance used to measure the slope
    private const float MaxTilt = 0.35f;    // radians

    private readonly Waves _waves;
    private readonly Mesh _hull;
    private readonly Mesh _sails;
    private readonly Mesh _mast;
    private float _facing = 1f; // 1 = bow to the right, -1 = to the left

    public Sailboat(float x, Waves waves)
    {
        _waves = waves;
        Position = new Vector2(x, waves.RidgeY(x));

        var white = new Color4(0.92f, 0.92f, 0.95f, 1f);
        var navy = new Color4(0.10f, 0.20f, 0.45f, 1f);
        var cream = new Color4(0.98f, 0.96f, 0.90f, 1f);
        var shade = new Color4(0.84f, 0.80f, 0.72f, 1f);

        // hull: wide at the deck, narrow at the keel (the part below the origin is hidden by the front wave)
        _hull = Register(new MeshBuilder()
            .Add(-0.28f, 0.045f, white).Add(-0.18f, -0.05f, navy)
            .Add(0.30f, 0.045f, white).Add(0.20f, -0.05f, navy)
            .Build(PrimitiveType.TriangleStrip));

        // main sail behind the mast, jib in front of it
        _sails = Register(new MeshBuilder()
            .Add(-0.02f, 0.70f, cream).Add(-0.02f, 0.07f, shade).Add(-0.26f, 0.07f, shade)
            .Add(0.02f, 0.62f, cream).Add(0.02f, 0.07f, shade).Add(0.27f, 0.07f, shade)
            .Build(PrimitiveType.Triangles));

        _mast = Register(ShapeFactory.Line(-0.02f, 0.045f, -0.02f, 0.72f, navy, navy));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        float velocity = DriftSpeed + WindSpeed * weather.Wind;
        Position.X += velocity * deltaTime;
        WrapHorizontally();

        // the bow turns toward the direction of travel; Scale.X passes through 0, which looks like a turn
        float targetFacing = velocity >= 0f ? 1f : -1f;
        _facing = MathHelper.Lerp(_facing, targetFacing, 1f - MathF.Exp(-3f * deltaTime));
        Scale = new Vector2(_facing, 1f);

        // sit on the wave ridge and tilt along its slope
        float slope = (_waves.RidgeY(Position.X + SlopeStep) - _waves.RidgeY(Position.X - SlopeStep)) / (2f * SlopeStep);
        Position.Y = _waves.RidgeY(Position.X);
        Rotation = Math.Clamp(MathF.Atan(slope) * 0.6f, -MaxTilt, MaxTilt);
    }

    public override void Draw(Shader shader)
    {
        var model = ModelMatrix;
        DrawMesh(shader, _hull, model);
        DrawMesh(shader, _sails, model);
        DrawMesh(shader, _mast, model);
    }
}