using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Constructs a runtime instance of this type of perks and conmtains a factory to apply every type of perk
/// </summary>
public class PerkWeaponModifierRuntime : IPerk {

    private string perkName;
    private string perkDescription;
    private Sprite icon;

    private float increment;
    public WeaponModifierType modifierType;

    [Tooltip("Level of perk in it's category, used to order perks")]
    private int perkLevel;


    // Constructor
    public PerkWeaponModifierRuntime(WeaponModifierPerkSO perkSO) {
        perkName = perkSO.perkName;
        perkDescription = perkSO.perkDescription;
        icon = perkSO.icon;
        increment = perkSO.increment;
        modifierType = perkSO.modifierType;
        perkLevel = perkSO.perkLevel;
    }

    public void ApplyPerk() {
        
        switch (modifierType) {
            default:
                Debug.Log("APPLY PERK: perk type not set");
                break;
            case WeaponModifierType.DamageMultiplier:
                foreach (var weapon in HeroStatsManager.Instance.WeaponDatas)
                {
                    weapon.IncreaseDamageMultiplier(increment);
                }
                break;
            case WeaponModifierType.BaseDamage:
                foreach (var weapon in HeroStatsManager.Instance.WeaponDatas)
                {
                    weapon.IncreaseBaseDamage((int)increment);
                }
                break;
            case WeaponModifierType.BaseFireRate:
                foreach (var weapon in HeroStatsManager.Instance.WeaponDatas)
                {
                    weapon.IncreaseBaseFireRate(increment);
                }
                break;
            case WeaponModifierType.CriticalMultiplier:
                foreach (var weapon in HeroStatsManager.Instance.WeaponDatas)
                {
                    weapon.IncreaseCriticalDamage(increment);
                }
                break;
            case WeaponModifierType.CriticalChance:
                foreach (var weapon in HeroStatsManager.Instance.WeaponDatas)
                {
                    weapon.IncreaseCriticalChance(increment);
                }
                break;
            case WeaponModifierType.Range:
                foreach (var weapon in HeroStatsManager.Instance.WeaponDatas)
                {
                    weapon.IncreaseRange(increment);
                }
                break;
        }
    }

    public string GetDescription() {
        return perkDescription;
    }

    public Sprite GetIcon() {
        return icon;
    }

    public string GetName() {
        return perkName;
    }
}

