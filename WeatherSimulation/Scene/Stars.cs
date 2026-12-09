using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Stars : SceneObject
{
    private readonly Mesh _mesh;
    private float _alpha;

    public Stars(int count)
    {
        Lit = false;

        var random = new Random(7); // fixed seed: the same sky on every run
        var builder = new MeshBuilder();

        for (int i = 0; i < count; i++)
        {
            float x = (random.NextSingle() * 2f - 1f) * WrapX;
            float y = -0.1f + random.NextSingle() * 1.2f; // the ones below the horizon are hidden by the dunes
            float brightness = 0.5f + 0.5f * random.NextSingle();

            builder.Add(x, y, new Color4(brightness, brightness, brightness, 1f));
        }

        _mesh = Register(builder.Build(PrimitiveType.Points));
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        // appear only when it is dark and the sky is not covered by clouds
        float night = 1f - weather.Daylight;
        _alpha = night * night * (1f - 0.8f * weather.Current.CloudCover);
    }

    public override void Draw(Shader shader)
    {
        if (_alpha < 0.01f) return;

        shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _alpha));
        shader.SetFloat("uPointSize", 2.5f);
        DrawMesh(shader, _mesh, ModelMatrix);
        shader.SetVector4("uTint", Vector4.One);
    }
}