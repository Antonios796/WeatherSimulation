using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

// The lit windows of a Skyline as Points. They switch on group by group when it gets dark.
// With a mirror axis it draws the reflection in the water instead.
public class SkylineWindows : SceneObject
{
    private const float PointSize = 3f;

    private readonly Mesh[] _groups;
    private readonly float[] _alpha;
    private readonly Matrix4? _mirror;
    private readonly float _strength; // reflections are dimmer

    public SkylineWindows(Skyline skyline, float? mirrorAxisY = null)
    {
        Lit = false; // windows are light sources

        _groups = new Mesh[skyline.WindowGroups.Count];
        _alpha = new float[_groups.Length];
        for (int i = 0; i < _groups.Length; i++)
            _groups[i] = Register(new Mesh(skyline.WindowGroups[i], PrimitiveType.Points));

        _strength = 1f;
        if (mirrorAxisY is float axis)
        {
            // flip around y = axis, same idea as WaterReflection
            _mirror = Matrix4.CreateTranslation(0f, -axis, 0f)
                      * Matrix4.CreateScale(1f, -1f, 1f)
                      * Matrix4.CreateTranslation(0f, axis, 0f);
            _strength = 0.35f;
        }
    }

    public override void Update(float deltaTime, WeatherManager weather)
    {
        // group i starts to light up at 0.1 + 0.15 * i and is fully on a bit later
        for (int i = 0; i < _alpha.Length; i++)
            _alpha[i] = Math.Clamp((weather.LightsOn - (0.1f + 0.15f * i)) * 4f, 0f, 1f) * _strength;
    }

    public override void Draw(Shader shader)
    {
        if (_mirror is Matrix4 mirror)
            shader.SetMatrix4("uWorld", mirror);

        shader.SetFloat("uPointSize", PointSize);

        for (int i = 0; i < _groups.Length; i++)
        {
            if (_alpha[i] < 0.01f) continue;

            shader.SetVector4("uTint", new Vector4(1f, 1f, 1f, _alpha[i]));
            DrawMesh(shader, _groups[i], ModelMatrix);
        }

        shader.SetVector4("uTint", Vector4.One);
        shader.SetFloat("uPointSize", 2f);
        if (_mirror != null)
            shader.SetMatrix4("uWorld", Matrix4.Identity);
    }
}