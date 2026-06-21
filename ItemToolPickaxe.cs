using UnityEngine;
using System.Collections;

public class ItemToolPickaxe : Item
{
    public int miningPower; // How strong the tool is for mining
    public int itemDurability; // Tool wear and tear (if used) 

    private HeldItemAnimator heldItemAnimator;

    // InteractionRange
    public float interactionRange = 2f; // Max distance for modifying blocks

    // Thing
    public ItemToolPickaxe(int id, string name, Sprite sprite, float useCooldown, int miningPower, int itemDurability)
        : base(id, name, ItemType.ToolPickaxe, sprite, useCooldown, 1, "A useful tool.")
    {

        this.miningPower = miningPower;
        this.itemDurability = itemDurability;
    }

    // Apply Stats
    public override void ApplyStatsTo(PlayerStats stats)
    {
        //stats.meleeAttackDamage = meleeAttackDamage;
        //stats.useCooldown = useCooldown;

        stats.miningPower = miningPower;

    }


    // Use Logic 
    public override void Use(GameObject player)
    {
        // Initialize
        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController == null) return;

        // Get Player's Position 
        SpriteRenderer spriteRenderer = player.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError($"❌ No spriteRenderer found for player");
            return;
        }

        // Get Mouse Position and Check Distance
        Vector3Int blockPosition;
        if (!CheckMousePlayerDistance(player, out blockPosition)) return;

        // Get WorldManager reference (Singleton or passed reference)
        WorldManager worldManager = WorldManager.Instance;
        if (worldManager == null) return;

        // Get the Block data
        WorldBlockInstanceData worldBlockInstanceData = worldManager.GetBlockData(blockPosition);
        if (worldBlockInstanceData == null) return;

        // Use Pickaxe's mining power as damage
        int damageAmount = this.miningPower;

        // Damage the Block
        WorldBlockInstanceData worldBlockInstance = worldManager.DamageBlock(blockPosition, damageAmount);

        // Reduce durability
        this.itemDurability -= 1;
        if (this.itemDurability <= 0)
        {
            Debug.Log($"{name} broke!"); // Later, trigger actual destruction logic
        }


        // Debug
        if (sprite == null)
        {
            Debug.Log($"{sprite} is null");
        }

        if (playerController == null)
        {
            Debug.LogError("❌ PlayerController is NULL in ItemCategory Script!");
            return;
        }
    }


    // Get Mouse Position, transform it into Coordinates, get Player position, Compare for Distance
    private bool CheckMousePlayerDistance(GameObject player, out Vector3Int blockPosition)
    {
        // Get player's sprite center
        SpriteRenderer spriteRenderer = player.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("❌ No SpriteRenderer found on the player!");
            blockPosition = Vector3Int.zero;
            return false;
        }

        // Use Sprite Center
        Vector3 playerCenter = spriteRenderer.bounds.center;

        // Convert mouse position into world coordinates
        Vector3 mouseWorldPos = Input.mousePosition;
        mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseWorldPos);
        mouseWorldPos.z = 0;

        // Convert to grid position
        blockPosition = Vector3Int.FloorToInt(mouseWorldPos);

        // Check interaction range from sprite center
        if (Vector3.Distance(blockPosition, playerCenter) > interactionRange)
            return false;



        return true;
    }

}
