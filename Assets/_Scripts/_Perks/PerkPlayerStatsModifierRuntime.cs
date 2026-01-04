using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerkPlayerStatsModifierRuntime : IPerk {

    private string perkName;
    private string perkDescription;
    private Sprite icon;

    private float increment;
    private PlayerModifierType modifierType;

    private int perkLevel;

    public PerkPlayerStatsModifierRuntime(PlayerStatsModifierPerkSO perkSO) {
        perkName = perkSO.perkName;
        perkDescription = perkSO.perkDescription;
        icon = perkSO.icon;
        increment = perkSO.increment;
        modifierType = perkSO.modifierType;
        perkLevel = perkSO.perkLevel;
    }

    public void ApplyPerk() {
        // Here will be a switch for every type of playerStats perk modifier
        // TODO Make a utilty class for storing and retrieving paleyrGO and maybe some other things.
        GameObject playerGO = GameObject.FindWithTag("Player");
        if (playerGO == null) {
            Debug.Log("PERK PLAYER STATS MODIFIER: can't find player go");
                return;
        }
        HealthSystem playerHealthSystem = playerGO.GetComponent<HealthSystem>();
        switch (modifierType) {
            default:
                Debug.Log("APPLY PERK: perk type not set");
                break;
            case PlayerModifierType.MaxHealthMod:
                // Increases Max Health Amount by increment
                playerHealthSystem.SetHealthAmountMax(Mathf.RoundToInt(playerHealthSystem.GetHealthAmountMax() + increment), false);
                playerHealthSystem.Heal((int)increment);
                break;
            case PlayerModifierType.HealthRegenMod:
                // In HealthSystem
                playerHealthSystem.DecreaseRegenTimerBy(increment);
                break;
            case PlayerModifierType.RunningSpeed:
                // In PlayerStatsRuntime in UnitDataHolder
                playerGO.GetComponent<UnitDataHolder>().PlayerStatsRuntime.IncreaseSpeed(increment);
                break;
            case PlayerModifierType.DropsPullDistMod:
                // In PlayerStatsRuntime in UnitDataHolder
                playerGO.GetComponent<UnitDataHolder>().PlayerStatsRuntime.IncreasePullDistance(increment);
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
