using OpenTK.Graphics.OpenGL4;

namespace MyRPGEngine
{
    public class Shader : IDisposable
    {
        public int Handle { get; private set; }
        private bool _disposed;

        // -------------------------------------------------------
        // Shader sources
        // -------------------------------------------------------

        // Colored quad shader (used for all gameplay rects)
        public const string ColorVertSrc = @"
#version 330 core
layout(location = 0) in vec2 aPosition;
uniform mat4 uProjection;
void main()
{
    gl_Position = uProjection * vec4(aPosition, 0.0, 1.0);
}";

        public const string ColorFragSrc = @"
#version 330 core
uniform vec4 uColor;
out vec4 fragColor;
void main()
{
    fragColor = uColor;
}";

        // -------------------------------------------------------
        // Construction
        // -------------------------------------------------------
        public Shader(string vertSrc, string fragSrc)
        {
            int vert = Compile(ShaderType.VertexShader, vertSrc);
            int frag = Compile(ShaderType.FragmentShader, fragSrc);

            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, vert);
            GL.AttachShader(Handle, frag);
            GL.LinkProgram(Handle);

            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int status);
            if (status == 0)
                throw new Exception($"Shader link error: {GL.GetProgramInfoLog(Handle)}");

            GL.DetachShader(Handle, vert);
            GL.DetachShader(Handle, frag);
            GL.DeleteShader(vert);
            GL.DeleteShader(frag);
        }

        private static int Compile(ShaderType type, string src)
        {
            int id = GL.CreateShader(type);
            GL.ShaderSource(id, src);
            GL.CompileShader(id);
            GL.GetShader(id, ShaderParameter.CompileStatus, out int ok);
            if (ok == 0)
                throw new Exception($"Shader compile error ({type}): {GL.GetShaderInfoLog(id)}");
            return id;
        }

        // -------------------------------------------------------
        // Uniform helpers
        // -------------------------------------------------------
        public void Use() => GL.UseProgram(Handle);

        public void SetMatrix4(string name, OpenTK.Mathematics.Matrix4 mat)
        {
            int loc = GL.GetUniformLocation(Handle, name);
            GL.UniformMatrix4(loc, false, ref mat);
        }

        public void SetVec4(string name, float r, float g, float b, float a)
        {
            int loc = GL.GetUniformLocation(Handle, name);
            GL.Uniform4(loc, r, g, b, a);
        }

        public void SetVec4(string name, float[] color)
        {
            if (color.Length < 4) return;
            SetVec4(name, color[0], color[1], color[2], color[3]);
        }

        // -------------------------------------------------------
        // Disposal
        // -------------------------------------------------------
        public void Dispose()
        {
            if (!_disposed)
            {
                GL.DeleteProgram(Handle);
                _disposed = true;
            }
        }
    }
}