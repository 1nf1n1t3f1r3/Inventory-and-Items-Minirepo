using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public struct UISlotInfo
{
    public enum SlotType { Inventory, Equipment }
    public SlotType Type;
    public int Index;

    public UISlotInfo(SlotType type, int index)
    {
        Type = type;
        Index = index;
    }

    public override string ToString()
    {
        return $"{Type} Slot [{Index}]";
    }
}



public class InventoryUI : MonoBehaviour
{
    // Refs
    private ItemDatabase itemDatabase;
    private Inventory inventory;


    private CanvasGroup canvasGroup;
    [SerializeField] private Canvas canvas;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject equipmentPanel;




    [Header("UI References")]
    [SerializeField] private Transform inventorySlotContainer;          // The GridLayoutGroup from inventoryPanel 
    [SerializeField] private Transform equipmentSlotContainer;          // The GridLayoutGroup from equipmentPanel 


    [SerializeField] private GameObject slotPrefab;           // The Slot prefab
    private int totalSlotCount = 50;                         // Number of slots to generate

    private List<GameObject> slotUIList = new();              // List of generated UI slot objects

    // UI List in order to check if we're Clicking an UI Slot
    private List<InventorySlotUI> slotUIs = new();

    // Highlighting
    private int activeSlotIndex = -1;

    void Awake()
    {
        itemDatabase = ItemDatabase.Instance;
        inventory = GetComponent<Inventory>();

        // Find the inactive slot template
        slotPrefab = inventorySlotContainer.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "InventorySlot" && t != inventorySlotContainer)?.gameObject;

        //// Get CanvasGroup
        //if (inventoryPanel != null)
        //{
        //    canvasGroup = inventoryPanel.GetComponent<CanvasGroup>();
        //}

    }


    // Disable UI for Remote Players
    public void DisableForRemotePlayer()
    {
        if (canvas != null)
        {
            canvas.enabled = false;
            Debug.Log("Disabled Canvas");
        }

        //if (canvasGroup != null)
        //{
        //    canvasGroup.alpha = 0f;
        //    canvasGroup.interactable = false;
        //    canvasGroup.blocksRaycasts = false;
        //    Debug.Log("Disabled CanvasGroup");
        //}

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
            Debug.Log("Disabled inventoryPanel");
        }
    }




    // Initialize the UI
    public void Initialize()
    {
        // Null check
        if (inventorySlotContainer == null || equipmentSlotContainer == null || slotPrefab == null)
        {
            Debug.LogError("[InventoryUI] Missing references.");
            return;
        }

        // Loop over totalSlotCount, generating Inventory Slots
        for (int i = 0; i < totalSlotCount; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab);
            slotGO.transform.SetParent(inventorySlotContainer, false);
            slotGO.name = $"Slot_{i}";
            slotGO.SetActive(true); // In case template is inactive
            slotUIList.Add(slotGO);

            var slotUI = slotGO.GetComponent<InventorySlotUI>();
            if (slotUI != null)
            {
                slotUIs.Add(slotUI);
            }
        }

        // --- Create Equipment Slots ---
        foreach (EquipmentSlotType slotType in System.Enum.GetValues(typeof(EquipmentSlotType)))
        {
            GameObject equipSlotGO = Instantiate(slotPrefab, equipmentSlotContainer, false);
            equipSlotGO.name = $"EquipmentSlot_{slotType}";
            equipSlotGO.SetActive(true);
            slotUIList.Add(equipSlotGO);

            var slotUI = equipSlotGO.GetComponent<InventorySlotUI>();
            if (slotUI != null)
            {
                slotUIs.Add(slotUI);
            }
        }

        // Make sure Inventory is Closed on Spawn
        ToggleInventoryUI(false);

        Debug.Log($"[InventoryUI] Initialized {totalSlotCount} inventory slots.");
    }

    // Update Entire Inventory UI 
    public void RefreshAllSlots()
    {
        if (inventory == null || inventory.inventorySlots == null || inventory.equipmentSlots == null)
            return;

        Debug.Log($"Refreshing Slots. Inventory: {inventory.inventorySlots.Count}, Equipment: {inventory.equipmentSlots.Count}");

        int slotIndex = 0;

        // --- Refresh Inventory Slots ---
        for (int i = 0; i < inventory.inventorySlots.Count; i++, slotIndex++)
        {
            if (slotIndex >= slotUIs.Count) break;
            slotUIs[slotIndex].SetSlotUI(inventory.inventorySlots[i], itemDatabase, new UISlotInfo(UISlotInfo.SlotType.Inventory, i));
        }

        // --- Refresh Equipment Slots ---
        for (int i = 0; i < inventory.equipmentSlots.Count; i++, slotIndex++)
        {
            if (slotIndex >= slotUIs.Count) break;
            slotUIs[slotIndex].SetSlotUI(inventory.equipmentSlots[i], itemDatabase, new UISlotInfo(UISlotInfo.SlotType.Equipment, i));
            Debug.Log($"Refreshing slot {i}");
        }

        //// --- Fallback: Empty any remaining UI slots (shouldn't happen unless mismatch) ---
        //for (; slotIndex < slotUIs.Count; slotIndex++)
        //{
        //    slotUIs[slotIndex].SetSlotUI(InventorySlot.Empty, itemDatabase);
        //}
    }


    public bool IsMouseOverSlot(out UISlotInfo slotInfo)
    {
        Vector2 mousePos = Input.mousePosition;

        for (int i = 0; i < slotUIs.Count; i++)
        {
            // Skip if the Slot's GameObject is Inactive or Outside the Hotbar when Inventory is Closed
            if (!slotUIs[i].gameObject.activeInHierarchy) continue;
            if (!inventory.InventoryUIOpen && i >= 10) continue;

            var rectTransform = slotUIs[i].RectTransform;
            if (rectTransform == null) continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(rectTransform, mousePos, null))
            {
                slotInfo = slotUIs[i].SlotInfo;
                Debug.Log("[IsMouseOverSlot] = true. SlotInfo  = {slotInSlotInfo dex}");
                return true;
            }
        }

        slotInfo = default;
        Debug.Log("[IsMouseOverSlot] = false. slotInfo = {slotInfo}");
        return false;
    }



    // Set Active Slot Index (Highlighting)
    public void SetActiveSlotIndex(int newIndex)
    {
        if (newIndex == activeSlotIndex) return;

        // Clear previous highlight
        if (activeSlotIndex >= 0 && activeSlotIndex < slotUIs.Count)
        {
            slotUIs[activeSlotIndex].SetHighlighted(false);
        }

        // Set new highlight
        if (newIndex >= 0 && newIndex < slotUIs.Count)
        {
            slotUIs[newIndex].SetHighlighted(true);
        }

        activeSlotIndex = newIndex;
    }

    // Open/Close the Inventory
    public void ToggleInventoryUI(bool isOpen)
    {
        Debug.Log($"[ToggleInventoryUI] Received with {isOpen}");

        // Show/Hide the inventoryPanel
        Image inventoryPanelImage = inventoryPanel.GetComponent<Image>();
        if (inventoryPanelImage != null)
        {
            inventoryPanelImage.enabled = isOpen;
        }

        // Show/Hide the Equipment Panel (Full Thing)
        Image equipmentPanelImage = equipmentPanel.GetComponent<Image>();
        if (equipmentPanelImage != null)
        {
            equipmentPanelImage.enabled = isOpen;
        }

        // Show/Hide Slots 10 and up
        for (int i = 10; i < slotUIList.Count; i++)
        {
            slotUIList[i].SetActive(isOpen);
        }
    }
}



