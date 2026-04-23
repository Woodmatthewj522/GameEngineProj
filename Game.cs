// ============================================================
// Game.cs  —  The Game Window & Main Loop
// ============================================================
// PYGAME EQUIVALENT:  Your Game class with the while loop inside run()
//
// In Pygame your loop looked like:
//
//   def run(self):
//       while self.running:
//           dt = self.clock.tick(60) / 1000
//           self.handle_events()
//           self.update(dt)
//           self.draw()
//           pygame.display.flip()
//
// OpenTK does the same thing but splits it into three override methods:
//   OnLoad()         →  your __init__ / setup code
//   OnUpdateFrame()  →  your update(dt)
//   OnRenderFrame()  →  your draw() + display.flip()
//   OnUnload()       →  your cleanup
//
// OpenTK calls these for you automatically in its own internal loop.
// ============================================================

using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace MyRPGEngine
{
    public class Game : GameWindow
    {
        // -------------------------------------------------------
        // Fields — things that exist for the life of the game
        // -------------------------------------------------------

        private Shader _shader = null!;      // Our GPU program (replaces pygame's drawing functions)
        private Triangle _triangle = null!;  // The thing we'll draw

        // Track time ourselves too, just like pygame's clock
        private double _totalTime = 0.0;

        // -------------------------------------------------------
        // Constructor
        // -------------------------------------------------------
        public Game(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
            : base(gameWindowSettings, nativeWindowSettings)
        {
            // Center the window on screen (like pygame.display.set_caption doesn't move it,
            // but this is a nice touch)
            CenterWindow();
        }

        // -------------------------------------------------------
        // OnLoad  —  runs ONCE when the window first opens
        // PYGAME EQUIVALENT:  __init__ / your setup code before the loop
        // -------------------------------------------------------
        protected override void OnLoad()
        {
            base.OnLoad();

            // Set the background clear color (like screen.fill((20, 20, 30)) in pygame)
            GL.ClearColor(0.1f, 0.1f, 0.15f, 1.0f);

            // Load our shader program (the GPU programs that control rendering)
            // Think of shaders as the "drawing rulebook" you hand to the GPU
            _shader = new Shader(VertexShaderSource, FragmentShaderSource);

            // Create the triangle geometry and upload it to the GPU
            _triangle = new Triangle();

            Console.WriteLine("Game loaded. Press ESC to quit.");
        }

        // -------------------------------------------------------
        // OnUpdateFrame  —  runs every frame, for LOGIC only
        // PYGAME EQUIVALENT:  update(dt)
        //
        // args.Time is your delta time in seconds — same as:
        //   dt = clock.tick(60) / 1000.0  in pygame
        // -------------------------------------------------------
        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            double dt = args.Time;     // Delta time in seconds (e.g. 0.016 for 60fps)
            _totalTime += dt;

            // ---- Input handling ----
            // PYGAME EQUIVALENT:
            //   for event in pygame.event.get():
            //       if event.type == pygame.QUIT: ...
            //   keys = pygame.key.get_pressed()
            //   if keys[pygame.K_ESCAPE]: ...

            var keyboard = KeyboardState;  // snapshot of current keyboard state

            if (keyboard.IsKeyDown(Keys.Escape))
            {
                Close();  // like pygame.quit() + sys.exit()
            }

            // ---- Update your game objects here ----
            // e.g.: _player.Update(dt);
            //       _enemies.ForEach(e => e.Update(dt));
        }

        // -------------------------------------------------------
        // OnRenderFrame  —  runs every frame, for DRAWING only
        // PYGAME EQUIVALENT:  draw() + pygame.display.flip()
        // -------------------------------------------------------
        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            // Clear the screen — like screen.fill((20, 20, 30)) at the start of draw()
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // ---- Draw your game objects here ----
            _shader.Use();                  // "activate" our shader program
            _triangle.Draw();               // issue the draw call

            // Swap the back buffer to the screen
            // PYGAME EQUIVALENT:  pygame.display.flip()
            SwapBuffers();
        }

        // -------------------------------------------------------
        // OnResize  —  called when the window is resized
        // -------------------------------------------------------
        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            // Tell OpenGL the new viewport dimensions
            // (In pygame this was mostly automatic)
            GL.Viewport(0, 0, e.Width, e.Height);
        }

        // -------------------------------------------------------
        // OnUnload  —  runs when the window closes
        // PYGAME EQUIVALENT:  pygame.quit()
        // -------------------------------------------------------
        protected override void OnUnload()
        {
            _triangle.Dispose();
            _shader.Dispose();
            base.OnUnload();
        }

        // ============================================================
        // SHADERS — the GPU programs
        // ============================================================
        // In pygame, the library handled all drawing internally.
        // In OpenGL YOU write the GPU code. These are written in GLSL,
        // a C-like language that runs on the GPU.
        //
        // There are always (at minimum) two shaders:
        //
        //  VERTEX SHADER   — runs once per vertex (corner of a shape)
        //                    decides WHERE on screen each point goes
        //
        //  FRAGMENT SHADER — runs once per pixel
        //                    decides what COLOR each pixel is
        //
        // For a triangle: 3 vertices → vertex shader runs 3 times
        //                 ~thousands of pixels → fragment shader runs thousands of times
        // ============================================================

        // Vertex Shader: takes a position, outputs it directly to screen
        private const string VertexShaderSource = @"
            #version 330 core

            // 'in' means this data comes IN from our vertex buffer (the Triangle class)
            // location = 0 matches the layout we set up in Triangle.cs
            layout (location = 0) in vec3 aPosition;

            void main()
            {
                // gl_Position is the built-in output — where this vertex ends up on screen
                // vec4 is a 4D vector; the w=1.0 component is needed for 3D math (more on this later)
                gl_Position = vec4(aPosition, 1.0);
            }
        ";

        // Fragment Shader: colors every pixel of the triangle red
        private const string FragmentShaderSource = @"
            #version 330 core

            // 'out' means this is the final color output for this pixel
            out vec4 FragColor;

            void main()
            {
                // vec4(R, G, B, Alpha) — values from 0.0 to 1.0
                // This makes the triangle a warm orange-red
                FragColor = vec4(0.9, 0.4, 0.2, 1.0);
            }
        ";
    }
}
