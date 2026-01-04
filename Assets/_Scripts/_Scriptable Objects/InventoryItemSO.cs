using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType {
    Weapon,
    Helmet,
    BodyArmor,
    Usable
}

[CreateAssetMenu(menuName = "Inventory/Item Data")]

public class InventoryItemSO : ScriptableObject
{

    public ItemType type;
    public string itemName;
    public Sprite icon;

    [SerializeField] private Transform itemPrefab;
    public Transform ItemPrefab { get => itemPrefab; private set => itemPrefab = value; }

    [SerializeField] private ScriptableObject details;
    public ScriptableObject Details { get => details; private set => details = value; }

    public Sprite GetIcon()
    {
        return icon;
    }

    public ItemType GetItemType()
    {
        return type;
    }

    public string GetName()
    {
        return itemName;
    }

    public void PrintItemDetails(InventoryItemSO item)
    {
        switch (item.type)
        {
            case ItemType.Weapon:
                if (item.Details is WeaponDataSO weaponDetails)
                {
                    Debug.Log($"Weapon: {weaponDetails.weaponName}");
                }
                break;


        }
    }
}
