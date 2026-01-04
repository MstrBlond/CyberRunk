using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour {

    [SerializeField] private Image itemIcon; // Item icon

    private InventoryItem currentItem;


    [Header("UI Buttons")]
    [SerializeField] private GameObject useButton;
    [SerializeField] private GameObject infoButton;


    public void SetItem(InventoryItem item) {
        currentItem = item;
        itemIcon.sprite = item.inventoryItemSO.icon;
        itemIcon.enabled = true;
        SoundManager.Instance.PlayUISlotEquipped();
        HideButtons();
    }

    public void ClearSlot() {
        currentItem = null;
        itemIcon.sprite = null;
        itemIcon.enabled = false;
        HideButtons();
    }
    
    public void OnSlotClicked() {
        if (currentItem != null) {
            SoundManager.Instance.PlayUIButtonClick();
            if (Inventory.Instance.SelectedSlot != this) {
                if (Inventory.Instance.SelectedSlot != null) { 
                    InventorySlot slot = Inventory.Instance.SelectedSlot;
                    slot.HideButtons();
                }
                Inventory.Instance.SelectedSlot = this;
            }
                
            ShowButtons();
        }
    }
    // Use (Equip) button
    public void EquipItem() {
        SoundManager.Instance.PlayUIButtonClick();

        EquipmentManager.Instance.StartEquipProcess(currentItem);
        HideButtons();

    }

    public void ShowInfo() {
        if (currentItem != null) {
            // TODO show info through ItemInfoUI
        }
    }

    private void ShowButtons() {
        useButton.SetActive(true);
        infoButton.SetActive(true);
    }

    public void HideButtons() {
        useButton.SetActive(false);
        infoButton.SetActive(false);
    }

    public void ButtonsSetActive(bool isActive) {
        useButton.SetActive(isActive);
        infoButton.SetActive(isActive);
        itemIcon.enabled=isActive;
    }
}
