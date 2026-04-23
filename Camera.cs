using OpenTK.Mathematics;

namespace MyRPGEngine;

/// <summary>
/// Tracks the camera offset so the player stays within a central margin.
/// All world-space positions are offset by (-OffsetX, -OffsetY) to get screen coords.
/// </summary>
public class Camera
{
    public float OffsetX { get; private set; }
    public float OffsetY { get; private set; }

    private readonly int _screenW;
    private readonly int _screenH;

    public Camera(int screenW, int screenH)
    {
        _screenW = screenW;
        _screenH = screenH;
    }

    // -------------------------------------------------------
    // Update: keep player inside the dead-zone margin
    // -------------------------------------------------------
    public void Update(float playerWorldCX, float playerWorldCY)
    {
        int mx = Constants.CameraMarginX;
        int my = Constants.CameraMarginY;

        // Horizontal scroll
        if (playerWorldCX - OffsetX < mx)
            OffsetX = playerWorldCX - mx;
        else if (playerWorldCX - OffsetX > _screenW - mx)
            OffsetX = playerWorldCX - (_screenW - mx);

        // Vertical scroll
        if (playerWorldCY - OffsetY < my)
            OffsetY = playerWorldCY - my;
        else if (playerWorldCY - OffsetY > _screenH - my)
            OffsetY = playerWorldCY - (_screenH - my);
    }

    // -------------------------------------------------------
    // Convenience: jump camera to center on a world position
    // -------------------------------------------------------
    public void CenterOn(float worldX, float worldY)
    {
        OffsetX = worldX - _screenW / 2f;
        OffsetY = worldY - _screenH / 2f;
    }

    // -------------------------------------------------------
    // Coordinate conversion helpers
    // -------------------------------------------------------

    /// <summary>World X → screen X</summary>
    public float ToScreenX(float worldX) => worldX - OffsetX;

    /// <summary>World Y → screen Y</summary>
    public float ToScreenY(float worldY) => worldY - OffsetY;

    /// <summary>Screen X → world X</summary>
    public float ToWorldX(float screenX) => screenX + OffsetX;

    /// <summary>Screen Y → world Y</summary>
    public float ToWorldY(float screenY) => screenY + OffsetY;

    /// <summary>
    /// Returns true if the given world rect is (approximately) visible on screen.
    /// Adds a padding so objects just off-screen still get drawn.
    /// </summary>
    public bool IsVisible(float worldX, float worldY, float w, float h, float padding = 64f)
    {
        float sx = ToScreenX(worldX);
        float sy = ToScreenY(worldY);
        return sx + w + padding > 0 && sx - padding < _screenW &&
               sy + h + padding > 0 && sy - padding < _screenH;
    }
}