using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerModifierType {
    MaxHealthMod,
    HealthRegenMod,
    DropsPullDistMod,
    RunningSpeed,

}

[CreateAssetMenu(menuName = "Perks/PlayerStats mod. Perk")]

public class PlayerStatsModifierPerkSO : PerkDataSO {

    [SerializeField] public PlayerModifierType modifierType;
    public float increment;

}
