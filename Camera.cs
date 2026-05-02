using OpenTK.Mathematics;

namespace MyRPGEngine;

public class Camera
{
    public Vector2 Position;

    // screen centering offset
    public Vector2 ScreenOffset;

    public Camera(int screenW, int screenH)
    {
        ScreenOffset = new Vector2(screenW / 2f, screenH / 2f);
    }

    public void Follow(Vector2 target)
    {
        Position = target;
    }
}