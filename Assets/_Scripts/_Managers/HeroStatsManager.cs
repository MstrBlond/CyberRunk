using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class will manage player stats and Weapons' stats by adding passive perks. Will work with helth system and base gun classes in gunpoints.
/// </summary>

public class HeroStatsManager : MonoBehaviour {

    public static HeroStatsManager Instance;

    private List<WeaponDataRuntime> weaponDatas = new();

    [Tooltip("Add gunpoints here")]
    public GunHoldingPoint[] gunHoldingPoints;

    // This is needed to modify weapons from Perks
    public List<WeaponDataRuntime> WeaponDatas { get => weaponDatas; private set => weaponDatas = value; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(gameObject);
        }
    }

    private void OnEnable() {

        StartCoroutine(WaitAndSubscribe());

    }

    private void WeaponManager_onWeaponEquipped() {
        InitializeWeaponDatas();
    }

    private void InitializeWeaponDatas() {
        WeaponDatas.Clear();
        foreach (GunHoldingPoint gunHoldingPoint in gunHoldingPoints) {

            if (gunHoldingPoint.GetBaseGun() != null) {

                WeaponDatas.Add(gunHoldingPoint.GetBaseGun().GetWeaponDataRuntime());
                Debug.Log("HERO STATS MANAGER: WeaponData initialized: " + gunHoldingPoint.GetBaseGun().GetWeaponDataRuntime());
            }
        }
    }


    private IEnumerator WaitAndSubscribe() {
        // Wait until the WeaponManager is present
        while (WeaponManager.Instance == null) {
            yield return null; // wait a frame
        }

        // Now Instance is non-null, we can safely do:
        WeaponManager.Instance.OnWeaponEquipped += WeaponManager_onWeaponEquipped;
        
    }


    private void OnDisable() {

        WeaponManager.Instance.OnWeaponEquipped -= WeaponManager_onWeaponEquipped;

    }

    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }
    }
}
