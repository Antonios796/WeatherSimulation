using OpenTK.Mathematics;

namespace WeatherSimulation;

// Draws other objects again, flipped upside down around a horizontal line and faded
public class WaterReflection : SceneObject
{
    private readonly SceneObject[] _sources;
    private readonly Matrix4 _mirror;

    public WaterReflection(float axisY, params SceneObject[] sources)
    {
        _sources = sources;

        // reflection around y = axisY: move the line to y = 0, flip y, move back
        _mirror = Matrix4.CreateTranslation(0f, -axisY, 0f)
                  * Matrix4.CreateScale(1f, -1f, 1f)
                  * Matrix4.CreateTranslation(0f, axisY, 0f);
    }

    public override void Draw(Shader shader)
    {
        shader.SetMatrix4("uWorld", _mirror);
        shader.SetVector4("uTint", new Vector4(0.75f, 0.85f, 1f, 0.45f)); // bluish and see-through

        foreach (var source in _sources)
            source.Draw(shader);

        shader.SetMatrix4("uWorld", Matrix4.Identity);
        shader.SetVector4("uTint", Vector4.One);
    }
}