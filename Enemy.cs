namespace MyRPGEngine;

// -------------------------------------------------------
// Enemy types
// -------------------------------------------------------
public enum EnemyType { Orc, Goblin, Boss }

// -------------------------------------------------------
// Loot drop spawned in the world when enemy dies
// -------------------------------------------------------
public class LootDrop
{
    public Item Item;
    public float X, Y;
    public float BobOffset;
    private float _bobTimer;
    private float _lifetime;
    private float _age;

    public bool Expired => _age >= _lifetime;
    public float W => 30f;
    public float H => 30f;

    public LootDrop(float x, float y, Item item, float lifetimeMs = 10000f)
    {
        X = x; Y = y; Item = item; _lifetime = lifetimeMs;
    }

    public void Update(float dt)
    {
        _age += dt;
        _bobTimer += dt;
        BobOffset = 5f * MathF.Sin(_bobTimer / 200f);
    }

    public bool Overlaps(float px, float py, float pw, float ph)
        => X < px + pw && X + W > px && Y < py + ph && Y + H > py;
}

// -------------------------------------------------------
// Base Enemy
// -------------------------------------------------------
public class Enemy
{
    public EnemyType Type { get; protected set; }
    public float X { get; set; }
    public float Y { get; set; }
    public float W { get; protected set; } = Constants.PlayerSize * 4;
    public float H { get; protected set; } = Constants.PlayerSize * 4;
    public float Health { get; set; }
    public float MaxHealth { get; protected set; }
    public float Damage { get; protected set; }
    public float Speed { get; protected set; }
    public float XpReward { get; protected set; }
    public bool IsAlive => Health > 0f;
    public bool FacingRight { get; protected set; } = true;

    public float CenterX => X + W / 2f;
    public float CenterY => Y + H / 2f;

    // AI state
    protected enum AiState { Idle, Chasing, Attacking }
    protected AiState _state = AiState.Idle;

    // Timers
    protected float _attackCooldown;
    protected float _pathTimer;
    protected (float dx, float dy) _wanderDir = (1f, 0f);

    // Animation
    protected float _frameTimer;
    protected int _frameIndex;

    // Loot
    protected List<(string itemName, float chance, int minCount, int maxCount)> _lootTable = new();

    // -------------------------------------------------------
    public Enemy(float x, float y, EnemyType type = EnemyType.Orc)
    {
        X = x; Y = y; Type = type;
        switch (type)
        {
            case EnemyType.Orc:
                MaxHealth = 100f; Damage = 30f; Speed = Constants.EnemySpeed; XpReward = 10f;
                _lootTable.Add(("Coin", 0.5f, 1, 3));
                _lootTable.Add(("Potion", 0.15f, 1, 1));
                _lootTable.Add(("Ore", 0.25f, 1, 2));
                break;
            case EnemyType.Goblin:
                MaxHealth = 60f; Damage = 20f; Speed = Constants.EnemySpeed * 1.2f; XpReward = 6f;
                _lootTable.Add(("Coin", 0.6f, 1, 2));
                _lootTable.Add(("Flower", 0.3f, 1, 1));
                break;
            case EnemyType.Boss:
                MaxHealth = 300f; Damage = 40f; Speed = Constants.EnemySpeed * 0.8f; XpReward = 500f;
                _lootTable.Add(("Coin", 0.3f, 20, 30));
                _lootTable.Add(("Potion", 0.1f, 2, 4));
                _lootTable.Add(("Ore", 0.1f, 5, 8));
                break;
        }
        Health = MaxHealth;
    }

    // -------------------------------------------------------
    // Update (returns true if still alive)
    // -------------------------------------------------------
    public virtual void Update(float dt, float playerWX, float playerWY, WorldData world, GameLevel level)
    {
        if (!IsAlive) return;

        // Animate
        _frameTimer += dt;
        if (_frameTimer >= 200f) { _frameIndex = (_frameIndex + 1) % 4; _frameTimer = 0f; }

        // Attack cooldown
        if (_attackCooldown > 0f) _attackCooldown -= dt;

        float dx = playerWX - CenterX;
        float dy = playerWY - CenterY;
        float dist = MathF.Sqrt(dx * dx + dy * dy);

        // State machine
        if (dist <= Constants.EnemyAggroRange) _state = AiState.Chasing;
        else if (dist > Constants.EnemyAggroRange * 1.5f) _state = AiState.Idle;

        switch (_state)
        {
            case AiState.Chasing:
                ChasePlayer(dt, dx, dy, dist, world, level);
                break;
            case AiState.Idle:
                Wander(dt, world, level);
                break;
        }
    }

