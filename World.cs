using System;
using System.Collections.Generic;
using OpenTK.Mathematics;

namespace MyRPGEngine
{
    // =======================================================
    // RECT (WORLD SPACE)
    // =======================================================
    public struct Rect
    {
        public float X, Y, W, H;

        public Rect(float x, float y, float w, float h)
        {
            X = x; Y = y; W = w; H = h;
        }

        public float Right => X + W;
        public float Bottom => Y + H;

        public float CenterX => X + W * 0.5f;
        public float CenterY => Y + H * 0.5f;

        public bool Overlaps(Rect o)
        {
            return X < o.X + o.W &&
                   X + W > o.X &&
                   Y < o.Y + o.H &&
                   Y + H > o.Y;
        }
    }

    // =======================================================
    // TILE TYPES
    // =======================================================
    public enum TileType
    {
        Grass, Tree, Stone, House, Water, Path,
        Flower, Leaf, Carrot, Ore
    }

    // =======================================================
    // GAME LEVEL
    // =======================================================
    public enum GameLevel
    {
        World,
        Dungeon,
        BossRoom,
        Zone2
    }

    // =======================================================
    // TILE
    // =======================================================
    public class Tile
    {
        public TileType Type;
        public Rect Rect;
        public bool Active = true;
        public int Variant;
    }

    // =======================================================
    // NPC
    // =======================================================
    public class NpcData
    {
        public string Name = "";
        public float X, Y;
        public float W = 32, H = 32;

        private float _timer;
        private float _dir = 1f;

        public float IdleOffset;

        public void Update(float dt)
        {
            _timer += dt;

            if (_timer >= 2f)
            {
                _timer = 0f;
                _dir *= -1f;
            }

            float t = _timer / 2f;
            IdleOffset = 3f * MathF.Sin(t * MathF.PI) * _dir;
        }
    }

    // =======================================================
    // WORLD DATA
    // =======================================================
    public class WorldData
    {
        // Tiles
        public List<Tile> Tiles = new();
        public List<Tile> Stones = new();
        public List<Tile> Ores = new();
        public List<Tile> Flowers = new();

        // Collision
        public List<Rect> Colliders = new();

        // Structures
        public List<Rect> Houses = new();

        // Special
        public List<Rect> Water = new();
        public List<Rect> Paths = new();

        // NPCs
        public NpcData? Marcus;
        public NpcData? Gareth;

        // Portals
        public Rect? DungeonPortal;
        public Rect? Zone2Portal;
        public Rect? BossPortal;

        // Spawn
        public Vector2 SpawnPoint = new(400, 300);

        // ===================================================
        // MAIN FIX ⭐ (THIS REPLACES MapLoader.Collides)
        // ===================================================
        public bool IsBlocked(float x, float y, float w, float h, GameLevel level)
        {
            var r = new Rect(x, y, w, h);

            // universal collision (world + dungeon)
            foreach (var c in Colliders)
                if (r.Overlaps(c)) return true;

            foreach (var h2 in Houses)
                if (r.Overlaps(h2)) return true;

            // level-specific rules
            switch (level)
            {
                case GameLevel.Dungeon:
                case GameLevel.BossRoom:
                    foreach (var s in Stones)
                        if (s.Active && r.Overlaps(s.Rect)) return true;

                    foreach (var o in Ores)
                        if (o.Active && r.Overlaps(o.Rect)) return true;
                    break;

                case GameLevel.Zone2:
                    foreach (var w2 in Water)
                        if (r.Overlaps(w2)) return true;
                    break;
            }

            return false;
        }

        public void Clear()
        {
            Tiles.Clear();
            Stones.Clear();
            Ores.Clear();
            Flowers.Clear();

            Colliders.Clear();
            Houses.Clear();

            Water.Clear();
            Paths.Clear();

            Marcus = null;
            Gareth = null;

            DungeonPortal = null;
            Zone2Portal = null;
            BossPortal = null;
        }
    }

    // =======================================================
    // MAP LOADER
    // =======================================================
    public static class MapLoader
    {
        private const int TS = 32;
        private static readonly Random rng = new();

        public static WorldData LoadWorld(string file)
        {
            var world = new WorldData();

            if (!System.IO.File.Exists(file))
                return GenerateDefault(world);

            var lines = System.IO.File.ReadAllLines(file);

            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    float wx = x * TS;
                    float wy = y * TS;

                    Process(lines[y][x], wx, wy, world);
                }
            }

            return world;
        }

        private static void Process(char t, float x, float y, WorldData w)
        {
            switch (t)
            {
                case 'T':
                    w.Tiles.Add(new Tile { Type = TileType.Tree, Rect = new Rect(x, y, TS, TS) });
                    w.Colliders.Add(new Rect(x + 4, y + 4, TS - 8, TS - 8));
                    break;

                case 'S':
                    w.Stones.Add(new Tile { Type = TileType.Stone, Rect = new Rect(x, y, 16, 16) });
                    break;

                case 'O':
                    w.Ores.Add(new Tile { Type = TileType.Ore, Rect = new Rect(x, y, TS, TS) });
                    break;

                case 'H':
                    var h = new Rect(x, y, TS * 2, TS * 2);
                    w.Houses.Add(h);
                    w.Colliders.Add(h);
                    break;

                case 'W': w.Water.Add(new Rect(x, y, TS, TS)); break;
                case 'R': w.Paths.Add(new Rect(x, y, TS, TS)); break;

                case 'P': w.DungeonPortal = new Rect(x, y, 40, 40); break;
                case 'Z': w.Zone2Portal = new Rect(x, y, 40, 40); break;
                case 'B': w.BossPortal = new Rect(x, y, 40, 40); break;

                case '@': w.SpawnPoint = new Vector2(x, y); break;

                case 'N': w.Marcus = new NpcData { Name = "Marcus", X = x, Y = y }; break;
                case 'M': w.Gareth = new NpcData { Name = "Gareth", X = x, Y = y }; break;

                case 'F':
                    w.Flowers.Add(new Tile
                    {
                        Type = TileType.Flower,
                        Rect = new Rect(x, y, 16, 16),
                        Variant = rng.Next(0, 2)
                    });
                    break;
            }
        }

        // ===================================================
        // DEFAULT WORLD
        // ===================================================
        private static WorldData GenerateDefault(WorldData w)
        {
            for (int i = 0; i < 30; i++)
            {
                w.Tiles.Add(new Tile
                {
                    Type = TileType.Tree,
                    Rect = new Rect(rng.Next(0, 40) * TS, rng.Next(0, 40) * TS, TS, TS)
                });
            }

            w.SpawnPoint = new Vector2(400, 300);
            w.DungeonPortal = new Rect(200, 200, 40, 40);

            return w;
        }
    }
}