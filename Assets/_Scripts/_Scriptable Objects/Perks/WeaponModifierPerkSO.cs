using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum WeaponModifierType {
    DamageMultiplier,
    BaseDamage,
    BaseFireRate,
    CriticalMultiplier,
    CriticalChance,
    Range
}

[CreateAssetMenu(menuName = "Perks/Weapon mod. Perk")]

public class WeaponModifierPerkSO : PerkDataSO {

    [Header("Individual Perk Info")]
    public float increment;
    [SerializeField] public WeaponModifierType modifierType;

    
}
