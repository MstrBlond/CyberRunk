using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// Holds Inventory Item and details SO, same as equipment slot, but implements logic to use usable items, seperating it from equipment slot.
/// </summary>

public class UsableInGameSlot : MonoBehaviour {

    private IUsable item;
    private IHasProgress itemHasProgress;

    public event Action onSlotEquipped;

    [SerializeField] GameObject player;

    // used from button on the same equipment slot
    public void UseItem() {
        item.UseItem();
    }

    public void Initialize(ScriptableObject itemDetailsSO)
    {
        // factory for each type of Usable Item

        switch (itemDetailsSO)
        {
            default: Debug.Log("Unknown type of usable SO");
                break;
            case UsableMedKitSO:
                item = new UsableMedKit(itemDetailsSO as UsableMedKitSO);
                item.Initialize(player);
                itemHasProgress = item as IHasProgress;
                break;
        }
        onSlotEquipped?.Invoke();
    }

    private void Update() {
        if (item != null) {
            item.TickUpdate();
        }
    }

    public IHasProgress GetIHasProgress() {
        return itemHasProgress;
    }
}
