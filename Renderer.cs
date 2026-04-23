using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyRPGEngine;

public class Renderer : IDisposable
{
    // -------------------------------------------------------
    // GL CORE
    // -------------------------------------------------------
    private readonly Shader _shader;
    private readonly int _vao;
    private readonly int _vbo;
    private bool _disposed;

    private Matrix4 _projection;
    private readonly float[] _quad = new float[12];

    // -------------------------------------------------------
    // FONT (simple bitmap font)
    // -------------------------------------------------------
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

        ['P'] = ["11110", "10001", "10001", "11110", "10000", "10000", "10000"],
        ['o'] = ["00000", "00000", "01110", "10001", "10001", "10001", "01110"],
        ['s'] = ["00000", "00000", "01111", "10000", "01110", "00001", "11110"],
        [':'] = ["00000", "00100", "00100", "00000", "00100", "00100", "00000"],
        [' '] = ["00000", "00000", "00000", "00000", "00000", "00000", "00000"]
    };

    // -------------------------------------------------------
    // CONSTRUCTOR
    // -------------------------------------------------------
    public Renderer(int screenW, int screenH)
    {
        _shader = new Shader(Shader.ColorVertSrc, Shader.ColorFragSrc);

        SetProjection(screenW, screenH);

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        GL.BufferData(BufferTarget.ArrayBuffer,
            12 * sizeof(float),
            IntPtr.Zero,
            BufferUsageHint.DynamicDraw);

        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float,
            false, 2 * sizeof(float), 0);

        GL.BindVertexArray(0);
    }

    // -------------------------------------------------------
    // FRAME CONTROL
    // -------------------------------------------------------
    public void Begin()
    {
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        _shader.Use();
        _shader.SetMatrix4("uProjection", _projection);
    }

    public void End() { }

    // -------------------------------------------------------
    // PROJECTION
    // -------------------------------------------------------
    public void SetProjection(int w, int h)
    {
        _projection = Matrix4.CreateOrthographicOffCenter(0, w, h, 0, -1f, 1f);
    }

    // -------------------------------------------------------
    // RECTANGLE (MAIN DRAW CALL)
    // -------------------------------------------------------
    public void DrawRect(float x, float y, float w, float h, float[] color, float alpha = 1f)
    {
        if (color == null || color.Length < 3)
            color = new float[] { 1, 1, 1, 1 };

        float a = (color.Length > 3 ? color[3] : 1f) * alpha;

        _shader.SetVec4("uColor", color[0], color[1], color[2], a);

        UploadQuad(x, y, w, h);
        GL.DrawArrays(PrimitiveType.Triangles, 0, 6);
    }

    // -------------------------------------------------------
    // OUTLINE
    // -------------------------------------------------------
    public void DrawRectOutline(float x, float y, float w, float h, float[] color, float thickness = 2f)
    {
        DrawRect(x, y, w, thickness, color);
        DrawRect(x, y + h - thickness, w, thickness, color);
        DrawRect(x, y, thickness, h, color);
        DrawRect(x + w - thickness, y, thickness, h, color);
    }

    // -------------------------------------------------------
    // HEALTH BAR
    // -------------------------------------------------------
    public void DrawBar(float x, float y, float w, float h,
        float value, float maxValue,
        float[] fill, float[] back)
    {
        DrawRect(x, y, w, h, back);

        float ratio = maxValue <= 0 ? 0 : Math.Clamp(value / maxValue, 0f, 1f);

        DrawRect(x, y, w * ratio, h, fill);

        DrawRectOutline(x, y, w, h, new float[] { 0f, 0f, 0f, 1f }, 1f);
    }

    // -------------------------------------------------------
    // TEXT RENDERING
    // -------------------------------------------------------
    public void DrawText(string text, float x, float y, float[] color, float scale = 2f)
    {
        if (string.IsNullOrEmpty(text)) return;

        float cx = x;

        foreach (char c in text)
        {
            if (!Font.TryGetValue(c, out var glyph))
            {
                cx += 6 * scale;
                continue;
            }

            for (int row = 0; row < 7; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    if (glyph[row][col] == '1')
                    {
                        DrawRect(
                            cx + col * scale,
                            y + row * scale,
                            scale,
                            scale,
                            color
                        );
                    }
                }
            }

            cx += 6 * scale;
        }
    }

    // -------------------------------------------------------
    // QUAD UPLOAD
    // -------------------------------------------------------
    private void UploadQuad(float x, float y, float w, float h)
    {
        _quad[0] = x; _quad[1] = y;
        _quad[2] = x + w; _quad[3] = y;
        _quad[4] = x; _quad[5] = y + h;

        _quad[6] = x + w; _quad[7] = y;
        _quad[8] = x + w; _quad[9] = y + h;
        _quad[10] = x; _quad[11] = y + h;

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        GL.BufferSubData(BufferTarget.ArrayBuffer,
            IntPtr.Zero,
            12 * sizeof(float),
            _quad);
    }

    // -------------------------------------------------------
    // CLEANUP
    // -------------------------------------------------------
    public void Dispose()
    {
        if (_disposed) return;

        _shader.Dispose();
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);

        _disposed = true;
    }
}