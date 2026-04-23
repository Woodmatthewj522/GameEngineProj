// ============================================================
// Shader.cs  —  Compiles and manages GPU shader programs
// ============================================================
// PYGAME EQUIVALENT:  No direct equivalent — pygame handled all
// drawing internally. This is new territory, but you'll use the
// same Shader class in almost every project, barely changing it.
//
// Think of a Shader as a "drawing style" you compile once and
// then activate with Use() before drawing things that use it.
//
// Later you'll have multiple shaders:
//   - A terrain shader
//   - A character shader
//   - A UI shader
//   - A shadow map shader
// ============================================================

using OpenTK.Graphics.OpenGL4;

namespace MyRPGEngine
{
    public class Shader : IDisposable
    {
        // The handle is just an integer ID — OpenGL identifies everything by integer IDs
        public int Handle { get; private set; }

        private bool _disposed = false;

        // -------------------------------------------------------
        // Constructor — compile and link the shader program
        // -------------------------------------------------------
        public Shader(string vertexSource, string fragmentSource)
        {
            // Step 1: Compile the vertex shader
            int vertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShader, vertexSource);
            GL.CompileShader(vertexShader);
            CheckShaderErrors(vertexShader, "VERTEX");

            // Step 2: Compile the fragment shader
            int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShader, fragmentSource);
            GL.CompileShader(fragmentShader);
            CheckShaderErrors(fragmentShader, "FRAGMENT");

            // Step 3: Link both into a single "program" the GPU can run
            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, vertexShader);
            GL.AttachShader(Handle, fragmentShader);
            GL.LinkProgram(Handle);
            CheckProgramErrors(Handle);

            // Step 4: Clean up the individual shader objects — they're baked into the program now
            GL.DetachShader(Handle, vertexShader);
            GL.DetachShader(Handle, fragmentShader);
            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);
        }

        // -------------------------------------------------------
        // Use — activate this shader for subsequent draw calls
        // PYGAME EQUIVALENT:  no direct equivalent, but imagine it
        // as "switching which brush/style you're drawing with"
        // -------------------------------------------------------
        public void Use()
        {
            GL.UseProgram(Handle);
        }

        // -------------------------------------------------------
        // Uniform setters — send data FROM your C# code TO the GPU
        //
        // Later you'll use these constantly:
        //   shader.SetMatrix4("model", modelMatrix);
        //   shader.SetMatrix4("view", camera.ViewMatrix);
        //   shader.SetMatrix4("projection", camera.ProjectionMatrix);
        //
        // PYGAME EQUIVALENT:  like passing arguments to a draw function,
        // except these go to the GPU program instead of a Python function
        // -------------------------------------------------------
        public void SetInt(string name, int value)
        {
            GL.Uniform1(GL.GetUniformLocation(Handle, name), value);
        }

        public void SetFloat(string name, float value)
        {
            GL.Uniform1(GL.GetUniformLocation(Handle, name), value);
        }

        public void SetVector3(string name, OpenTK.Mathematics.Vector3 value)
        {
            GL.Uniform3(GL.GetUniformLocation(Handle, name), value);
        }

        public void SetMatrix4(string name, OpenTK.Mathematics.Matrix4 matrix)
        {
            GL.UniformMatrix4(GL.GetUniformLocation(Handle, name), false, ref matrix);
        }

        // -------------------------------------------------------
        // Error checking — very helpful when learning GLSL
        // -------------------------------------------------------
        private static void CheckShaderErrors(int shader, string type)
        {
            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shader);
                Console.WriteLine($"ERROR: {type} shader compilation failed:\n{infoLog}");
            }
        }

        private static void CheckProgramErrors(int program)
        {
            GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(program);
                Console.WriteLine($"ERROR: Shader program linking failed:\n{infoLog}");
            }
        }

        // -------------------------------------------------------
        // Cleanup
        // -------------------------------------------------------
        public void Dispose()
        {
            if (!_disposed)
            {
                GL.DeleteProgram(Handle);
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
