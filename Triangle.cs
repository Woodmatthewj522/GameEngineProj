// ============================================================
// Triangle.cs  —  Geometry uploaded to the GPU
// ============================================================
// PYGAME EQUIVALENT:
//   pygame.draw.polygon(screen, color, [(0,300),(400,0),(800,300)])
//
// In pygame you call draw functions every frame and pygame figures
// out how to put pixels on screen.
//
// In OpenGL you do it differently:
//   1. UPLOAD geometry to the GPU ONCE (in the constructor)
//   2. Just issue a draw call each frame (Draw method)
//
// This is why OpenGL is so much faster — the geometry data sits
// on the GPU and you just say "draw that thing you already have".
//
// KEY CONCEPTS:
//   VAO (Vertex Array Object)  — remembers the "shape description"
//   VBO (Vertex Buffer Object) — the actual geometry data on the GPU
// ============================================================

using OpenTK.Graphics.OpenGL4;

namespace MyRPGEngine
{
    public class Triangle : IDisposable
    {
        private int _vaoHandle;   // Vertex Array Object
        private int _vboHandle;   // Vertex Buffer Object
        private bool _disposed = false;

        // -------------------------------------------------------
        // Constructor — define geometry and upload it to the GPU
        // -------------------------------------------------------
        public Triangle()
        {
            // Define the triangle's vertices in "Normalized Device Coordinates" (NDC)
            // NDC is a coordinate system where:
            //   X: -1.0 (left)  to  +1.0 (right)
            //   Y: -1.0 (bottom) to +1.0 (top)
            //   Z: -1.0 (far)   to  +1.0 (near)   ← we'll use this for 3D later
            //
            // PYGAME EQUIVALENT: pygame uses pixel coords (0,0) top-left.
            // OpenGL's (0,0) is the CENTER of the screen. Think of it as a graph.
            //
            // Each row here is one vertex: X, Y, Z
            float[] vertices = {
                -0.5f, -0.5f, 0.0f,   // bottom-left
                 0.5f, -0.5f, 0.0f,   // bottom-right
                 0.0f,  0.5f, 0.0f,   // top-center
            };

            // ---- Create the VAO ----
            // The VAO remembers what data format we use, so we don't have to
            // re-describe it every frame. Create once, bind when drawing.
            _vaoHandle = GL.GenVertexArray();
            GL.BindVertexArray(_vaoHandle);   // "activate" this VAO

            // ---- Create the VBO and upload vertex data ----
            // The VBO is the actual buffer of floats sitting on the GPU
            _vboHandle = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vboHandle);
            GL.BufferData(
                BufferTarget.ArrayBuffer,
                vertices.Length * sizeof(float),  // size in bytes
                vertices,                          // the actual data
                BufferUsageHint.StaticDraw         // hint: this data won't change
            );

            // ---- Tell the GPU how to interpret those floats ----
            // Our vertex is: [X(float), Y(float), Z(float)] = 3 floats per vertex
            //
            // GL.VertexAttribPointer arguments:
            //   0           → attribute index (matches "layout(location=0)" in the vertex shader)
            //   3           → 3 floats per vertex (X, Y, Z)
            //   Float       → they're floats
            //   false       → don't normalize
            //   3*sizeof(f) → stride: how many bytes to skip to get to the next vertex
            //   0           → offset: where in each vertex this attribute starts
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // Unbind — good habit, prevents accidental modification
            GL.BindVertexArray(0);
        }

        // -------------------------------------------------------
        // Draw — issue the draw call
        // PYGAME EQUIVALENT:  pygame.draw.polygon(screen, ...) 
        // but called every frame, while our data stays on the GPU
        // -------------------------------------------------------
        public void Draw()
        {
            GL.BindVertexArray(_vaoHandle);              // "I want to draw THIS shape"
            GL.DrawArrays(PrimitiveType.Triangles, 0, 3); // draw 3 vertices as a triangle
        }

        // -------------------------------------------------------
        // Cleanup — free GPU memory
        // -------------------------------------------------------
        public void Dispose()
        {
            if (!_disposed)
            {
                GL.DeleteVertexArray(_vaoHandle);
                GL.DeleteBuffer(_vboHandle);
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
