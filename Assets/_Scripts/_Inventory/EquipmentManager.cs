using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EquipmentManager : MonoBehaviour {

    /// <summary>
    /// Highlights the slot
    /// Sets Item to a slot
    /// Returns Item to inventory
    ///
    /// Keeps equipped items through levels, to load them on loading menu scene
    /// </summary>

    public static EquipmentManager Instance;

    public List<EquipmentSlot> equipmentSlots; // all slots that can be equipped with items to be used in level
    //public List<>
    private InventoryItem currentItemToEquip; // Chosen item to equip

    //private List<InventoryItem> equippedWeapons;
    //private List<InventoryItem> equippedUsables;
    private List<InventoryItem> equippedItems = new List<InventoryItem>();

    private static bool isEquipmentMangerReady = false;
    public static bool IsEquipmentMangerReady { get => isEquipmentMangerReady; private set => isEquipmentMangerReady = value; }

    private void Awake() {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += SceneManager_OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Assign equipment slots when loading Menu scene
    private void SceneManager_OnSceneLoaded(Scene scene, LoadSceneMode mode) {
        if (scene.name == LoadingManager.Scene.Menu.ToString()) {
            IsEquipmentMangerReady = true;
            equipmentSlots.Clear();
            equipmentSlots.AddRange(FindObjectsOfType<EquipmentSlot>(true));
            LoadEquippedItems();
        }
    }

    public void StartEquipProcess(InventoryItem item) {
        // Starts with the button on inventory slot
        currentItemToEquip = item;

        //Highlight slots than can be equiped
        foreach (var slot in equipmentSlots) {
            if (slot.GetEquipmentSlotType() == item.inventoryItemSO.type) {
                slot.HighlightSlot(true);
                //TODO Make slot visually shaking and emiting sound
                if (slot.GetEquippedItem() == null) {
                    EquipItemToSlot(slot); // This will Equip item Automatically if has available empty slot
                    return;
                }
            }
        }
    }

    public void EquipItemToSlot(EquipmentSlot slot) {
        //Starts by clicking on equipment slot
        SoundManager.Instance.PlayUIButtonClick();
        if (currentItemToEquip == null) return;
            if (slot.GetEquipmentSlotType() != currentItemToEquip.inventoryItemSO.type) {
            Debug.LogWarning("Invalid slot for this item.");
            CancelEquipProcess();
            return;
        }
        // Return previous item to inventory
        if (slot.GetEquippedItem() != null) {
            Inventory.Instance.AddItem(slot.GetEquippedItem());
        }

        // Eqiup new item
        slot.EquipItem(currentItemToEquip);

        // Remove Item from inventory
        Inventory.Instance.RemoveItem(currentItemToEquip);

        currentItemToEquip = null;
        ClearSlotHighlights();
        
    }

    public void UnEquipItem(EquipmentSlot slot) {
        if (slot.HasItemEquipped()) {
            Inventory.Instance.AddItem(slot.GetEquippedItem());
            slot.ClearSlot();
        }
    }

    public void CancelEquipProcess() {
        currentItemToEquip = null;
        ClearSlotHighlights();
    }

    private void ClearSlotHighlights() {
        foreach (var slot in equipmentSlots) {
            slot.HighlightSlot(false);
        }
    }
    
    public void SaveEquippedItems(List<InventoryItem> items) {
        equippedItems = items;
        Debug.Log($"EQUIPMENT MANAGER: SaveEquippedItems complete. items has {items.Count} elements.");
    }

    private void LoadEquippedItems() {
        if (equippedItems == null) return;
        foreach (InventoryItem item in equippedItems) {
            foreach (EquipmentSlot slot in equipmentSlots) {
                if (slot.GetEquipmentSlotType() == item.inventoryItemSO.GetItemType() && !slot.HasItemEquipped()) {
                    slot.EquipItem(item);
                    Debug.Log($"EQUIPMENT MANAGER: LoadEquippedItems {item} is equipped in slot {slot}.");
                    break;
                }
            }
        }
        equippedItems.Clear();
    }

    private void OnDestroy() {
        SceneManager.sceneLoaded -= SceneManager_OnSceneLoaded;
    }
}
