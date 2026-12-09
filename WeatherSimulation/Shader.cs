using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace WeatherSimulation;

public class Shader : IDisposable
{
    private readonly Dictionary<string, int> _uniformLocations = new();

    public int Handle { get; }

    public Shader(string vertexPath, string fragmentPath)
    {
        int vert = Compile(ShaderType.VertexShader, vertexPath);
        int frag = Compile(ShaderType.FragmentShader, fragmentPath);

        Handle = GL.CreateProgram();
        GL.AttachShader(Handle, vert);
        GL.AttachShader(Handle, frag);
        GL.LinkProgram(Handle);

        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0)
            throw new Exception($"Shader link error: {GL.GetProgramInfoLog(Handle)}");

        // the stage objects are copied into the program, so free them
        GL.DetachShader(Handle, vert);
        GL.DetachShader(Handle, frag);
        GL.DeleteShader(vert);
        GL.DeleteShader(frag);
    }

    // reads a GLSL file (path relative to the exe) and compiles one stage
    private static int Compile(ShaderType type, string relativePath)
    {
        string source = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, relativePath));

        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);

        GL.GetShader(shader, ShaderParameter.CompileStatus, out int compiled);
        if (compiled == 0)
            throw new Exception($"{type} compile error in {relativePath}: {GL.GetShaderInfoLog(shader)}");

        return shader;
    }

    public void Use() => GL.UseProgram(Handle);

    // uploads a mat4 uniform (OpenTK matrices arrive transposed, which is what GLSL's M * v needs)
    public void SetMatrix4(string name, Matrix4 value)
    {
        Use();
        GL.UniformMatrix4(GetLocation(name), false, ref value);
    }

    public void SetVector4(string name, Vector4 value)
    {
        Use();
        GL.Uniform4(GetLocation(name), value);
    }

    public void SetVector3(string name, Vector3 value)
    {
        Use();
        GL.Uniform3(GetLocation(name), value);
    }

    public void SetFloat(string name, float value)
    {
        Use();
        GL.Uniform1(GetLocation(name), value);
    }

    // uniform locations are looked up once and cached
    private int GetLocation(string name)
    {
        if (_uniformLocations.TryGetValue(name, out int location))
            return location;

        location = GL.GetUniformLocation(Handle, name);
        if (location == -1)
            throw new Exception($"Uniform '{name}' not found in shader");

        _uniformLocations[name] = location;
        return location;
    }

    public void Dispose() => GL.DeleteProgram(Handle);
}