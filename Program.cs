using OpenTK.Windowing.Desktop;

namespace MyRPGEngine;

class Program
{
    static void Main()
    {
        using var game = new Game(
            GameWindowSettings.Default,
            new NativeWindowSettings
            {
                ClientSize = (800, 600),
                Title = "My RPG"
            });

        game.Run();
    }
}