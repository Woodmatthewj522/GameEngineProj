

A 3D engine in C# with OpenTK
---

## File Map

```
MyRPGEngine/
├── Program.cs     —  Entry point. Creates window, calls Run().
├── Game.cs        —  The game window. OnLoad / OnUpdateFrame / OnRenderFrame.
├── Shader.cs      —  Compiles GLSL shaders, sends data to the GPU.
└── Triangle.cs    —  Uploads geometry to GPU, issues draw calls.
```

