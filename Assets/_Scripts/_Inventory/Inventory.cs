using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Inventory : MonoBehaviour {

    public static Inventory Instance;

    [SerializeField] private GameObject inventorySlotPrefab;
    private Transform inventorySlotParent; // Transform which holds all slots as children GO and has grid layout component on itself

    private readonly List<InventorySlot> inventorySlots = new List<InventorySlot>();

    public List<InventoryItem> items = new List<InventoryItem>();

    private InventorySlot selectedSlot;
    public InventorySlot SelectedSlot { get => selectedSlot; set => selectedSlot = value; }

    private void Awake() {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
       
        
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
        if (scene.name == LoadingManager.Scene.Menu.ToString()) {

            //Debug.Log($"Inventory: onSceneLoaded menu scene check ok! {items.Count} items in items" );
            
            GameObject inventorySlotParentGO = GameObject.Find("inventorySlotParent");
            if (inventorySlotParentGO != null)
            {
                inventorySlotParent = inventorySlotParentGO.transform;
                //Invoke(nameof(UpdateInventoryUI), 0.1f);
                UpdateInventoryUI();
            }
            else
            {
                inventorySlotParent = null;
            }   
        }
    }

    private void Start() {
        //UpdateInventoryUI();
    }

    public void AddItem(InventoryItem newItem) {
        items.Add(newItem);
        //Debug.Log($"INVENTORY SYSTEM::: Added: {newItem.inventoryItemSO.name}");
        UpdateInventoryUI();
    }

    public void RemoveItem(InventoryItem itemToRemove) {
        items.Remove(itemToRemove);
        //Debug.Log($"INVENTORY SYSTEM::: Removed: {itemToRemove.inventoryItemSO.name}");
        UpdateInventoryUI();
    }

    public void UpdateInventoryUI() {
        // Remove old slots if have any
        foreach (Transform child in inventorySlotParent) {
            Destroy(child.gameObject);
        }
        inventorySlots.Clear();
        // Add slots for all items
        foreach (var item in items) {
            GameObject slot = Instantiate(inventorySlotPrefab, inventorySlotParent);
            InventorySlot inventorySlot = slot.GetComponent<InventorySlot>();
            inventorySlot.SetItem(item);
            inventorySlot.HideButtons();
            inventorySlots.Add(inventorySlot);
        }
        CreateEmptySlot();
    }

    private void CreateEmptySlot() {
        GameObject slot = Instantiate(inventorySlotPrefab, inventorySlotParent);
        InventorySlot inventorySlot = slot.GetComponent<InventorySlot>();
        inventorySlot.ButtonsSetActive(false);
        inventorySlots.Add(inventorySlot);
    }

    private void OnDestroy() {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