    protected void ChasePlayer(float dt, float dx, float dy, float dist, WorldData world, GameLevel level)
    {
        if (dist < Constants.EnemyAttackRange * 0.8f) return;
        if (dist <= 0f) return;

        float nx = dx / dist;
        float ny = dy / dist;
        FacingRight = nx > 0f;

        Move(nx * Speed * dt / 1000f, ny * Speed * dt / 1000f, world, level);
    }

    protected void Wander(float dt, WorldData world, GameLevel level)
    {
        _pathTimer += dt;
        if (_pathTimer >= 2000f)
        {
            var dirs = new (float, float)[] { (1, 0), (-1, 0), (0, 1), (0, -1), (0, 0) };
            _wanderDir = dirs[new Random().Next(dirs.Length)];
            _pathTimer = 0f;
        }
        if (_wanderDir == (0f, 0f)) return;
        Move(_wanderDir.dx * Speed * 0.5f * dt / 1000f,
             _wanderDir.dy * Speed * 0.5f * dt / 1000f, world, level);
    }

    protected void Move(float moveX, float moveY, WorldData world, GameLevel level)
    {
        // X axis
        X += moveX;
        if (MapLoader.Collides(X, Y, W, H, world, level)) X -= moveX;
        // Y axis
        Y += moveY;
        if (MapLoader.Collides(X, Y, W, H, world, level)) Y -= moveY;
    }

    // -------------------------------------------------------
    // Combat
    // -------------------------------------------------------
    public virtual bool TakeDamage(float amount)
    {
        Health -= amount;
        return Health <= 0f;
    }

    public bool TryAttackPlayer(Player player, Equipment eq, float dt)
    {
        float px = player.X, py = player.Y, pw = player.Size, ph = player.Size;
        // Overlap check using enemy rect
        bool touching = !(X > px + pw || X + W < px || Y > py + ph || Y + H < py);
        if (!touching || _attackCooldown > 0f) return false;

        _attackCooldown = Constants.EnemyAttackCooldownMs;
        player.TakeDamage(Damage, eq);
        return true;
    }

    // -------------------------------------------------------
    // Loot generation
    // -------------------------------------------------------
    public List<Item> DropLoot()
    {
        var drops = new List<Item>();
        var rng = new Random();
        foreach (var (name, chance, min, max) in _lootTable)
        {
            if (rng.NextDouble() < chance)
            {
                int count = rng.Next(min, max + 1);
                for (int i = 0; i < count; i++)
                {
                    var item = name switch
                    {
                        "Coin" => Items.Coin,
                        "Potion" => Items.Potion,
                        "Ore" => Items.Ore,
                        "Flower" => Items.Flower,
                        _ => Items.Coin,
                    };
                    drops.Add(item);
                }
            }
        }
        return drops;
    }

    // -------------------------------------------------------
    // Overlap
    // -------------------------------------------------------
    public bool Overlaps(float ox, float oy, float ow, float oh)
        => X < ox + ow && X + W > ox && Y < oy + oh && Y + H > oy;
}

// -------------------------------------------------------
// Boss — extends enemy with phases
// -------------------------------------------------------
public class Boss : Enemy
{
    public int Phase { get; private set; } = 1;
    public string BossName { get; } = "Ancient Guardian";

    private float _aggroRange = Constants.EnemyAggroRange * 2f;
    private float _attackRange = Constants.EnemyAttackRange * 1.5f;
    private bool _isChasing;

    public Boss(float x, float y) : base(x, y, EnemyType.Boss)
    {
        W = Constants.PlayerSize * 4;
        H = Constants.PlayerSize * 4;
    }

