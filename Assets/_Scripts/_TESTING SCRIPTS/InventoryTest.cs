using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryTest : MonoBehaviour {
    // HACK
    [SerializeField] private List<InventoryItemSO> ItemSOs = new();
    

    public void AddPistolToInventory() {
        InventoryItem randomItem = new InventoryItem(ItemSOs[Random.Range(0, ItemSOs.Count)]);
        Inventory.Instance.AddItem(randomItem);
    }

}
