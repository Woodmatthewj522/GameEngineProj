using OpenTK.Mathematics;

namespace MyRPGEngine;

// =======================================================
// ENUMS
// =======================================================
public enum EnemyType { Orc, Goblin, Boss }

// =======================================================
// LOOT DROP
// =======================================================
public class LootDrop
{
    public Item Item;
    public float X, Y;
    public float Lifetime = 10f;
    public float Age;

    public bool Expired => Age >= Lifetime;

    public LootDrop(float x, float y, Item item)
    {
        X = x;
        Y = y;
        Item = item;
    }

    public void Update(float dt)
    {
        Age += dt;
    }
}

// =======================================================
// BASE ENEMY
// =======================================================
public class Enemy
{
    public EnemyType Type;

    public float X, Y;
    public float W = 32, H = 32;

    public float Health;
    public float MaxHealth;
    public float Damage;
    public float Speed;
    public float XpReward;

    public bool IsAlive => Health > 0;

    protected float attackCooldown;
    protected float wanderTimer;
    protected Vector2 wanderDir = Vector2.Zero;

    private static readonly Random rng = new();

    public Enemy(float x, float y, EnemyType type)
    {
        X = x;
        Y = y;
        Type = type;

        switch (type)
        {
            case EnemyType.Orc:
                MaxHealth = 100;
                Damage = 20;
                Speed = 120;
                XpReward = 10;
                break;

            case EnemyType.Goblin:
                MaxHealth = 60;
                Damage = 10;
                Speed = 160;
                XpReward = 6;
                break;

            case EnemyType.Boss:
                MaxHealth = 300;
                Damage = 35;
                Speed = 90;
                XpReward = 500;
                W = 64;
                H = 64;
                break;
        }

        Health = MaxHealth;
    }

    // =======================================================
    // UPDATE
    // =======================================================
    public virtual void Update(float dt, Vector2 playerPos, WorldData world, GameLevel level)
    {
        if (!IsAlive) return;

        attackCooldown -= dt;

        Vector2 center = GetCenter();
        Vector2 toPlayer = playerPos - center;
        float dist = toPlayer.Length;

        if (dist < 1f) return;

        if (dist < 250f)
        {
            // CHASE
            Vector2 dir = toPlayer.Normalized();
            Move(dir * Speed * dt, world, level);
        }
        else
        {
            // WANDER
            Wander(dt, world, level);
        }
    }

    // =======================================================
    // MOVEMENT (with collision hook)
    // =======================================================
    protected void Move(Vector2 delta, WorldData world, GameLevel level)
    {
        float nx = X + delta.X;
        if (!world.IsBlocked(nx, Y, W, H, level)) X = nx;

        float ny = Y + delta.Y;
        if (!world.IsBlocked(X, ny, W, H, level)) Y = ny;
    }

    // =======================================================
    // WANDER AI
    // =======================================================
    private void Wander(float dt, WorldData world, GameLevel level)
    {
        wanderTimer += dt;

        if (wanderTimer > 2f)
        {
            wanderTimer = 0f;
            wanderDir = new Vector2(
                rng.Next(-1, 2),
                rng.Next(-1, 2)
            );

            if (wanderDir.LengthSquared > 0)
                wanderDir = wanderDir.Normalized();
        }

        Move(wanderDir * Speed * 0.4f * dt, world, level);
    }

    // =======================================================
    // DAMAGE
    // =======================================================
    public virtual void TakeDamage(float dmg)
    {
        Health -= dmg;
    }

    // =======================================================
    // HELPERS
    // =======================================================
    public Vector2 GetCenter() => new(X + W / 2f, Y + H / 2f);

    public bool Overlaps(float px, float py, float pw, float ph)
        => X < px + pw && X + W > px && Y < py + ph && Y + H > py;
}

// =======================================================
// BOSS
// =======================================================
public class Boss : Enemy
{
    private float phase = 1;

    public Boss(float x, float y)
        : base(x, y, EnemyType.Boss)
    {
    }

    public override void Update(float dt, Vector2 playerPos, WorldData world, GameLevel level)
    {
        base.Update(dt, playerPos, world, level);

        float hpRatio = Health / MaxHealth;

        phase = hpRatio switch
        {
            > 0.66f => 1,
            > 0.33f => 2,
            _ => 3
        };

        Speed = 90 + phase * 25;
    }
}

// =======================================================
// SPAWN POINT
// =======================================================
public class EnemySpawnPoint
{
    public float X, Y;
    public EnemyType Type;
    public Enemy? Active;

    private float cooldown;
    private static readonly Random rng = new();

    public EnemySpawnPoint(float x, float y, EnemyType type)
    {
        X = x;
        Y = y;
        Type = type;
    }

    public Enemy? TrySpawn(float dt, WorldData world, GameLevel level)
    {
        cooldown -= dt;

        if (Active != null && Active.IsAlive)
            return null;

        if (cooldown > 0)
            return null;

        cooldown = 5f;

        for (int i = 0; i < 10; i++)
        {
            float ox = rng.Next(-40, 40);
            float oy = rng.Next(-40, 40);

            float nx = X + ox;
            float ny = Y + oy;

            if (!world.IsBlocked(nx, ny, 32, 32, level))
            {
                Active = Type == EnemyType.Boss
                    ? new Boss(nx, ny)
                    : new Enemy(nx, ny, Type);

                return Active;
            }
        }

        return null;
    }
}