namespace MyRPGEngine
{
    public enum PlayerDirection { Down, Up, Left, Right }
    public enum PlayerAction { Idle, Walking, Chopping, Mining, Attacking }

    public class Player
    {
        // -------------------------------------------------------
        // Position (world space)
        // -------------------------------------------------------
        public float X { get; set; }
        public float Y { get; set; }
        public float Size { get; set; } = Constants.PlayerSize;

        public float CenterX => X + Size / 2f;
        public float CenterY => Y + Size / 2f;
        public float Right => X + Size;
        public float Bottom => Y + Size;

        // -------------------------------------------------------
        // Stats
        // -------------------------------------------------------
        public int Level { get; private set; } = 1;
        public float Experience { get; private set; } = 0f;
        public float ExperienceToNext { get; private set; } = 100f;

        public float MaxHealth { get; private set; } = Constants.PlayerMaxHealth;
        public float Health { get; set; }
        public float BaseDamage { get; private set; } = Constants.PlayerBaseDamage;
        public float BaseDefense { get; private set; } = Constants.PlayerBaseDefense;
        public float Speed { get; set; } = Constants.PlayerSpeed;

        // -------------------------------------------------------
        // Combat state
        // -------------------------------------------------------
        public bool IsInvulnerable { get; private set; }
        private float _invulTimer;
        private float _lastDamageTimer; // ms since last damage (for regen)
        public bool OutOfCombat => _lastDamageTimer >= Constants.HealthRegenDelayMs;

        private float _attackCooldownTimer; // counts down to 0
        public bool CanAttack => _attackCooldownTimer <= 0f;

        // -------------------------------------------------------
        // Action / animation state
        // -------------------------------------------------------
        public PlayerDirection Direction { get; set; } = PlayerDirection.Down;
        public PlayerAction Action { get; set; } = PlayerAction.Idle;

        // Chopping / mining
        public bool IsChopping { get; set; }
        public bool IsMining { get; set; }
        public float ActionTimer { get; set; }  // ms elapsed in current action

        // Attack
        public bool IsAttacking { get; set; }
        public float AttackTimer { get; set; }

        // -------------------------------------------------------
        // Status effects
        // -------------------------------------------------------
        private float _speedBoostTimer;    // ms remaining
        private float _speedBoostAmount;

        // -------------------------------------------------------
        // Events
        // -------------------------------------------------------
        public event Action? OnDeath;
        public event Action<int>? OnLevelUp;    // passes new level

        // -------------------------------------------------------
        // Constructor
        // -------------------------------------------------------
        public Player()
        {
            Health = MaxHealth;
        }

        // -------------------------------------------------------
        // Update (call each frame with dt in ms)
        // -------------------------------------------------------
        public void Update(float dt)
        {
            // Attack cooldown
            if (_attackCooldownTimer > 0f)
                _attackCooldownTimer -= dt;

            // Invulnerability
            if (IsInvulnerable)
            {
                _invulTimer -= dt;
                if (_invulTimer <= 0f) IsInvulnerable = false;
            }

            // Damage timer (for regen)
            _lastDamageTimer += dt;

            // Health regeneration (out of combat)
            if (OutOfCombat && Health < MaxHealth)
            {
                float regenAmount = (Constants.HealthRegenRate * dt) / 1000f;
                Health = MathF.Min(MaxHealth, Health + regenAmount);
            }

            // Speed boost
            if (_speedBoostTimer > 0f)
            {
                _speedBoostTimer -= dt;
                if (_speedBoostTimer <= 0f)
                {
                    Speed -= _speedBoostAmount;
                    _speedBoostAmount = 0f;
                }
            }

            // Attack animation timer
            if (IsAttacking)
            {
                AttackTimer += dt;
                if (AttackTimer >= 400f)
                {
                    IsAttacking = false;
                    AttackTimer = 0f;
                    Action = PlayerAction.Idle;
                }
            }
        }

