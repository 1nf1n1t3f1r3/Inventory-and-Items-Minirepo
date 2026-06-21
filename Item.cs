using UnityEngine;

public enum ItemType { Block, ToolPickaxe, MeleeBroadsword, Shield, Helmet, Chestpiece, Greaves, Material }

[System.Serializable]
public class Item
{
    public int id;            // Unique Item ID
    public string name;   // Display Name
    public ItemType type;     // Block, Weapon, etc.
    public Sprite sprite;       // UI Icon
    public float useCooldown; // 🔹 Determines how frequently this item can be used
    public int maxStack;      // Max stack size
    public string description; // Item tooltip

    public Item(int id, string name, ItemType type, Sprite sprite, float useCooldown, int maxStack, string description)
    {
        this.id = id;
        this.name = name;
        this.type = type;
        this.sprite = sprite;
        this.useCooldown = useCooldown;
        this.maxStack = maxStack;
        this.description = description;
    }

    //  Default behavior: Does nothing for non-usable items
    public virtual void Use(GameObject user)
    {
        Debug.Log(name + " cannot be used. If this is unexpected, check the .JSON / Database initialization.");
    }

    // Apply Stats
    public virtual void ApplyStatsTo(PlayerStats stats)
    {
        // Default: no effect
    }

}

