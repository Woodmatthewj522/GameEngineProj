namespace MyRPGEngine
{
    // -------------------------------------------------------
    // Simple axis-aligned rect (world space)
    // -------------------------------------------------------
    public struct Rect
    {
        public float X, Y, W, H;
        public Rect(float x, float y, float w, float h) { X = x; Y = y; W = w; H = h; }

        public float Right => X + W;
        public float Bottom => Y + H;
        public float CenterX => X + W / 2f;
        public float CenterY => Y + H / 2f;

        public bool Overlaps(Rect o)
            => X < o.X + o.W && X + W > o.X &&
               Y < o.Y + o.H && Y + H > o.Y;

        public bool Overlaps(float ox, float oy, float ow, float oh)
            => X < ox + ow && X + W > ox && Y < oy + oh && Y + H > oy;

        public Rect Inflate(float amount)
            => new(X - amount, Y - amount, W + amount * 2, H + amount * 2);
    }

    // -------------------------------------------------------
    // Tile types for the world map
    // -------------------------------------------------------
    public enum TileType
    {
        Grass, Tree, Stone, House, Portal, Water, Path, Path2,
        Flower, Leaf, Carrot, Ore, DungeonWall, DungeonFloor,
        BossPortal, Zone2Portal, Crystal
    }

    // -------------------------------------------------------
    // Game levels / zones
    // -------------------------------------------------------
    public enum GameLevel { World, House, Dungeon, BossRoom, Zone2 }

    // -------------------------------------------------------
    // Simple tile data
    // -------------------------------------------------------
    public class Tile
    {
        public TileType Type;
        public Rect Rect;
        public int Variant;     // e.g. flower variant 0/1
        public bool Active = true; // false = chopped/mined
    }

    // -------------------------------------------------------
    // NPC data
    // -------------------------------------------------------
    public class NpcData
    {
        public string Name = "";
        public float X, Y;
        public float W = Constants.PlayerSize * 4;
        public float H = Constants.PlayerSize * 4;
        public float IdleOffset;      // current bob offset (y)
        private float _idleTimer;
        private float _idleDir = 1f;

        public void Update(float dt)
        {
            _idleTimer += dt;
            if (_idleTimer >= 2000f) { _idleDir *= -1f; _idleTimer = 0f; }
            float t = _idleTimer / 2000f;
            IdleOffset = 3f * MathF.Sin(t * MathF.PI) * _idleDir;
        }
    }

    // -------------------------------------------------------
    // World data container
    // -------------------------------------------------------
    public class WorldData
    {
        public List<Tile> Tiles = new();
        public List<Rect> Colliders = new();   // solid collidable rects
        public List<Rect> Houses = new();
        public List<Tile> Flowers = new();
        public List<Tile> Leaves = new();
        public List<Tile> Carrots = new();
        public List<Tile> Stones = new();
        public List<Tile> Ores = new();
        public List<Tile> Crystals = new();
        public List<Rect> WaterTiles = new();
        public List<Rect> PathTiles = new();
        public List<Rect> Path2Tiles = new();
        public NpcData? Marcus;
        public NpcData? Gareth;
        public Rect? DungeonPortal;
        public Rect? Zone2Portal;
        public Rect? BossPortal;    // boss door in dungeon
        public Rect? DungeonExit;
        public Rect? Zone2ReturnPortal;
        public (float x, float y) SpawnPoint = (400, 300);

        // Dungeon walls list (separate from tree_rects in pygame)
        public List<Rect> DungeonWalls = new();

        public void Clear()
        {
            Tiles.Clear(); Colliders.Clear(); Houses.Clear();
            Flowers.Clear(); Leaves.Clear(); Carrots.Clear();
            Stones.Clear(); Ores.Clear(); Crystals.Clear();
            WaterTiles.Clear(); PathTiles.Clear(); Path2Tiles.Clear();
            DungeonWalls.Clear();
            Marcus = null; Gareth = null;
            DungeonPortal = null; Zone2Portal = null;
            BossPortal = null; DungeonExit = null;
            Zone2ReturnPortal = null;
        }
    }

    // -------------------------------------------------------
    // Map loader — reads .txt files in the same format as the
    // pygame version (G=grass, T=tree, S=stone, H=house …)
    // -------------------------------------------------------
    public static class MapLoader
    {
        private const int TS = Constants.TileSize;

        public static WorldData LoadWorld(string filename)
        {
            var data = new WorldData();
            if (!File.Exists(filename))
            {
                GenerateDefault(data);
                return data;
            }

            var lines = File.ReadAllLines(filename);
            for (int row = 0; row < lines.Length; row++)
            {
                string line = lines[row];
                int col = 0;
                int charIdx = 0;

                while (charIdx < line.Length)
                {
                    // Handle 2-char tokens (P2 = zone2 portal)
                    string token;
                    if (charIdx + 1 < line.Length && line.Substring(charIdx, 2) == "P2")
                    {
                        token = "P2"; charIdx += 2;
                    }
                    else
                    {
                        token = line[charIdx].ToString(); charIdx++;
                    }

                    float x = col * TS, y = row * TS;
                    col++;

                    ProcessToken(token, x, y, data);
                }
            }

            return data;
        }

        public static WorldData LoadDungeon(string filename)
        {
            var data = new WorldData();
            if (!File.Exists(filename))
                return data;

            var lines = File.ReadAllLines(filename);
            for (int row = 0; row < lines.Length; row++)
            {
                string line = lines[row];
                for (int col = 0; col < line.Length; col++)
                {
                    float x = col * TS, y = row * TS;
                    switch (line[col])
                    {
                        case '@': data.SpawnPoint = (x, y); break;
                        case '#': AddWall(data, x, y); break;
                        case 'O': AddOre(data, x, y); break;
                        case 'E': data.DungeonExit = new Rect(x, y, TS * 2, TS * 2); break;
                        case 'B': data.BossPortal = new Rect(x, y, TS * 2, TS * 2); break;
                        // enemy spawn markers handled separately by EnemySpawner
                        case 'e': case 'g': case 's': break;
                    }
                }
            }
            return data;
        }

        public static WorldData LoadBossRoom(string filename)
        {
            var data = new WorldData();
            if (!File.Exists(filename)) return data;

            var lines = File.ReadAllLines(filename);
            for (int row = 0; row < lines.Length; row++)
            {
                string line = lines[row];
                for (int col = 0; col < line.Length; col++)
                {
                    float x = col * TS, y = row * TS;
                    switch (line[col])
                    {
                        case 'S': data.SpawnPoint = (x, y); break;
                        case '#': AddWall(data, x, y); break;
                        case 'O': AddOre(data, x, y); break;
                        case 'P': data.DungeonExit = new Rect(x, y, TS, TS); break;
                        case 'b': /* boss spawn — handled by EnemySpawner */ break;
                    }
                }
            }
            return data;
        }

        // -------------------------------------------------------
        // Collision check helpers
        // -------------------------------------------------------

        /// <summary>
        /// True if the given rect (world space) collides with any solid
        /// collidable in the world for the current level.
        /// </summary>
        public static bool Collides(float px, float py, float pw, float ph, WorldData world, GameLevel level)
        {
            var pr = new Rect(px, py, pw, ph);

            if (level == GameLevel.Dungeon || level == GameLevel.BossRoom)
            {
                foreach (var w in world.DungeonWalls)
                    if (pr.Overlaps(w)) return true;
                foreach (var s in world.Ores)
                    if (s.Active && pr.Overlaps(s.Rect)) return true;
                return false;
            }

            if (level == GameLevel.Zone2)
            {
                foreach (var c in world.Colliders)
                    if (pr.Overlaps(c)) return true;
                foreach (var s in world.Stones)
                    if (s.Active && pr.Overlaps(s.Rect)) return true;
                foreach (var cr in world.Crystals)
                    if (cr.Active && pr.Overlaps(cr.Rect)) return true;
                // Water blocks movement
                foreach (var w in world.WaterTiles)
                    if (pr.Overlaps(w)) return true;
                return false;
            }

            // World / House
            foreach (var c in world.Colliders)
                if (pr.Overlaps(c)) return true;
            foreach (var s in world.Stones)
                if (s.Active && pr.Overlaps(s.Rect)) return true;
            return false;
        }

        // -------------------------------------------------------
        // Procedural default world
        // -------------------------------------------------------
        private static void GenerateDefault(WorldData data)
        {
            // Border trees (40x40 tile grid)
            for (int x = 0; x < 40; x++)
            {
                AddTree(data, x * TS, 0);
                AddTree(data, x * TS, 39 * TS);
            }
            for (int y = 1; y < 39; y++)
            {
                AddTree(data, 0, y * TS);
                AddTree(data, 39 * TS, y * TS);
            }

            var rng = new Random(42);
            for (int i = 0; i < 20; i++)
                AddTree(data, rng.Next(3, 36) * TS, rng.Next(3, 36) * TS);
            for (int i = 0; i < 15; i++)
                AddStone(data, rng.Next(3, 37) * TS, rng.Next(3, 37) * TS);
            for (int i = 0; i < 10; i++)
                data.Flowers.Add(new Tile
                {
                    Type = TileType.Flower,
                    Rect = new Rect(rng.Next(2, 37) * TS + 10, rng.Next(2, 37) * TS + 10, 30, 30),
                    Variant = rng.Next(0, 2)
                });

            data.Houses.Add(new Rect(10 * TS, 10 * TS, TS * 2, TS * 2));
            data.Houses.Add(new Rect(30 * TS, 15 * TS, TS * 2, TS * 2));
            foreach (var h in data.Houses) data.Colliders.Add(h);

            data.Marcus = new NpcData { Name = "Marcus", X = 15 * TS, Y = 20 * TS };
            data.Gareth = new NpcData { Name = "Gareth", X = 25 * TS, Y = 25 * TS };
            data.DungeonPortal = new Rect(20 * TS, 30 * TS, 50, 50);
            data.Zone2Portal = new Rect(5 * TS, 5 * TS, 50, 50);
            data.SpawnPoint = (20 * TS, 20 * TS);
        }

        // -------------------------------------------------------
        // Private helpers
        // -------------------------------------------------------
        private static void ProcessToken(string token, float x, float y, WorldData data)
        {
            switch (token)
            {
                case "T": AddTree(data, x, y); break;
                case "S": AddStone(data, x, y); break;
                case "H": AddHouse(data, x, y); break;
                case "P": data.DungeonPortal = new Rect(x, y, 50, 50); break;
                case "P2": data.Zone2Portal = new Rect(x, y, 50, 50); break;
                case "B": data.BossPortal = new Rect(x, y, 50, 50); break;
                case "N":
                    data.Marcus = new NpcData { Name = "Marcus", X = x, Y = y }; break;
                case "M":
                    data.Gareth = new NpcData { Name = "Gareth", X = x, Y = y }; break;
                case "F":
                    data.Flowers.Add(new Tile
                    {
                        Type = TileType.Flower,
                        Rect = new Rect(x + 10, y + 10, 30, 30),
                        Variant = new Random().Next(0, 2)
                    });
                    break;
                case "L":
                    data.Leaves.Add(new Tile
                    {
                        Type = TileType.Leaf,
                        Rect = new Rect(x + 10, y + 10, 25, 25)
                    }); break;
                case "C":
                    data.Carrots.Add(new Tile
                    {
                        Type = TileType.Carrot,
                        Rect = new Rect(x + 10, y + 10, 30, 30)
                    }); break;
                case "W":
                    data.WaterTiles.Add(new Rect(x, y, TS, TS)); break;
                case "R":
                    data.PathTiles.Add(new Rect(x, y, TS, TS)); break;
                case "U":
                    data.Path2Tiles.Add(new Rect(x, y, TS, TS)); break;
                case "@":
                    data.SpawnPoint = (x, y); break;
            }
        }

        private static void AddTree(WorldData d, float x, float y)
        {
            var r = new Rect(x + 5, y + 5, TS - 10, TS - 10);
            d.Tiles.Add(new Tile { Type = TileType.Tree, Rect = new Rect(x, y, TS, TS) });
            d.Colliders.Add(r);
        }

        private static void AddStone(WorldData d, float x, float y)
        {
            float off = (TS - TS / 2f) / 2f;
            var r = new Rect(x + off, y + off, TS / 2f, TS / 2f);
            d.Stones.Add(new Tile { Type = TileType.Stone, Rect = r });
        }

        private static void AddOre(WorldData d, float x, float y)
            => d.Ores.Add(new Tile { Type = TileType.Ore, Rect = new Rect(x, y, TS, TS) });

        private static void AddWall(WorldData d, float x, float y)
        {
            d.DungeonWalls.Add(new Rect(x, y, TS, TS));
        }

        private static void AddHouse(WorldData d, float x, float y)
        {
            var r = new Rect(x, y, TS * 2, TS * 2);
            d.Houses.Add(r);
            d.Colliders.Add(r);
        }
    }
}