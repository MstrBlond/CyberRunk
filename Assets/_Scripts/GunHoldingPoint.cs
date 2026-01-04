using UnityEngine;
using System;

public class GunHoldingPoint : MonoBehaviour {

    /// <summary>
    /// Equips weapon in first free slot.
    /// </summary>
    /// <param name="weapon"> Prefab of a gun </param>
    

    public Transform currentWeapon;
    public bool IsFree => currentWeapon == null;

   

    public void EquipWeapon(Transform weapon) {

        if (currentWeapon != null) {
            Debug.LogWarning($"Weapon slot {this.name} has weapon equipped");
            return;
        }
        
        currentWeapon = Instantiate(weapon, transform.position, Quaternion.identity, this.transform); // Set Gunpoints as parents. if there is an empty one put there other wise should be mentioned somehow
        
    }

    public void EquipWeapon(InventoryItem weapon) {

        if (currentWeapon != null) {
            Debug.LogWarning($"Weapon slot {this.name} has weapon equipped");
            return;
        }
        if (weapon.inventoryItemSO.ItemPrefab != null) {
            currentWeapon = Instantiate(weapon.inventoryItemSO.ItemPrefab, transform.position, Quaternion.identity, this.transform); // Set Gunpoints as parents. if there is an empty one put there otherwise should be mentioned somehow
            
        }
    }

    public void UnequipWeapon() {
        if (currentWeapon != null) {
            Destroy(currentWeapon.gameObject);
            currentWeapon = null;
        }
    }

    public bool CanEquipHere(InventoryItem item) {
        return item.inventoryItemSO.type == ItemType.Weapon;
    }

    public BaseGun GetBaseGun() {
        if (currentWeapon == null) return null;
        if (currentWeapon.TryGetComponent<BaseGun>(out BaseGun gun)) {
            return gun;
        } else {
            return null;
        }
    }
}
