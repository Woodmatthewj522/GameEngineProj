// ============================================================
// Program.cs  —  Entry Point
// ============================================================
// PYGAME EQUIVALENT:
//   if __name__ == "__main__":
//       game = Game()
//       game.run()
//
// In Pygame you created a Game class and called run().
// Here we create our Game window and call Run() — identical idea.
// ============================================================

using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;

namespace MyRPGEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            // Window settings (like pygame.display.set_mode((800, 600)))
            var nativeWindowSettings = new NativeWindowSettings()
            {
                ClientSize = new Vector2i(800, 600),
                Title = "My RPG Engine",
            };

            // GameWindowSettings controls the update/render loop timing
            var gameWindowSettings = GameWindowSettings.Default;

            // Create and run the game — this blocks until the window closes
            using (var game = new Game(gameWindowSettings, nativeWindowSettings))
            {
                // RenderFrequency = 0 means "as fast as possible" (uncapped)
                // You can set it to 60.0 to cap at 60 FPS
                game.UpdateFrequency = 0;
                game.Run();
            }
        }
    }
}