    public override void Update(float dt, float playerWX, float playerWY, WorldData world, GameLevel level)
    {
        if (!IsAlive) return;

        _frameTimer += dt;
        if (_frameTimer >= 200f) { _frameIndex = (_frameIndex + 1) % 4; _frameTimer = 0f; }
        if (_attackCooldown > 0f) _attackCooldown -= dt;

        // Phase transitions
        float hp = Health / MaxHealth;
        int newPhase = hp > 0.66f ? 1 : hp > 0.33f ? 2 : 3;
        if (newPhase != Phase)
        {
            Phase = newPhase;
            Speed = Constants.EnemySpeed * (0.8f + Phase * 0.2f);
        }

        float dx = playerWX - CenterX;
        float dy = playerWY - CenterY;
        float dist = MathF.Sqrt(dx * dx + dy * dy);

        // Aggro / deaggro
        if (!_isChasing && dist < _aggroRange) _isChasing = true;
        if (_isChasing && dist > _aggroRange * 1.5f) _isChasing = false;

        if (_isChasing && dist > _attackRange * 0.8f && dist > 0f)
        {
            float nx = dx / dist, ny = dy / dist;
            FacingRight = nx > 0f;
            Move(nx * Speed * dt / 1000f, ny * Speed * dt / 1000f, world, level);
        }
    }
}

// -------------------------------------------------------
// Enemy spawn point (respawning system)
// -------------------------------------------------------
public class EnemySpawnPoint
{
    public float X, Y;
    public EnemyType Type;
    public float RespawnMs;
    public Enemy? Current;
    private float _lastSpawnTime;

    public EnemySpawnPoint(float x, float y, EnemyType type, float respawnMs = 25000f)
    {
        X = x; Y = y; Type = type; RespawnMs = respawnMs;
    }

    public bool CanSpawn(float currentTimeMs)
    {
        if (Current != null && Current.IsAlive) return false;
        if (Current != null) Current = null;
        return currentTimeMs - _lastSpawnTime >= RespawnMs;
    }

    public Enemy? TrySpawn(float currentTimeMs, WorldData world, GameLevel level)
    {
        if (!CanSpawn(currentTimeMs)) return null;

        // Find a safe position
        var rng = new Random();
        for (int attempt = 0; attempt < 40; attempt++)
        {
            float ox = rng.Next(-80, 80);
            float oy = rng.Next(-80, 80);
            float tx = X + ox, ty = Y + oy;
            if (!MapLoader.Collides(tx, ty, Constants.PlayerSize, Constants.PlayerSize, world, level))
            {
                var enemy = Type == EnemyType.Boss
                    ? new Boss(tx, ty)
                    : new Enemy(tx, ty, Type);
                Current = enemy;
                _lastSpawnTime = currentTimeMs;
                return enemy;
            }
        }
        return null;
    }

    public void NotifyDeath(float currentTimeMs)
    {
        Current = null;
        _lastSpawnTime = currentTimeMs;
    }
}

// -------------------------------------------------------
// Spawner — reads dungeon map file for 'e'/'g'/'s' markers
// -------------------------------------------------------
public static class EnemySpawner
{
    public static List<EnemySpawnPoint> LoadSpawnPoints(string filename)
    {
        var points = new List<EnemySpawnPoint>();
        if (!File.Exists(filename)) return points;

        var lines = File.ReadAllLines(filename);
        for (int row = 0; row < lines.Length; row++)
        {
            for (int col = 0; col < lines[row].Length; col++)
            {
                float x = col * Constants.TileSize;
                float y = row * Constants.TileSize;
                switch (lines[row][col])
                {
                    case 'e': points.Add(new EnemySpawnPoint(x, y, EnemyType.Orc, 30000f)); break;
                    case 'g': points.Add(new EnemySpawnPoint(x, y, EnemyType.Goblin, 20000f)); break;
                    case 's': points.Add(new EnemySpawnPoint(x, y, EnemyType.Orc, 45000f)); break;
                }
            }
        }
        return points;
    }

    // Also load boss spawn
    public static (float x, float y)? FindBossSpawn(string filename)
    {
        if (!File.Exists(filename)) return null;
        var lines = File.ReadAllLines(filename);
        for (int row = 0; row < lines.Length; row++)
            for (int col = 0; col < lines[row].Length; col++)
                if (lines[row][col] == 'b')
                    return (col * Constants.TileSize, row * Constants.TileSize);
        return null;
    }
}