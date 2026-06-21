using UnityEngine;
using UnityEngine.Tilemaps;

public class ItemBlock : Item
{
    public GameObject blockPrefab;  // The world object when placed
    public int solidState;            // Can the player walk through it?
    public int blockHealth;       // How much damage it can take before breaking
    public TileBase tileBase;  // The actual Tile for Tilemaps 

    // New
    private WorldManager worldManager;
    private Camera mainCamera;

    // InteractionRange
    public float interactionRange = 2f; // Max distance for modifying blocks

    public int paintID; // Default Color of the Block
    //public int maxStack; //Default Max Stack Size

    // solidStates: 0 = NonSolid, 1 = Solid, 2 = Platform, 3 = SemiSolid(?), 4 = Door
    // paintID: 0 = Unpainted, 1 = ...

    public ItemBlock(int id, string name, Sprite sprite, float useCooldown, GameObject prefab, int solidState, int blockHealth, TileBase tile, int paintID, int maxStack)
        : base(id, name, ItemType.Block, sprite, useCooldown, maxStack, "A placeable block")
    {
        this.blockPrefab = prefab;
        this.solidState = solidState;
        this.blockHealth = blockHealth;
        this.tileBase = tile;  // Store the TileBase

        // And this? 
        this.paintID = paintID; // Store default color 

    }

    // Use Logic 
    public override void Use(GameObject player)
    {
        // Initialize the correct Player's Components
        PlayerController playerController = player.GetComponent<PlayerController>();
        Inventory inventory = player.GetComponent<Inventory>();
        SpriteRenderer spriteRenderer = player.GetComponentInChildren<SpriteRenderer>();

        // Null Checks
        if (playerController == null || spriteRenderer == null || inventory == null)
        {
            Debug.LogError("❌ Missing Components (playerController, spriteRenderer or inventory) on the player.");
            return;
        }

        // Get WorldManager Reference and Null Check
        WorldManager worldManager = WorldManager.Instance;
        if (worldManager == null)
        {
            Debug.LogError("❌ WorldManager is not found.");
            return;
        }

        // Get Block Position and Check Distance between it and Mouse Position
        Vector3Int blockPosition;

        if (!CheckMousePlayerDistance(player, out blockPosition))
        {
            // Debug.Log("❌ Player is too far from the desired Block Destination or otherwise unable to find the Position.");
            return;
        }

        // Ensure the Block Position is Empty
        var blockData = worldManager.GetBlockData(blockPosition);
        if (blockData != null)
        {
            Debug.Log($"❌ Block already exists at position {blockPosition}. Cannot place.");
            return;
        }

        // Check for other Colliders
        bool isColliderStandingOnBlock = worldManager.IsColliderStandingOnBlock(blockPosition);
        if (isColliderStandingOnBlock)
        {
            Debug.Log($"❌ Collider detected at {blockPosition}. Cannot place block.");
            return;
        }

        //// Try to remove item from inventory before placing
        //if (inventory.RemoveItem(this.id, 1))
        //{
        //    worldManager.AddBlock(blockPosition, this);
        //}
        //else
        //{
        //    Debug.Log("Not enough " + this.name + " in inventory!");
        //}

        Debug.Log("Use ItemBlock Done");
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

        Debug.Log("CMPD Done");
        return true;
    }



}
