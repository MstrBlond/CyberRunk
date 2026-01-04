using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class PerkCategory {

    [SerializeField] private string categoryName;
    [Tooltip("Setup perks to initialize them")]
    [SerializeField] List<PerkDataSO> perksSO; //perksSO needed for first initialization

    [HideInInspector]
    public List<IPerk> perks; // initialized and used in game

    [SerializeField] private bool isSpecialCategory = false;
    [SerializeField] private bool isAvailable = true;

    private int nextPerkToUse; // Starts with 0, increases each time perk from this category is chosen. Perks have to be stored in order

    public bool IsAvailable { get => isAvailable; private set => isAvailable = value; }
    public int NextPerkToUse { get => nextPerkToUse; private set => nextPerkToUse = value; }
    public bool IsSpecialCategory { get => isSpecialCategory; private set => isSpecialCategory = value; }

    public void Initialize() {
        
        perks = new List<IPerk>();
        nextPerkToUse = 0;
        foreach (var perkSO in perksSO) {
            // TODO Finish perkRuntime Factory, add all cases fo reach type of perks
            switch (perkSO.perkType)
            {
                default: Debug.Log("No perk type in perkSO");
                    break;

                case PerkType.WeaponModifier:
                    var weaponPerkRuntime = new PerkWeaponModifierRuntime(perkSO as WeaponModifierPerkSO);
                    perks.Add(weaponPerkRuntime);
                    break;

                case PerkType.HeroModifier:
                    var heroStatsPerkRuntime = new PerkPlayerStatsModifierRuntime(perkSO as PlayerStatsModifierPerkSO);
                    perks.Add(heroStatsPerkRuntime);
                    break;

                case PerkType.OrbsModifier:
                    var orbsPerRuntime = new PerkOrbsModifierRuntime(perkSO as OrbsModifierSO);
                    perks.Add(orbsPerRuntime);
                    break;

                case PerkType.KnivesModifier:
                    var knivesPerkRuntime = new PerkKnivesModifierRuntime(perkSO as KnivesmodifierSO);
                    perks.Add(knivesPerkRuntime);
                    break;
            }            
        }        
    }

    public void ChangeAvailability(bool isAvailable) {
        IsAvailable = isAvailable;
    }

    public IPerk GetLowestLevelPerk() {
        if (nextPerkToUse + 1 <= perks.Count) {
            return perks[nextPerkToUse];
        } else {
            Debug.Log($"PERK CATEGORY: {this} cant't get Lowest Level Perk");
            return null;

        }

    }
    public string GetCategoryName() {
        return categoryName;
    }

    public void UpgradePerk() {
        if (nextPerkToUse +1 <perks.Count && perks[nextPerkToUse + 1] != null) {
            nextPerkToUse++;
        } else {
            ChangeAvailability(false);
        }
    }
    
}
