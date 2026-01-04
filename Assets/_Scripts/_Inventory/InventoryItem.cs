using UnityEngine;
using System;


[System.Serializable]
public class InventoryItem {

    public InventoryItemSO inventoryItemSO;
    public int level;



    public InventoryItem(InventoryItemSO baseItem) {
        this.inventoryItemSO = baseItem;
        this.level = 1; // level 1 by default
    }

    public ScriptableObject GetDetailsSO() {
        return inventoryItemSO.Details;

    }

    public Transform GetItemPrefab() {
        return inventoryItemSO.ItemPrefab;
    }

}
