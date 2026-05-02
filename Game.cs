using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace MyRPGEngine;

public class Game : GameWindow
{
    // =======================================================
    // CORE
    // =======================================================
    private Renderer _renderer = null!;
    private Camera _camera = null!;
    private readonly InputManager _input = new();

    // =======================================================
    // PLAYER
    // =======================================================
    private Vector2 _playerPos = new(200, 200);
    private Vector2 _playerVel = Vector2.Zero;

    private const float PlayerSpeed = 220f;
    private const float PlayerSize = 50f;

    private float _playerHealth = 75f;
    private const float PlayerMaxHealth = 100f;

    // =======================================================
    // INIT
    // =======================================================
    public Game(GameWindowSettings gws, NativeWindowSettings nws)
        : base(gws, nws) => CenterWindow();

    protected override void OnLoad()
    {
        base.OnLoad();

        GL.ClearColor(0.08f, 0.08f, 0.12f, 1f);

        _renderer = new Renderer(Size.X, Size.Y);
        _camera = new Camera(Size.X, Size.Y);
        _renderer.Camera = _camera;

        Console.WriteLine("Engine started.");
    }

    // =======================================================
    // UPDATE
    // =======================================================
    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        float dt = (float)args.Time;

        _input.Update(KeyboardState, MouseState);

        if (_input.IsKeyDown(Keys.Escape)) Close();

        HandleMovement();
        UpdatePlayer(dt);
        UpdateCamera();
    }

    // -------------------------------------------------------
    private void HandleMovement()
    {
        Vector2 dir = Vector2.Zero;

        // FIX: In screen/world space Y increases downward, so
        //      W should increase Y and S should decrease Y.
        if (_input.IsKeyDown(Keys.W)) dir.Y -= 1;   // up   = negative Y in screen space
        if (_input.IsKeyDown(Keys.S)) dir.Y += 1;   // down = positive Y in screen space
        if (_input.IsKeyDown(Keys.A)) dir.X -= 1;   // left
        if (_input.IsKeyDown(Keys.D)) dir.X += 1;   // right

        _playerVel = dir.LengthSquared > 0
            ? Vector2.Normalize(dir) * PlayerSpeed
            : Vector2.Zero;
    }

    // -------------------------------------------------------
    private void UpdatePlayer(float dt)
    {
        _playerPos += _playerVel * dt;
    }

    // -------------------------------------------------------
    private void UpdateCamera()
    {
        // Follow the center of the player sprite
        _camera.Follow(_playerPos + new Vector2(PlayerSize / 2f));
    }

    // =======================================================
    // RENDER
    // =======================================================
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);

        GL.Clear(ClearBufferMask.ColorBufferBit);

        _renderer.Begin();  // sets world projection by default

        DrawWorld();
        DrawUI();           // DrawBar / DrawText switch projection internally

        _renderer.End();

        SwapBuffers();
    }

    // -------------------------------------------------------
    // WORLD SPACE  (camera moves these)
    // -------------------------------------------------------
    private void DrawWorld()
    {
        // Player body
        _renderer.DrawRect(
            _playerPos.X, _playerPos.Y,
            PlayerSize, PlayerSize,
            [0.2f, 0.8f, 1f, 1f]
        );

        // Player outline
        _renderer.DrawRectOutline(
            _playerPos.X, _playerPos.Y,
            PlayerSize, PlayerSize,
            [0f, 0f, 0f, 1f],
            2f
        );
    }

    // -------------------------------------------------------
    // SCREEN SPACE  (fixed HUD — Renderer handles projection swap)
    // -------------------------------------------------------
    private void DrawUI()
    {
        // Title
        _renderer.DrawText(
            "My RPG Engine",
            10, 10,
            [1f, 1f, 1f, 1f],
            2f
        );

        // Player position readout
        _renderer.DrawText(
            $"Pos: {(int)_playerPos.X} {(int)_playerPos.Y}",
            10, 40,
            [1f, 1f, 0f, 1f],
            2f
        );

        // Health label
        _renderer.DrawText(
            "HP",
            10, 72,
            [0.9f, 0.9f, 0.9f, 1f],
            1.5f
        );

        // Health bar
        _renderer.DrawBar(
            40, 70,
            180, 18,
            _playerHealth, PlayerMaxHealth,
            [0.2f, 0.9f, 0.3f, 1f],
            [0.15f, 0.15f, 0.15f, 1f]
        );

        // Health fraction text  e.g. "75/100"
        _renderer.DrawText(
            $"{(int)_playerHealth}/{(int)PlayerMaxHealth}",
            228, 72,
            [0.8f, 0.8f, 0.8f, 1f],
            1.5f
        );
    }

    // =======================================================
    // RESIZE
    // =======================================================
    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
        _renderer.SetProjection(e.Width, e.Height);
    }

    // =======================================================
    // CLEANUP
    // =======================================================
    protected override void OnUnload()
    {
        _renderer.Dispose();
        base.OnUnload();
    }
}