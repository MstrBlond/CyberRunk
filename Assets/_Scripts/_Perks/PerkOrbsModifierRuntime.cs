using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerkOrbsModifierRuntime : IPerk {

    private string perkName;
    private string perkDescription;
    private Sprite icon;

    private int increment;
    public OrbModifierType modifierType;

    public List<string> categoriesToUnlock;
    // Constructor
    public PerkOrbsModifierRuntime(OrbsModifierSO perkSO) {
        perkName = perkSO.perkName;
        perkDescription = perkSO.perkDescription;
        icon = perkSO.icon;
        increment = perkSO.increment;
        modifierType = perkSO.modifierType;
        categoriesToUnlock = perkSO.categoriesToUnlock;
    }


    public void ApplyPerk() {
        // TODO Make a utilty class for storing and retrieving paleyrGO and maybe some other things.
        // Orb Manager is on Hero GO.
        OrbManager orbManager = GameObject.FindWithTag("Player").GetComponent<OrbManager>();
        if (orbManager == null) {
            Debug.Log("PERK ORBS MODDIFIER: can't find player go");
            return;
        }

        switch (modifierType) {

            default: Debug.Log("PERK ORBS MOD RUNTIME: modifier type not found");
                break;
            case OrbModifierType.ActivatePerk:
                // set isAvailable=true on other categories
                foreach (string catName in categoriesToUnlock) {
                    PerkManager.Instance.EnableCategoryByName(catName);
                    Debug.Log($"Orb Activator: activated {catName} category.");
                }
                orbManager.StartOrbs();
                break;
            case OrbModifierType.OrbsCountMod:
                orbManager.IncreaseNumberOfOrbsByOne();
                break;
            case OrbModifierType.OrbDamageMod:
                orbManager.IncreaseOrbDamageBy(increment);
                break;
            case OrbModifierType.MaxHitsMod:
                orbManager.IncreaseOrbMaxHitsBy();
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
