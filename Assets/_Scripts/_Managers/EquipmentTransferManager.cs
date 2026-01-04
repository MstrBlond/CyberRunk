using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EquipmentTransferManager : MonoBehaviour {

    public static EquipmentTransferManager Instance;

    private List<InventoryItem> equippedItems = new();

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
           
        } else {
            Destroy(gameObject);
        }
    }


    public void SetEquippedItems(List<InventoryItem> items) {
        equippedItems.Clear();
        equippedItems = items;
    }

    public void EquipItemsInGame() {

        if (equippedItems == null || equippedItems.Count == 0) {
            //Debug.Log("No equipped items");
            return;
        }
        if (WeaponManager.Instance == null) {
            //Debug.Log("No WeaponManager Found");
            return;
        }
        StartCoroutine(WaitUntilLevelReadyAndEquip());
    }

    private IEnumerator WaitUntilLevelReadyAndEquip() {

        while (!WeaponManager.IsWeaponManagerReady) {
            //Debug.Log("Weapon Manager isn't ready yet");
            yield return null;
        }
        //Debug.Log("Weapon Manager is ready!");
        // This will also equip Usables
        foreach (var item in equippedItems)
        {
            WeaponManager.Instance.EquipItem(item);
        }
        
    }
}
