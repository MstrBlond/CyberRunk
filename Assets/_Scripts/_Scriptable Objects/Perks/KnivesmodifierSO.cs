using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum KnivesModifierType {
    ActivatePerk,
    CountMod,
    DamageMod,
    PenetrationCountMod,

}

[CreateAssetMenu(menuName = "Perks/Knives mod. Perk")]

public class KnivesmodifierSO : PerkDataSO {
    [SerializeField] public List<string> categoriesToUnlock;
    [SerializeField] public KnivesModifierType modifierType;
    public int increment;
}
