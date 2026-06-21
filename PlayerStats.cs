// Attach to Player Prefab

using UnityEngine;
using Mirror;

public class PlayerStats : NetworkBehaviour //, IDamageable
{
    private ItemDatabase itemDatabase;
    private Inventory inventory;



    [SyncVar(hook = nameof(OnHealthChanged))] public int currentHealth;
    [SyncVar] public int maxHealth = 100;

    public int maxMana = 50;
    public int currentMana;


    public float useCooldown;
    public int meleeAttackDamage;
    public int miningPower;

    // public int toolDurability;

    public int armour;



    // Use Speed Variables clamped to .1f
    [SerializeField] private float _meleeSpeed = 1.0f;
    public float meleeSpeed
    {
        get => _meleeSpeed;
        set => _meleeSpeed = Mathf.Max(value, 0.1f); // Ensures it's never <= 0
    }

    [SerializeField] private float _miningSpeed = 1.0f;
    public float miningSpeed
    {
        get => _miningSpeed;
        set => _miningSpeed = Mathf.Max(value, 0.1f);
    }

    [SerializeField] private float _rangedSpeed = 1.0f;
    public float rangedSpeed
    {
        get => _rangedSpeed;
        set => _rangedSpeed = Mathf.Max(value, 0.1f);
    }

    [SerializeField] private float _defaultUseSpeed = 1.0f;
    public float defaultUseSpeed
    {
        get => _defaultUseSpeed;
        set => _defaultUseSpeed = Mathf.Max(value, 0.1f);
    }


    // Getters
    public int MeleeAttackDamage
    {
        get { return meleeAttackDamage; }
    }


    void Start()
    {
        currentHealth = maxHealth;
        currentMana = maxMana;
    }

    void Awake()
    {
        itemDatabase = ItemDatabase.Instance;
        inventory = GetComponent<Inventory>();
    }

    public void RefreshAllStats()
    {
        ResetStatLayers();

        UpdateActiveItemStats();
        UpdateEquipmentSlotStats();

        Debug.Log("Stats fully refreshed");
    }

    private void ResetStatLayers()
    {
        meleeAttackDamage = 0;
        useCooldown = 0f;

        armour = 0;

    }

    private void UpdateActiveItemStats()
    {
        var item = inventory?.ActiveItem;
        if (item != null)
        {
            item.ApplyStatsTo(this);
        }
    }

    private void UpdateEquipmentSlotStats()
    {
        foreach (var slot in inventory.equipmentSlots)
        {
            if (!slot.IsEmpty)
            {
                Item item = itemDatabase.GetItemByID(slot.id);
                item.ApplyStatsTo(this);
            }
        }
    }







    // Mirror Hook
    void OnHealthChanged(int oldValue, int newValue)
    {
        Debug.Log($"Health changed from {oldValue} to {newValue}");
        // Optional: trigger animation, UI, effects here.
        // Allows us to do effects locally, without having to send extra messages on the server. 
    }





    // Take Damage
    [Command]
    public void CmdTakeDamage(int dmg)
    {
        currentHealth -= dmg;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }


    [Server]
    void Die()
    {
        Debug.Log("Player has died!");
        // Add server-side logic here
    }


    // Restore health
    [Command]
    public void CmdHeal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }








    // Called whenever a value is changed in the Inspector
    protected new void OnValidate()
    {
        meleeSpeed = Mathf.Max(meleeSpeed, 0.1f);
        miningSpeed = Mathf.Max(miningSpeed, 0.1f);
        rangedSpeed = Mathf.Max(rangedSpeed, 0.1f);
        defaultUseSpeed = Mathf.Max(defaultUseSpeed, 0.1f);
    }

    // Helper Function to determine the 'Use' Speed Modifier per Item Category
    public float GetUseSpeedModifier(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.MeleeBroadsword:
                return meleeSpeed;
            case ItemType.ToolPickaxe:
                return miningSpeed;
            default:
                return defaultUseSpeed; // No speed modifier for other items currently
        }
    }
}