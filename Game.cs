using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace MyRPGEngine;

public class Game : GameWindow
{
    // -------------------------------------------------------
    // Core Systems
    // -------------------------------------------------------
    private Renderer _renderer = null!;
    private InputManager _input = new InputManager();

    // -------------------------------------------------------
    // Game State
    // -------------------------------------------------------
    private Vector2 _playerPos = new Vector2(200, 200);
    private float _playerSpeed = 220f;

    private float _playerHealth = 75f;
    private float _playerMaxHealth = 100f;

    private double _totalTime = 0;

    // -------------------------------------------------------
    // Constructor
    // -------------------------------------------------------
    public Game(GameWindowSettings gws, NativeWindowSettings nws)
        : base(gws, nws)
    {
        CenterWindow();
    }

    // -------------------------------------------------------
    // OnLoad
    // -------------------------------------------------------
    protected override void OnLoad()
    {
        base.OnLoad();

        GL.ClearColor(0.08f, 0.08f, 0.12f, 1f);

        _renderer = new Renderer(Size.X, Size.Y);

        Console.WriteLine("Game started — WASD to move, ESC to quit");
    }

    // -------------------------------------------------------
    // Update (Logic)
    // -------------------------------------------------------
    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        float dt = (float)args.Time;
        _totalTime += dt;

        _input.Update(KeyboardState, MouseState);

        if (_input.IsKeyDown(Keys.Escape))
            Close();

        // ---------------- Movement ----------------
        Vector2 dir = Vector2.Zero;

        if (_input.IsKeyDown(Keys.W)) dir.Y -= 1;
        if (_input.IsKeyDown(Keys.S)) dir.Y += 1;
        if (_input.IsKeyDown(Keys.A)) dir.X -= 1;
        if (_input.IsKeyDown(Keys.D)) dir.X += 1;

        if (dir.LengthSquared > 0)
            dir = dir.Normalized();

        _playerPos += dir * _playerSpeed * dt;

    }
    // -------------------------------------------------------
    // Render
    // -------------------------------------------------------
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);

        GL.Clear(ClearBufferMask.ColorBufferBit);

        _renderer.Begin();

        // ---------------- Player ----------------
        _renderer.DrawRect(
            _playerPos.X,
            _playerPos.Y,
            50, 50,
            new float[] { 0.2f, 0.8f, 1.0f, 1f }
        );
        _renderer.DrawRectOutline(
            _playerPos.X,
            _playerPos.Y,
            50, 50,
            new float[] { 0f, 0f, 0f, 1f },
            2f
        );

        // ---------------- UI ----------------
        _renderer.DrawText(
            "My RPG Engine",
            10, 10,
            new float[] { 1f, 1f, 1f, 1f },
            2f
        );

        _renderer.DrawText(
            $"Pos: {(int)_playerPos.X}, {(int)_playerPos.Y}",
            10, 40,
            new float[] { 1f, 1f, 0f, 1f }
        );

        _renderer.DrawBar(
            10, 70,
            200, 20,
            _playerHealth,
            _playerMaxHealth,
            new float[] { 0.2f, 0.9f, 0.3f, 1f }, // green
            new float[] { 0.2f, 0.2f, 0.2f, 1f }  // background
        );

        _renderer.End();

        SwapBuffers();
    }

    // -------------------------------------------------------
    // Resize
    // -------------------------------------------------------
    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);

        GL.Viewport(0, 0, e.Width, e.Height);
        _renderer.SetProjection(e.Width, e.Height);
    }

    // -------------------------------------------------------
    // Cleanup
    // -------------------------------------------------------
    protected override void OnUnload()
    {
        _renderer.Dispose();
        base.OnUnload();
    }
}