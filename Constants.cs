namespace MyRPGEngine;

public static class Constants
{
    // Window
    public const int WindowWidth = 800;
    public const int WindowHeight = 600;
    public const string WindowTitle = "RPG - OpenTK";
    public const int TargetFps = 60;

    // World / Tiles
    public const int TileSize = 50;
    public const float PlayerSize = 40f;
    public const float PlayerSpeed = 200f;        // pixels per second (not per frame)

    // Camera margins (dead zone before camera scrolls)
    public const int CameraMarginX = WindowWidth / 4;
    public const int CameraMarginY = WindowHeight / 4;

    // Combat
    public const float CombatRange = 80f;
    public const float CombatCooldownMs = 2000f;
    public const float EnemySpeed = 100f;
    public const float EnemyAggroRange = 150f;
    public const float EnemyAttackRange = 60f;
    public const float EnemyAttackCooldownMs = 1500f;
    public const int MaxEnemies = 8;

    // Player base stats
    public const float PlayerMaxHealth = 100f;
    public const float PlayerBaseDamage = 15f;
    public const float PlayerBaseDefense = 0f;
    public const float HealthRegenRate = 0.5f;     // HP per second
    public const float HealthRegenDelayMs = 5000f; // ms after damage before regen
    public const float InvulnerabilityDurationMs = 1000f;

    // Inventory
    public const int InventoryRows = 4;
    public const int InventoryCols = 4;
    public const int InventorySlotSize = 40;
    public const int InventoryGap = 5;

    // Crafting
    public const float CraftingTimeMs = 3000f;

    // Actions
    public const float ChoppingDurationMs = 3000f;
    public const float MiningDurationMs = 2000f;
    public const float RespawnTimeMs = 120000f;

    // UI
    public const int IconSize = 30;

    // Colors (R, G, B, A as floats 0-1) — used by Renderer
    public static readonly float[] ColorGrass = { 0.13f, 0.55f, 0.13f, 1f };
    public static readonly float[] ColorTree = { 0.40f, 0.26f, 0.13f, 1f };
    public static readonly float[] ColorStone = { 0.59f, 0.59f, 0.59f, 1f };
    public static readonly float[] ColorWater = { 0.20f, 0.40f, 0.80f, 1f };
    public static readonly float[] ColorPath = { 0.55f, 0.35f, 0.17f, 1f };
    public static readonly float[] ColorPlayer = { 0.00f, 0.40f, 0.80f, 1f };
    public static readonly float[] ColorEnemy = { 0.70f, 0.24f, 0.24f, 1f };
    public static readonly float[] ColorBoss = { 0.80f, 0.00f, 0.00f, 1f };
    public static readonly float[] ColorPortal = { 0.50f, 0.00f, 0.80f, 1f };
    public static readonly float[] ColorNpc = { 1.00f, 1.00f, 0.00f, 1f };
    public static readonly float[] ColorHouse = { 0.55f, 0.27f, 0.08f, 1f };
    public static readonly float[] ColorHealthFull = { 0.00f, 0.55f, 0.00f, 1f };
    public static readonly float[] ColorHealthLow = { 0.55f, 0.00f, 0.00f, 1f };
    public static readonly float[] ColorXpBar = { 0.00f, 0.00f, 0.60f, 1f };
    public static readonly float[] ColorUiPanel = { 0.40f, 0.26f, 0.08f, 1f };
    public static readonly float[] ColorUiHeader = { 0.20f, 0.13f, 0.06f, 1f };
    public static readonly float[] ColorUiBorder = { 1.00f, 1.00f, 1.00f, 1f };
    public static readonly float[] ColorUiSlot = { 0.27f, 0.27f, 0.27f, 1f };
    public static readonly float[] ColorButton = { 0.24f, 0.24f, 0.27f, 1f };
    public static readonly float[] ColorButtonHover = { 0.27f, 0.27f, 0.39f, 1f };
    public static readonly float[] ColorDungeonWall = { 0.25f, 0.25f, 0.25f, 1f };
    public static readonly float[] ColorDungeonFloor = { 0.13f, 0.13f, 0.13f, 1f };
    public static readonly float[] ColorOre = { 0.55f, 0.27f, 0.08f, 1f };
    public static readonly float[] ColorCrystal = { 0.00f, 1.00f, 1.00f, 1f };
    public static readonly float[] ColorPotion = { 0.59f, 0.00f, 0.59f, 1f };
    public static readonly float[] ColorCoin = { 1.00f, 0.84f, 0.00f, 1f };
    public static readonly float[] ColorSword = { 0.75f, 0.75f, 0.75f, 1f };
    public static readonly float[] ColorAxe = { 0.55f, 0.27f, 0.08f, 1f };
    public static readonly float[] ColorOverlay = { 0.00f, 0.00f, 0.00f, 0.70f };
    public static readonly float[] ColorGameOver = { 1.00f, 0.00f, 0.00f, 1f };
    public static readonly float[] ColorGold = { 1.00f, 0.84f, 0.00f, 1f };
    public static readonly float[] ColorWhite = { 1.00f, 1.00f, 1.00f, 1f };
    public static readonly float[] ColorBlack = { 0.00f, 0.00f, 0.00f, 1f };
    public static readonly float[] ColorRed = { 1.00f, 0.00f, 0.00f, 1f };
    public static readonly float[] ColorGreen = { 0.00f, 1.00f, 0.00f, 1f };
    public static readonly float[] ColorDarkGray = { 0.16f, 0.16f, 0.16f, 1f };
    public static readonly float[] ColorLightGray = { 0.75f, 0.75f, 0.75f, 1f };
}