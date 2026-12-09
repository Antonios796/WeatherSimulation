using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Seagull seen from the front. Hierarchy: body -> wing (shoulder) -> wing tip (elbow)
public class Seagull : SceneObject
{
    private const float InnerLength = 0.075f;
    private const float OuterLength = 0.07f;

    private static readonly Matrix4 LeftSide = Matrix4.CreateScale(-1f, 1f, 1f); // the left wing mirrors the right one

    private readonly Mesh _body;
    private readonly Mesh _inner;
    private readonly Mesh _outer;
    private readonly float _baseY;
    private readonly float _speed;     // own speed, world units per second
    private readonly float _flapSpeed; // radians per second
    private readonly float _phase;     // keeps the birds from flapping in sync
    private float _time;
    private float _visibility;

    public Seagull(float x, float y, float size, float speed, float flapSpeed, float phase)
    {
        Position = new Vector2(x, y);
        Scale = new Vector2(size, size);
        _baseY = y;
        _speed = speed;
        _flapSpeed = flapSpeed;
        _phase = phase;

        _body = Register(ShapeFactory.EllipseFilled(0f, 0f, 0.026f, 0.015f,
            new Color4(1f, 1f, 1f, 1f), new Color4(0.82f, 0.85f, 0.90f, 1f)));

        // wing segments point along +x from their joint; the tip is darker
        _inner = Register(new MeshBuilder()
            .Add(0f, 0.010f, new Color4(1f, 1f, 1f, 1f))
            .Add(0f, -0.010f, new Color4(0.92f, 0.94f, 0.97f, 1f))
            .Add(InnerLength, 0f, new Color4(0.85f, 0.87f, 0.92f, 1f))
            .Build(PrimitiveType.Triangles));

        _outer = Register(new MeshBuilder()
            .Add(0f, 0.007f, new Color4(0.85f, 0.87f, 0.92f, 1f))
            .Add(0f, -0.007f, new Color4(0.85f, 0.87f, 0.92f, 1f))
            .Add(OuterLength, 0f, new Color4(0.25f, 0.27f, 0.32f, 1f))
            .Build(PrimitiveType.Triangles));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _time += deltaTime;

        // glides along with the wind and bobs up and down
        Position.X += (_speed + 0.12f * weather.Wind) * deltaTime;
        Position.Y = _baseY + 0.03f * MathF.Sin(_time * 0.9f + _phase);
        WrapHorizontally();

        // gulls stay away at night and in bad weather
        bool good = weather.Daylight > 0.5f && weather.Current.Rain < 0.3f && weather.Current.Sand < 0.3f;
        _visibility = MathHelper.Lerp(_visibility, good ? 1f : 0f, 1f - MathF.Exp(-2f * deltaTime));
    }

    public override void Draw(Shader shader)
    {
        if (_visibility < 0.01f) return;

        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _visibility));

        var model = ModelMatrix;
        DrawMesh(shader, _body, model);

        // the wing tip lags a little behind the shoulder, which makes the flap look natural
        float shoulder = 0.35f + 0.5f * MathF.Sin(_time * _flapSpeed + _phase);
        float elbow = -0.55f + 0.45f * MathF.Sin(_time * _flapSpeed + _phase - 0.9f);

        // right wing; the tip is placed at the end of the inner segment, then moves with it
        var inner = Matrix4.CreateRotationZ(shoulder) * Matrix4.CreateTranslation(0f, 0.004f, 0f);
        var outer = Matrix4.CreateRotationZ(elbow) * Matrix4.CreateTranslation(InnerLength, 0f, 0f) * inner;

        DrawMesh(shader, _inner, inner * model);
        DrawMesh(shader, _outer, outer * model);
        DrawMesh(shader, _inner, inner * LeftSide * model);
        DrawMesh(shader, _outer, outer * LeftSide * model);

        shader.SetVector4("uTint", Vector4.One);
    }
}