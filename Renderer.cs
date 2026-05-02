using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyRPGEngine;

public class Renderer : IDisposable
{
    private readonly Shader _shader;
    private readonly int _vao;
    private readonly int _vbo;
    private bool _disposed;

    // Separate projections for world and screen space
    private Matrix4 _worldProjection;
    private Matrix4 _screenProjection;

    private readonly float[] _quad = new float[12];

    public Camera? Camera { get; set; }

    // =======================================================
    // FONT
    // =======================================================
    private static readonly Dictionary<char, string[]> Font = new()
    {
        ['0'] = ["01110", "10001", "10011", "10101", "11001", "10001", "01110"],
        ['1'] = ["00100", "01100", "00100", "00100", "00100", "00100", "01110"],
        ['2'] = ["01110", "10001", "00001", "00010", "00100", "01000", "11111"],
        ['3'] = ["01110", "10001", "00001", "00110", "00001", "10001", "01110"],
        ['4'] = ["00010", "00110", "01010", "10010", "11111", "00010", "00010"],
        ['5'] = ["11111", "10000", "11110", "00001", "00001", "10001", "01110"],
        ['6'] = ["00110", "01000", "10000", "11110", "10001", "10001", "01110"],
        ['7'] = ["11111", "00001", "00010", "00100", "01000", "01000", "01000"],
        ['8'] = ["01110", "10001", "10001", "01110", "10001", "10001", "01110"],
        ['9'] = ["01110", "10001", "10001", "01111", "00001", "00010", "01100"],
        ['A'] = ["01110", "10001", "10001", "11111", "10001", "10001", "10001"],
        ['B'] = ["11110", "10001", "10001", "11110", "10001", "10001", "11110"],
        ['C'] = ["01110", "10001", "10000", "10000", "10000", "10001", "01110"],
        ['D'] = ["11110", "10001", "10001", "10001", "10001", "10001", "11110"],
        ['E'] = ["11111", "10000", "10000", "11110", "10000", "10000", "11111"],
        ['F'] = ["11111", "10000", "10000", "11110", "10000", "10000", "10000"],
        ['G'] = ["01110", "10001", "10000", "10111", "10001", "10001", "01111"],
        ['H'] = ["10001", "10001", "10001", "11111", "10001", "10001", "10001"],
        ['I'] = ["01110", "00100", "00100", "00100", "00100", "00100", "01110"],
        ['L'] = ["10000", "10000", "10000", "10000", "10000", "10000", "11111"],
        ['M'] = ["10001", "11011", "10101", "10001", "10001", "10001", "10001"],
        ['N'] = ["10001", "11001", "10101", "10011", "10001", "10001", "10001"],
        ['O'] = ["01110", "10001", "10001", "10001", "10001", "10001", "01110"],
        ['P'] = ["11110", "10001", "10001", "11110", "10000", "10000", "10000"],
        ['R'] = ["11110", "10001", "10001", "11110", "10100", "10010", "10001"],
        ['S'] = ["01111", "10000", "10000", "01110", "00001", "00001", "11110"],
        ['T'] = ["11111", "00100", "00100", "00100", "00100", "00100", "00100"],
        ['V'] = ["10001", "10001", "10001", "10001", "10001", "01010", "00100"],
        ['W'] = ["10001", "10001", "10001", "10101", "10101", "11011", "10001"],
        ['X'] = ["10001", "10001", "01010", "00100", "01010", "10001", "10001"],
        ['Y'] = ["10001", "10001", "01010", "00100", "00100", "00100", "00100"],
        ['Z'] = ["11111", "00001", "00010", "00100", "01000", "10000", "11111"],
        ['a'] = ["00000", "00000", "01110", "00001", "01111", "10001", "01111"],
        ['b'] = ["10000", "10000", "11110", "10001", "10001", "10001", "11110"],
        ['c'] = ["00000", "00000", "01110", "10000", "10000", "10001", "01110"],
        ['d'] = ["00001", "00001", "01111", "10001", "10001", "10001", "01111"],
        ['e'] = ["00000", "00000", "01110", "10001", "11111", "10000", "01110"],
        ['g'] = ["00000", "01111", "10001", "10001", "01111", "00001", "01110"],
        ['h'] = ["10000", "10000", "11110", "10001", "10001", "10001", "10001"],
        ['i'] = ["00100", "00000", "01100", "00100", "00100", "00100", "01110"],
        ['l'] = ["01100", "00100", "00100", "00100", "00100", "00100", "01110"],
        ['m'] = ["00000", "00000", "11010", "10101", "10101", "10001", "10001"],
        ['n'] = ["00000", "00000", "11110", "10001", "10001", "10001", "10001"],
        ['o'] = ["00000", "00000", "01110", "10001", "10001", "10001", "01110"],
        ['p'] = ["00000", "11110", "10001", "10001", "11110", "10000", "10000"],
        ['r'] = ["00000", "00000", "01110", "10001", "10000", "10000", "10000"],
        ['s'] = ["00000", "00000", "01111", "10000", "01110", "00001", "11110"],
        ['t'] = ["00100", "00100", "01110", "00100", "00100", "00101", "00010"],
        ['u'] = ["00000", "00000", "10001", "10001", "10001", "10001", "01111"],
        ['v'] = ["00000", "00000", "10001", "10001", "10001", "01010", "00100"],
        ['w'] = ["00000", "00000", "10001", "10001", "10101", "10101", "01010"],
        ['x'] = ["00000", "00000", "10001", "01010", "00100", "01010", "10001"],
        ['y'] = ["00000", "10001", "10001", "01111", "00001", "10001", "01110"],
        ['-'] = ["00000", "00000", "00000", "11111", "00000", "00000", "00000"],
        ['+'] = ["00000", "00100", "00100", "11111", "00100", "00100", "00000"],
        ['/'] = ["00001", "00001", "00010", "00100", "01000", "10000", "10000"],
        ['('] = ["00010", "00100", "01000", "01000", "01000", "00100", "00010"],
        [')'] = ["01000", "00100", "00010", "00010", "00010", "00100", "01000"],
        ['.'] = ["00000", "00000", "00000", "00000", "00000", "01100", "01100"],
        [','] = ["00000", "00000", "00000", "00000", "01100", "00100", "01000"],
        ['!'] = ["00100", "00100", "00100", "00100", "00000", "01110", "01110"],
        ['?'] = ["01110", "10001", "00001", "00010", "00100", "00000", "00100"],
        [':'] = ["00000", "00100", "00100", "00000", "00100", "00100", "00000"],
        [' '] = ["00000", "00000", "00000", "00000", "00000", "00000", "00000"],
    };

