using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// Particle system: each drop is a short streak that falls at its own speed
public class Rain : SceneObject
{
    private const int MaxDrops = 400;
    private const float TopY = 1.2f;
    private const float BottomY = -1.1f;
    private const int FloatsPerDrop = 12; // two vertices (head and tail) x 6 floats

    private readonly float[] _x = new float[MaxDrops];
    private readonly float[] _y = new float[MaxDrops];
    private readonly float[] _speed = new float[MaxDrops];  // fall speed, world units per second
    private readonly float[] _length = new float[MaxDrops]; // streak length
    private readonly float[] _vertices = new float[MaxDrops * FloatsPerDrop];
    private readonly Mesh _mesh;
    private int _activeDrops;

    public Rain()
    {
        for (int i = 0; i < MaxDrops; i++)
        {
            _x[i] = RandomX();
            _y[i] = BottomY + Random.Shared.NextSingle() * (TopY - BottomY); // spread over the whole height at the start
            _speed[i] = 1.8f + Random.Shared.NextSingle() * 0.9f;
            _length[i] = 0.05f + Random.Shared.NextSingle() * 0.05f;

            // bluish white head, tail fades out; the colors never change, so they are written once
            int v = i * FloatsPerDrop;
            SetColor(v + 2, 0.75f, 0.85f, 1f, 0.6f);
            SetColor(v + 8, 0.75f, 0.85f, 1f, 0f);
        }

        _mesh = Register(new Mesh(_vertices, PrimitiveType.Lines, BufferUsageHint.DynamicDraw));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        _activeDrops = Math.Min(MaxDrops, (int)(MaxDrops * weather.Current.Rain));
        float slant = weather.Wind * 0.9f; // sideways speed: the wind tilts the rain

        for (int i = 0; i < _activeDrops; i++)
        {
            _x[i] += slant * deltaTime;
            _y[i] -= _speed[i] * deltaTime;

            // back to the top at a new x after reaching the bottom
            if (_y[i] < BottomY)
            {
                _y[i] = TopY;
                _x[i] = RandomX();
            }

            if (_x[i] > WrapX) _x[i] = -WrapX;
            else if (_x[i] < -WrapX) _x[i] = WrapX;

            // the tail trails behind the head, against the direction of motion
            var direction = Vector2.Normalize(new Vector2(slant, -_speed[i]));
            int v = i * FloatsPerDrop;
            _vertices[v] = _x[i];
            _vertices[v + 1] = _y[i];
            _vertices[v + 6] = _x[i] - direction.X * _length[i];
            _vertices[v + 7] = _y[i] - direction.Y * _length[i];
        }

        if (_activeDrops > 0)
            _mesh.Update(_vertices);
    }

    public override void Draw(Shader shader)
    {
        if (_activeDrops == 0) return;

        shader.SetMatrix4("uModel", ModelMatrix);
        _mesh.Draw(_activeDrops * 2);
    }

    private void SetColor(int index, float r, float g, float b, float a)
    {
        _vertices[index] = r;
        _vertices[index + 1] = g;
        _vertices[index + 2] = b;
        _vertices[index + 3] = a;
    }

    private static float RandomX() => (Random.Shared.NextSingle() * 2f - 1f) * WrapX;
}