        // -------------------------------------------------------
        // Combat
        // -------------------------------------------------------
        public bool TakeDamage(float amount, Equipment equipment)
        {
            if (IsInvulnerable) return false;

            float defense = BaseDefense + equipment.TotalDefense;
            float reduction = defense / (defense + 100f);
            float final = MathF.Max(1f, amount * (1f - reduction));

            Health -= final;
            _lastDamageTimer = 0f;

            IsInvulnerable = true;
            _invulTimer = Constants.InvulnerabilityDurationMs;

            if (Health <= 0f)
            {
                Health = 0f;
                OnDeath?.Invoke();
                return true;
            }
            return false;
        }

        public void Heal(float amount)
        {
            Health = MathF.Min(MaxHealth, Health + amount);
        }

        public bool TryAttack()
        {
            if (!CanAttack) return false;
            _attackCooldownTimer = Constants.CombatCooldownMs;
            IsAttacking = true;
            AttackTimer = 0f;
            Action = PlayerAction.Attacking;
            return true;
        }

        public float GetTotalDamage(Equipment eq)
            => BaseDamage + eq.TotalDamage;

        // -------------------------------------------------------
        // Leveling
        // -------------------------------------------------------
        public void GainExperience(float amount)
        {
            Experience += amount;
            while (Experience >= ExperienceToNext)
            {
                Experience -= ExperienceToNext;
                LevelUp();
            }
        }

        private void LevelUp()
        {
            Level++;
            ExperienceToNext *= 1.25f;

            float hpBonus = 10f + Level * 5f;
            float dmgBonus = 2f + Level / 2f;
            float defBonus = 1f + Level / 3f;

            MaxHealth += hpBonus;
            Health = MaxHealth;
            BaseDamage += dmgBonus;
            BaseDefense += defBonus;

            OnLevelUp?.Invoke(Level);
        }

        // -------------------------------------------------------
        // Status effects
        // -------------------------------------------------------
        public void ApplySpeedBoost(float extraSpeed, float durationMs)
        {
            if (_speedBoostTimer > 0f) return; // already boosted
            _speedBoostAmount = extraSpeed;
            _speedBoostTimer = durationMs;
            Speed += extraSpeed;
        }

        // -------------------------------------------------------
        // Rect helpers (for collision)
        // -------------------------------------------------------
        public bool Overlaps(float wx, float wy, float ww, float wh)
        {
            return X < wx + ww && X + Size > wx &&
                   Y < wy + wh && Y + Size > wy;
        }

        /// <summary>
        /// Returns the axis-aligned attack box in world space
        /// (inflated around the player based on facing direction).
        /// </summary>
        public (float ax, float ay, float aw, float ah) GetAttackBox(float range)
        {
            float ax = X, ay = Y, aw = Size, ah = Size;
            switch (Direction)
            {
                case PlayerDirection.Right: ax = Right; aw = range; break;
                case PlayerDirection.Left: ax = X - range; aw = range; break;
                case PlayerDirection.Down: ay = Bottom; ah = range; break;
                case PlayerDirection.Up: ay = Y - range; ah = range; break;
            }
            return (ax, ay, aw, ah);
        }

        // -------------------------------------------------------
        // Reset (new game)
        // -------------------------------------------------------
        public void Reset(float spawnX, float spawnY)
        {
            X = spawnX; Y = spawnY;
            Level = 1;
            Experience = 0f;
            ExperienceToNext = 100f;
            MaxHealth = Constants.PlayerMaxHealth;
            Health = MaxHealth;
            BaseDamage = Constants.PlayerBaseDamage;
            BaseDefense = Constants.PlayerBaseDefense;
            Speed = Constants.PlayerSpeed;
            IsInvulnerable = false;
            IsAttacking = IsChopping = IsMining = false;
            ActionTimer = AttackTimer = 0f;
            _attackCooldownTimer = 0f;
            _lastDamageTimer = Constants.HealthRegenDelayMs; // start out of combat
        }
    }
}