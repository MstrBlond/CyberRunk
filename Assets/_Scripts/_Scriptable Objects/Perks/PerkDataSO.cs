using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public enum PerkType
{
    Shield,
    WeaponModifier,
    HeroModifier,
    OrbsModifier,
    KnivesModifier,
}

public abstract class PerkDataSO : ScriptableObject {
    [Header("General perk Info")]
    public PerkType perkType;
    public string perkName;
    public string perkDescription;
    public Sprite icon;
    public int perkLevel;

}
