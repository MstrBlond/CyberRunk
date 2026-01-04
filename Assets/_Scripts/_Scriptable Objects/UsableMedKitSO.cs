using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Usables/MedKit")]

/// <summary>
/// used as DetailsSO for Usable MedKits
/// </summary>


public class UsableMedKitSO : ScriptableObject {

    private GameObject player;
    public int healAmount;
    public bool healFull;
    public float rechargeTime;

    
}
