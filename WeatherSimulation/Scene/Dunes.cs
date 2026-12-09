using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Dunes : SceneObject
{
    private const int Columns = 80;

    private readonly float _baseY;
    private readonly float _amplitude;
    private readonly float _frequency;
    private readonly float _phase;
    private readonly Mesh _mesh;

    public Dunes(float baseY, float amplitude, float frequency, float phase, float bottomY,
        Color4 topColor, Color4 bottomColor)
    {
        _baseY = baseY;
        _amplitude = amplitude;
        _frequency = frequency;
        _phase = phase;

        var builder = new MeshBuilder();

        for (int i = 0; i <= Columns; i++)
        {
            float x = -WorldHalfWidth + 2f * WorldHalfWidth * i / Columns;

            builder.Add(x, RidgeY(x), topColor)
                   .Add(x, bottomY, bottomColor);
        }

        _mesh = Register(builder.Build(PrimitiveType.TriangleStrip));
    }

    // height of the ridge line at a given x: two sine waves with different frequencies make it uneven
    public float RidgeY(float x) =>
        _baseY + _amplitude * (MathF.Sin(x * _frequency + _phase)
                               + 0.5f * MathF.Sin(x * _frequency * 2.3f + _phase * 1.7f));

    public override void Draw(Shader shader) => DrawMesh(shader, _mesh, ModelMatrix);
}