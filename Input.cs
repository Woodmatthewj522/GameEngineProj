using OpenTK.Windowing.GraphicsLibraryFramework;

namespace MyRPGEngine
{
    /// <summary>
    /// Snapshot-based input system.
    /// Call Update() once per frame with the current KeyboardState and MouseState.
    /// Use IsKeyDown / IsKeyPressed / IsKeyReleased for clean per-frame queries.
    /// </summary>
    public class InputManager
    {
        private KeyboardState _current = default!;
        private KeyboardState _previous = default!;
        private MouseState _mouseCurrent = default!;
        private MouseState _mousePrevious = default!;

        // Mouse position in screen pixels (top-left = 0,0)
        public float MouseX { get; private set; }
        public float MouseY { get; private set; }

        // -------------------------------------------------------
        // Frame update (call once at start of each frame)
        // -------------------------------------------------------
        public void Update(KeyboardState keyboard, MouseState mouse)
        {
            _previous = _current;
            _current = keyboard;

            _mousePrevious = _mouseCurrent;
            _mouseCurrent = mouse;

            MouseX = mouse.X;
            MouseY = mouse.Y;
        }

        // -------------------------------------------------------
        // Keyboard queries
        // -------------------------------------------------------

        /// <summary>True every frame while key is held.</summary>
        public bool IsKeyDown(Keys key) => _current.IsKeyDown(key);

        /// <summary>True only on the frame the key was first pressed.</summary>
        public bool IsKeyPressed(Keys key)
            => _current.IsKeyDown(key) && !_previous.IsKeyDown(key);

        /// <summary>True only on the frame the key was released.</summary>
        public bool IsKeyReleased(Keys key)
            => !_current.IsKeyDown(key) && _previous.IsKeyDown(key);

        // -------------------------------------------------------
        // Mouse queries
        // -------------------------------------------------------

        /// <summary>True every frame while mouse button is held.</summary>
        public bool IsMouseDown(MouseButton btn) => _mouseCurrent.IsButtonDown(btn);

        /// <summary>True only on the frame mouse button was first pressed.</summary>
        public bool IsMousePressed(MouseButton btn)
            => _mouseCurrent.IsButtonDown(btn) && !_mousePrevious.IsButtonDown(btn);

        /// <summary>True only on the frame mouse button was released.</summary>
        public bool IsMouseReleased(MouseButton btn)
            => !_mouseCurrent.IsButtonDown(btn) && _mousePrevious.IsButtonDown(btn);

        /// <summary>Returns true if mouse is inside the given screen rect.</summary>
        public bool IsMouseOver(float x, float y, float w, float h)
            => MouseX >= x && MouseX <= x + w && MouseY >= y && MouseY <= y + h;

        /// <summary>Returns true if mouse was just clicked inside the given screen rect.</summary>
        public bool IsClicked(float x, float y, float w, float h,
                              MouseButton btn = MouseButton.Left)
            => IsMousePressed(btn) && IsMouseOver(x, y, w, h);
    }
}