using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerkKnivesModifierRuntime : IPerk {

    private string perkName;
    private string perkDescription;
    private Sprite icon;

    private int increment;
    public KnivesModifierType modifierType;
    public List<string> categoriesToUnlock;
    // Constructor

    public PerkKnivesModifierRuntime(KnivesmodifierSO perkSO) {
        perkName = perkSO.perkName;
        perkDescription = perkSO.perkDescription;
        icon = perkSO.icon;
        increment = perkSO.increment;
        modifierType = perkSO.modifierType;
        categoriesToUnlock = perkSO.categoriesToUnlock;
    }

    public void ApplyPerk() {
        KnivesManager knivesManager = GameObject.FindWithTag("Player").GetComponent<KnivesManager>();
        if (knivesManager == null)
        {
            Debug.Log("PERK KNIVES MODDIFIER: can't find player go");
            return;
        }

        switch (modifierType) {
            default:
                Debug.Log("PERK KNIVES MOD RUNTIME: modifier type not found");
                break;

            case KnivesModifierType.ActivatePerk:
                // set isAvailable=true on other categories
                foreach (string catName in categoriesToUnlock) {
                    PerkManager.Instance.EnableCategoryByName(catName);
                    Debug.Log($"Knives Activator: activated {catName} category.");
                }
                knivesManager.ActivatePerk();
                break;

            case KnivesModifierType.CountMod:
                knivesManager.IncreaseNumberOfKnives(increment);
                break;
            case KnivesModifierType.DamageMod:
                knivesManager.IncreaseDamage(increment);
                break;
            case KnivesModifierType.PenetrationCountMod:
                knivesManager.IncreasePenetration(increment);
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
