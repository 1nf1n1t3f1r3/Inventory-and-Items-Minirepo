// Singleton

using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class ItemData
{
    public int id;
    public string itemName;
    public string type;
    public string spritePath;
    public float useCooldown;

    public int maxStack;
    public string description;

    // Optional fields for tools
    public int miningPower;
    public int durability;

    // Fields for melee
    public int meleeAttackDamage;

    // Field for Block Tiles
    public string tileBasePath;
    public int defaultPaintID;
    public int solidState;
    public int blockHealth;
}

[System.Serializable]
public class ItemDataList
{
    public List<ItemData> items;
}

public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase Instance;
    private Dictionary<int, Item> items = new Dictionary<int, Item>();
    private Dictionary<string, Item> tileToItemMap = new Dictionary<string, Item>(); // Ensure it's initialized 




    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LoadItems();
            Debug.Log("Initializing");
        }
        else
        {
            Debug.Log("Destroying");
            Destroy(gameObject);
        }
    }

    // Validate all Items in the Datalist
    private void ValidateItems(ItemDataList dataList)
    {
        HashSet<int> seenIDs = new();
        HashSet<string> seenTilePaths = new();

        foreach (var data in dataList.items)
        {
            bool valid = true;

            // ID must be non-zero and unique
            if (data.id == 0)
            {
                Debug.LogError($"[ItemValidation] Item '{data.itemName}' has ID 0 (reserved for empty slots).");
                valid = false;
            }
            if (!seenIDs.Add(data.id))
            {
                Debug.LogError($"[ItemValidation] Duplicate ID detected: {data.id} ('{data.itemName}').");
                valid = false;
            }

            // Type must be a valid enum
            if (!System.Enum.TryParse<ItemType>(data.type, out _))
            {
                Debug.LogError($"[ItemValidation] Invalid ItemType: '{data.type}' for item '{data.itemName}'.");
                valid = false;
            }

            // Sprite path must resolve to an actual asset
            Sprite sprite = Resources.Load<Sprite>(data.spritePath);
            if (sprite == null)
            {
                Debug.LogError($"[ItemValidation] Missing Sprite for item '{data.itemName}' at path '{data.spritePath}'.");
                valid = false;
            }

            // Block-specific: check tile path validity
            if (data.type == "Block" && !string.IsNullOrEmpty(data.tileBasePath))
            {
                if (!seenTilePaths.Add(data.tileBasePath))
                {
                    Debug.LogError($"[ItemValidation] Duplicate TileBase path '{data.tileBasePath}' across items.");
                }

                TileBase tile = Resources.Load<TileBase>(data.tileBasePath);
                if (tile == null)
                {
                    Debug.LogError($"[ItemValidation] TileBase not found for '{data.itemName}' at '{data.tileBasePath}'.");
                    valid = false;
                }
            }

            // MaxStack must be at least 1 
            if (data.maxStack < 1)
            {
                Debug.LogError($"[ItemValidation] Item '{data.itemName}' has invalid maxStack: {data.maxStack}.");
                valid = false;
            }

            if (valid)
            {
                Debug.Log($"[ItemValidation] ✅ Validated: {data.itemName} (ID: {data.id})");
            }
        }
    }






    private void LoadItems()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "items.json");

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            ItemDataList dataList = JsonUtility.FromJson<ItemDataList>(json);

            foreach (ItemData data in dataList.items)
            {
                Sprite sprite = Resources.Load<Sprite>(data.spritePath); // Load once
                Item newItem = null;

                // ToolPickaxe
                if (data.type == "ToolPickaxe")
                {
                    newItem = new ItemToolPickaxe(data.id, data.itemName, sprite, data.useCooldown, data.miningPower, data.durability);
                }

                // MeleeBroadsword
                else if (data.type == "MeleeBroadsword")
                {
                    newItem = new ItemMeleeBroadsword(data.id, data.itemName, sprite, data.useCooldown, data.meleeAttackDamage, data.description);
                }

                // Blocks
                else if (data.type == "Block")
                {
                    GameObject blockPrefab = Resources.Load<GameObject>(data.itemName);
                    TileBase tileBase = null;

                    if (!string.IsNullOrEmpty(data.tileBasePath))
                    {
                        tileBase = Resources.Load<TileBase>(data.tileBasePath);
                        if (tileBase == null)
                        {
                            Debug.LogWarning($"TileBase not found for {data.itemName} at {data.tileBasePath}");
                        }
                    }

                    newItem = new ItemBlock(data.id, data.itemName, sprite, data.useCooldown, blockPrefab, data.solidState, data.blockHealth, tileBase, data.defaultPaintID, data.maxStack);

                    // Ensure tileBase is valid before adding to dictionary
                    if (tileBase != null && !tileToItemMap.ContainsKey(tileBase.name))
                    {
                        tileToItemMap[tileBase.name] = newItem;
                    }

                    // Anything else
                }
                else
                {
                    newItem = new Item(data.id, data.itemName, (ItemType)System.Enum.Parse(typeof(ItemType), data.type), sprite, data.useCooldown, data.maxStack, data.description);
                }

                items[data.id] = newItem;
            }

            // Validate Everything
            ValidateItems(dataList);

        }
        else
        {
            Debug.LogError("JSON file not found: " + filePath);
        }


    }



    public List<Item> GetAllItems()
    {
        return new List<Item>(items.Values);
    }



    public Item GetItemByID(int id)
    {
        return items.ContainsKey(id) ? items[id] : null;
    }

    public Item GetItemByName(string name)
    {
        foreach (var item in items.Values)
        {
            if (item.name == name)
            {
                return item;
            }
        }
        Debug.LogWarning($"ItemDatabase: Item '{name}' not found.");
        return null;
    }

    // New method to retrieve an item by its tile name
    public Item GetItemByTile(string tileName)
    {
        if (tileToItemMap.TryGetValue(tileName, out Item item))
        {
            // Debug.Log($"✔ Found item for tile: {tileName} -> {item.itemName}");
            return item;
        }

        Debug.LogWarning($"ItemDatabase: No item found for tile '{tileName}'. Ensure it exists in items.json and matches the TileBase name in Resources.");
        return null;


    }


}
