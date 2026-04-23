namespace MyRPGEngine
{
    // -------------------------------------------------------
    // Item categories
    // -------------------------------------------------------
    public enum ItemCategory
    {
        None,
        Weapon,
        Helmet,
        Armor,
        Boots,
        Ring,
        Amulet,
        Shield,
        Consumable,
        Resource,
    }

    // -------------------------------------------------------
    // Item definition
    // -------------------------------------------------------
    public class Item
    {
        public string Name { get; }
        public ItemCategory Category { get; }
        public float Damage { get; }
        public float Defense { get; }
        public int Count { get; set; }
        public float[] Color { get; }   // display color for rect rendering

        public Item(string name,
                    ItemCategory category = ItemCategory.None,
                    float damage = 0f,
                    float defense = 0f,
                    int count = 1,
                    float[]? color = null)
        {
            Name = name;
            Category = category;
            Damage = damage;
            Defense = defense;
            Count = count;
            Color = color ?? Constants.ColorWhite;
        }

        /// <summary>Deep copy with new count.</summary>
        public Item Clone(int count = 1)
            => new(Name, Category, Damage, Defense, count, Color);
    }

    // -------------------------------------------------------
    // Item definitions (static catalog)
    // -------------------------------------------------------
    public static class Items
    {
        public static Item Log => new("Log", ItemCategory.Resource, color: Constants.ColorTree);
        public static Item Stone => new("Stone", ItemCategory.Resource, color: Constants.ColorStone);
        public static Item Ore => new("Ore", ItemCategory.Resource, color: Constants.ColorOre);
        public static Item Flower => new("Flower", ItemCategory.Resource, color: new float[] { 1f, 0.5f, 0.8f, 1f });
        public static Item Carrot => new("Carrot", ItemCategory.Resource, color: new float[] { 1f, 0.55f, 0f, 1f });
        public static Item Crystal => new("Crystal", ItemCategory.Resource, color: Constants.ColorCrystal);
        public static Item Coin => new("Coin", ItemCategory.Resource, color: Constants.ColorCoin);
        public static Item Potion => new("Potion", ItemCategory.Consumable, color: Constants.ColorPotion);
        public static Item SpeedPotion => new("Speed Potion", ItemCategory.Consumable,
                                              color: new float[] { 0f, 0f, 1f, 1f });
        public static Item Axe => new("Axe", ItemCategory.Weapon, damage: 20f, color: Constants.ColorAxe);
        public static Item Pickaxe => new("Pickaxe", ItemCategory.Weapon, damage: 15f, color: Constants.ColorStone);
        public static Item Sword => new("Sword", ItemCategory.Weapon, damage: 30f, color: Constants.ColorSword);
        public static Item Helmet => new("Helmet", ItemCategory.Helmet, defense: 5f, color: Constants.ColorStone);
        public static Item ChestArmor => new("Chest Armor", ItemCategory.Armor, defense: 10f, color: Constants.ColorStone);
        public static Item Boots => new("Boots", ItemCategory.Boots, defense: 5f, color: Constants.ColorTree);
    }

    // -------------------------------------------------------
    // Equipment slots
    // -------------------------------------------------------
    public class Equipment
    {
        public Item? Weapon { get; set; }
        public Item? Helmet { get; set; }
        public Item? Armor { get; set; }
        public Item? Boots { get; set; }
        public Item? Ring1 { get; set; }
        public Item? Ring2 { get; set; }
        public Item? Amulet { get; set; }
        public Item? Shield { get; set; }

        public float TotalDamage => (Weapon?.Damage ?? 0f);
        public float TotalDefense => (Helmet?.Defense ?? 0f)
                                   + (Armor?.Defense ?? 0f)
                                   + (Boots?.Defense ?? 0f)
                                   + (Shield?.Defense ?? 0f)
                                   + (Ring1?.Defense ?? 0f)
                                   + (Ring2?.Defense ?? 0f)
                                   + (Amulet?.Defense ?? 0f);

        public void Clear()
        {
            Weapon = Helmet = Armor = Boots = Ring1 = Ring2 = Amulet = Shield = null;
        }

        /// <summary>Try to equip item. Returns old item if slot was occupied.</summary>
        public Item? Equip(Item item)
        {
            Item? old = null;
            switch (item.Category)
            {
                case ItemCategory.Weapon:
                    old = Weapon; Weapon = item; break;
                case ItemCategory.Helmet:
                    old = Helmet; Helmet = item; break;
                case ItemCategory.Armor:
                    old = Armor; Armor = item; break;
                case ItemCategory.Boots:
                    old = Boots; Boots = item; break;
                case ItemCategory.Ring:
                    if (Ring1 == null) { Ring1 = item; }
                    else if (Ring2 == null) { Ring2 = item; }
                    else { old = Ring1; Ring1 = item; }
                    break;
                case ItemCategory.Amulet:
                    old = Amulet; Amulet = item; break;
                case ItemCategory.Shield:
                    old = Shield; Shield = item; break;
                default:
                    return item; // not equippable
            }
            return old;
        }

        /// <summary>Unequip from slot by name, returns the item.</summary>
        public Item? Unequip(string slotName)
        {
            Item? removed = null;
            switch (slotName)
            {
                case "weapon": removed = Weapon; Weapon = null; break;
                case "helmet": removed = Helmet; Helmet = null; break;
                case "armor": removed = Armor; Armor = null; break;
                case "boots": removed = Boots; Boots = null; break;
                case "ring1": removed = Ring1; Ring1 = null; break;
                case "ring2": removed = Ring2; Ring2 = null; break;
                case "amulet": removed = Amulet; Amulet = null; break;
                case "shield": removed = Shield; Shield = null; break;
            }
            return removed;
        }
    }

    // -------------------------------------------------------
    // Inventory grid (4x4)
    // -------------------------------------------------------
    public class Inventory
    {
        public const int Rows = Constants.InventoryRows;
        public const int Cols = Constants.InventoryCols;
        private readonly Item?[,] _slots = new Item?[Rows, Cols];

        public Item? this[int row, int col]
        {
            get => _slots[row, col];
            set => _slots[row, col] = value;
        }

        // -------------------------------------------------------
        // Core operations
        // -------------------------------------------------------

        /// <summary>
        /// Add an item. Tries to stack first (up to 20), then finds empty slot.
        /// Returns false if inventory is full.
        /// </summary>
        public bool Add(Item item)
        {
            // Try stacking
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                {
                    var slot = _slots[r, c];
                    if (slot != null && slot.Name == item.Name && slot.Count < 20)
                    {
                        slot.Count++;
                        return true;
                    }
                }

            // Find empty slot
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (_slots[r, c] == null)
                    {
                        _slots[r, c] = item.Clone(1);
                        return true;
                    }

            return false; // full
        }

        /// <summary>Remove a quantity of an item by name. Returns true if successful.</summary>
        public bool Remove(string itemName, int quantity = 1)
        {
            int removed = 0;
            for (int r = 0; r < Rows && removed < quantity; r++)
                for (int c = 0; c < Cols && removed < quantity; c++)
                {
                    var slot = _slots[r, c];
                    if (slot != null && slot.Name == itemName)
                    {
                        int take = Math.Min(slot.Count, quantity - removed);
                        slot.Count -= take;
                        removed += take;
                        if (slot.Count <= 0) _slots[r, c] = null;
                    }
                }
            return removed >= quantity;
        }

        /// <summary>Count total of an item by name.</summary>
        public int Count(string itemName)
        {
            int total = 0;
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                {
                    var slot = _slots[r, c];
                    if (slot != null && slot.Name == itemName)
                        total += slot.Count;
                }
            return total;
        }

        /// <summary>Swap two slots (drag and drop).</summary>
        public void Swap(int r1, int c1, int r2, int c2)
            => (_slots[r1, c1], _slots[r2, c2]) = (_slots[r2, c2], _slots[r1, c1]);

        /// <summary>Remove item at a specific slot.</summary>
        public Item? RemoveAt(int row, int col)
        {
            var item = _slots[row, col];
            _slots[row, col] = null;
            return item;
        }

        /// <summary>Clear entire inventory.</summary>
        public void Clear()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    _slots[r, c] = null;
        }
    }
}