    // =======================================================
    public Renderer(int screenW, int screenH)
    {
        _shader = new Shader(Shader.ColorVertSrc, Shader.ColorFragSrc);

        SetProjection(screenW, screenH);

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, 12 * sizeof(float), IntPtr.Zero, BufferUsageHint.DynamicDraw);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
    }

    // =======================================================
    // PROJECTION
    // =======================================================
    public void SetProjection(int w, int h)
    {
        // Both use same dimensions; world projection gets offset by camera each frame
        _screenProjection = Matrix4.CreateOrthographicOffCenter(0, w, h, 0, -1f, 1f);
        _worldProjection = _screenProjection;
    }

    // Rebuilds world projection from camera offset each Begin()
    private void RefreshWorldProjection()
    {
        if (Camera == null)
        {
            _worldProjection = _screenProjection;
            return;
        }

        // Camera.Position is the world point shown at screen center.
        // Subtract ScreenOffset to get the world-space top-left corner of the viewport.
        float left = Camera.Position.X - Camera.ScreenOffset.X;
        float top = Camera.Position.Y - Camera.ScreenOffset.Y;
        float right = left + Camera.ScreenOffset.X * 2f;
        float bottom = top + Camera.ScreenOffset.Y * 2f;

        _worldProjection = Matrix4.CreateOrthographicOffCenter(left, right, bottom, top, -1f, 1f);
    }

    // =======================================================
    // BEGIN / END
    // =======================================================
    public void Begin()
    {
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        _shader.Use();

        RefreshWorldProjection();

        // Start in world space by default
        UseWorldProjection();
    }

    public void End() { }

    // Switch to world-space projection (affected by camera)
    public void UseWorldProjection()
        => _shader.SetMatrix4("uProjection", _worldProjection);

    // Switch to screen-space projection (HUD, text, bars)
    public void UseScreenProjection()
        => _shader.SetMatrix4("uProjection", _screenProjection);

    // =======================================================
    // WORLD DRAWING  (camera-aware)
    // =======================================================
    public void DrawRect(float x, float y, float w, float h, float[] color, float alpha = 1f)
    {
        float a = (color.Length > 3 ? color[3] : 1f) * alpha;
        _shader.SetVec4("uColor", color[0], color[1], color[2], a);
        UploadQuad(x, y, w, h);
        GL.DrawArrays(PrimitiveType.Triangles, 0, 6);
    }

    public void DrawRectOutline(float x, float y, float w, float h, float[] color, float t = 2f)
    {
        DrawRect(x, y, w, t, color);
        DrawRect(x, y + h - t, w, t, color);
        DrawRect(x, y, t, h, color);
        DrawRect(x + w - t, y, t, h, color);
    }

    // Filled circle approximated with triangles (world space)
    public void DrawCircle(float cx, float cy, float radius, float[] color, int segments = 24)
    {
        float a = color.Length > 3 ? color[3] : 1f;
        _shader.SetVec4("uColor", color[0], color[1], color[2], a);

        float[] verts = new float[segments * 6];
        float step = MathF.Tau / segments;

        for (int i = 0; i < segments; i++)
        {
            float a0 = i * step, a1 = (i + 1) * step;
            int o = i * 6;
            verts[o] = cx; verts[o + 1] = cy;
            verts[o + 2] = cx + MathF.Cos(a0) * radius; verts[o + 3] = cy + MathF.Sin(a0) * radius;
            verts[o + 4] = cx + MathF.Cos(a1) * radius; verts[o + 5] = cy + MathF.Sin(a1) * radius;
        }

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, verts.Length * sizeof(float), verts, BufferUsageHint.DynamicDraw);
        GL.DrawArrays(PrimitiveType.Triangles, 0, segments * 3);

        // Restore VBO size for quad drawing
        GL.BufferData(BufferTarget.ArrayBuffer, 12 * sizeof(float), IntPtr.Zero, BufferUsageHint.DynamicDraw);
    }

    // Line (world space)
    public void DrawLine(float x1, float y1, float x2, float y2, float[] color, float thickness = 2f)
    {
        float dx = x2 - x1, dy = y2 - y1;
        float len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 0.001f) return;

        float nx = -dy / len * (thickness / 2f);
        float ny = dx / len * (thickness / 2f);

        float[] verts = {
            x1 + nx, y1 + ny,
            x1 - nx, y1 - ny,
            x2 - nx, y2 - ny,
            x1 + nx, y1 + ny,
            x2 - nx, y2 - ny,
            x2 + nx, y2 + ny,
        };

        float a = color.Length > 3 ? color[3] : 1f;
        _shader.SetVec4("uColor", color[0], color[1], color[2], a);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, verts.Length * sizeof(float), verts, BufferUsageHint.DynamicDraw);
        GL.DrawArrays(PrimitiveType.Triangles, 0, 6);
        GL.BufferData(BufferTarget.ArrayBuffer, 12 * sizeof(float), IntPtr.Zero, BufferUsageHint.DynamicDraw);
    }

    // =======================================================
    // SCREEN-SPACE DRAWING  (HUD — not affected by camera)
    // =======================================================

    /// <summary>
    /// Draws a filled bar at a fixed screen position.
    /// Automatically switches to screen projection and restores world projection after.
    /// </summary>
    public void DrawBar(float x, float y, float w, float h,
        float value, float maxValue,
        float[] fill, float[] back)
    {
        UseScreenProjection();

        // Background
        DrawRect(x, y, w, h, back);

        // Fill
        float ratio = maxValue <= 0f ? 0f : Math.Clamp(value / maxValue, 0f, 1f);
        DrawRect(x, y, w * ratio, h, fill);

        // Border
        DrawRectOutline(x, y, w, h, [0f, 0f, 0f, 1f], 1f);

        UseWorldProjection();
    }

    /// <summary>
    /// Draws pixel-font text at a fixed screen position.
    /// Automatically switches to screen projection and restores world projection after.
    /// </summary>
    public void DrawText(string text, float x, float y, float[] color, float scale = 2f)
    {
        UseScreenProjection();

        float cx = x;
        foreach (char c in text)
        {
            if (!Font.TryGetValue(c, out var g))
            {
                cx += 6 * scale;
                continue;
            }

            for (int row = 0; row < 7; row++)
                for (int col = 0; col < 5; col++)
                    if (g[row][col] == '1')
                        DrawRect(cx + col * scale, y + row * scale, scale, scale, color);

            cx += 6 * scale;
        }

        UseWorldProjection();
    }

    /// <summary>
    /// Measures the pixel width of a string at a given scale.
    /// Useful for right-aligning or centering HUD text.
    /// </summary>
    public float MeasureText(string text, float scale = 2f)
        => text.Length * 6 * scale;

    // =======================================================
    // INTERNAL
    // =======================================================
    private void UploadQuad(float x, float y, float w, float h)
    {
        _quad[0] = x; _quad[1] = y;
        _quad[2] = x + w; _quad[3] = y;
        _quad[4] = x; _quad[5] = y + h;
        _quad[6] = x + w; _quad[7] = y;
        _quad[8] = x + w; _quad[9] = y + h;
        _quad[10] = x; _quad[11] = y + h;

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, 12 * sizeof(float), _quad);
    }

    // =======================================================
    public void Dispose()
    {
        if (_disposed) return;
        _shader.Dispose();
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        _disposed = true;
    }
}