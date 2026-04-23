# MyRPGEngine — C# / OpenTK Boilerplate

A minimal 3D engine starter in C# with OpenTK, annotated for developers coming from Pygame.

## Setup

```bash
# 1. Install .NET 8 SDK from https://dotnet.microsoft.com/download

# 2. Restore packages
dotnet restore

# 3. Run the project
dotnet run
```

You should see a dark window with an orange triangle. Press ESC to close.

---

## File Map

```
MyRPGEngine/
├── Program.cs     —  Entry point. Creates window, calls Run().
├── Game.cs        —  The game window. OnLoad / OnUpdateFrame / OnRenderFrame.
├── Shader.cs      —  Compiles GLSL shaders, sends data to the GPU.
└── Triangle.cs    —  Uploads geometry to GPU, issues draw calls.
```

---

## Pygame → OpenTK Cheatsheet

| Pygame | OpenTK / OpenGL |
|--------|----------------|
| `pygame.init()` | `new Game(...)` |
| `pygame.display.set_mode()` | `NativeWindowSettings { ClientSize = ... }` |
| `clock.tick(60)` / `dt` | `FrameEventArgs.Time` (in seconds) |
| `pygame.event.get()` | `KeyboardState`, `MouseState` in OnUpdateFrame |
| `screen.fill(color)` | `GL.ClearColor(...)` + `GL.Clear(...)` |
| `pygame.display.flip()` | `SwapBuffers()` |
| `pygame.draw.polygon(...)` | `GL.DrawArrays(...)` |
| `pygame.quit()` | `OnUnload()` |

---

## What's Next

Once you're comfortable deconstructing this, the progression is:

1. **Make the triangle move** — pass a `uniform float time` to the vertex shader and offset X position with `sin(time)`.
2. **Draw a colored quad** (two triangles) — introduces index buffers (EBOs).
3. **Load and display a texture** — use `StbImageSharp` NuGet package.
4. **Add a 3D camera** — introduce the model/view/projection matrix pipeline.
5. **Load a 3D model** — use `AssimpNet` to load OBJ/GLTF files.
6. **RPG systems** — after rendering is working: player controller, collision, entities, etc.

---

## Key OpenGL Concepts to Research

- **VAO / VBO** — how geometry lives on the GPU (Triangle.cs shows this)
- **GLSL shaders** — the mini GPU programs in Game.cs
- **Uniforms** — how C# sends data to the GPU (Shader.cs `SetMatrix4` etc.)
- **Model / View / Projection matrices** — the "camera math" for 3D
- **Depth buffer** — how OpenGL handles draw order in 3D (replaces Pygame's painter's algorithm)
