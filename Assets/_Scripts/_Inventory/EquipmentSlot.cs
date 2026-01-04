using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Holds Equipped items, such as guns, usables ...
/// They will be passed to the level.
/// </summary>
public class EquipmentSlot : MonoBehaviour {
    [SerializeField] bool isInventoryMenuSlot;

    [SerializeField] private ItemType slotType;
    [SerializeField] private Image itemIcon;
    [SerializeField] private GameObject highlight;

    [SerializeField] private GameObject infoButtonGO;
    [SerializeField] private GameObject UnEquipButtonGO;

    [Header("Setup for usables slots in the levels UI")]
    private UsableInGameSlot runtimeSlot;

    private InventoryItem equippedItem;

    private void Awake() {
        if (UnEquipButtonGO != null) {
            UnEquipButtonGO.GetComponent<Button>().onClick.AddListener(() => EquipmentManager.Instance.UnEquipItem(this));
        }
    }

    private void Start() {
        // TODO Consider swapping logic, to GetComponent<UsableInGameSlot>, if returns null, set bool to true
        
        
        //If in-menu slot
        if (isInventoryMenuSlot) {
            Button button = GetComponent<Button>();
            if (button != null) {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => EquipmentManager.Instance.EquipItemToSlot(this));
            }        
        }
        

        if (itemIcon.sprite == null) itemIcon.enabled = false;
        
    }
   
    public void EquipItem(InventoryItem item, bool sound = true) {
        equippedItem = item;
        itemIcon.sprite = item.inventoryItemSO.icon;
        itemIcon.enabled = true;
        // Assign runtime slot here instead of start, because EquipItem runs after start.
        if (!isInventoryMenuSlot) {
            runtimeSlot = GetComponent<UsableInGameSlot>();
            //Debug.Log($"EQUIPMENT SLOT: {this}'s runtimeSlot is {runtimeSlot}");
        }

        if (sound) SoundManager.Instance.PlayUISlotEquipped();
        // For in game usable slots
        if (runtimeSlot != null) {
            runtimeSlot.Initialize(item.GetDetailsSO());
             
            
                // Add listener to button only if has item equipped
                Button button = GetComponent<Button>();
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => runtimeSlot.UseItem());
            
        } else {
            //Debug.Log($"EQUIPMENT SLOT: {this}'s runtime slot is NULL!!!");
        }
    }

    public void ClearSlot() {
        equippedItem = null;
        itemIcon.sprite = null;
        itemIcon.enabled = false;

    }
    
    public void HighlightSlot(bool highlightState) {
        highlight.SetActive(highlightState);
    }

    public ItemType GetEquipmentSlotType() {
        return slotType;
    }

    public InventoryItem GetEquippedItem() {
        return equippedItem;
    }

    //public void OnSlotClicked() {
    //    SoundManager.Instance.PlayUIButtonClick();
    //    if (highlight.activeSelf) {
    //        // If slot is highlighted then it's some item is chosen and equip button has been pressed
    //        EquipmentManager.Instance.EquipItemToSlot(this);
    //    } else {
    //        EquipmentManager.Instance.CancelEquipProcess();
    //    }
    //}
    

    public bool HasItemEquipped() {
        return (equippedItem != null);
    }

    private void ShowButtons()
    {
        infoButtonGO.SetActive(true);
    }

    public void HideButtons()
    {
        
        infoButtonGO.SetActive(false);
    }
}
