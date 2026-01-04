using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventorySceneManager : MonoBehaviour {

    [SerializeField] private EquipmentManager equipmentManager;

    /// <summary>
    /// Loads Level and passes equipped Items 
    /// </summary>
    
    // Start level button
    public void LoadLevelScene() {

        List<InventoryItem> equippedItems = new List<InventoryItem>();
        foreach (var slot in equipmentManager.equipmentSlots) {
            var equippedItem = slot.GetEquippedItem();
            if (equippedItem != null) {
                equippedItems.Add(equippedItem);
            }
        }
        EquipmentManager.Instance.SaveEquippedItems(equippedItems);
        LoadingManager.Instance.LoadSceneWithEquipment(LoadingManager.Scene.Level_1,equippedItems);
    }

}
