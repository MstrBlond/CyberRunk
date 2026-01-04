using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum OrbModifierType {
    ActivatePerk,
    OrbsCountMod,
    OrbDamageMod,
    MaxHitsMod
}
[CreateAssetMenu(menuName = "Perks/Orbs mod. Perk")]

public class OrbsModifierSO : PerkDataSO {

    [SerializeField] public List<string> categoriesToUnlock;
    [SerializeField] public OrbModifierType modifierType;
    public int increment;

}
