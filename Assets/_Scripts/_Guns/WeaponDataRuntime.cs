using UnityEngine;

[System.Serializable]

public class WeaponDataRuntime {

    private float baseFireRate; // shots per second
    public int baseDamageMin;
    public int baseDamageMax;
    public float baseCrititcalDmg;
    public float criticalChance;
    private float range;
    public bool isTwoHanded;

    [Header("Ammo")]
    public int baseMagazineAmmo;
    public float baseReloadTime;
    public int baseMaxTargetsPierce; // to pierce through enemies

    [Header("Aiming")]
    //public float angleOfInaccuracy; // angle of inaccurate shot
    public float aimingAngleThreshold; // in degrees
    public float rotationSpeed;
    public LayerMask targetLayerMask;
    public LayerMask hittableLayerMask;

    [Header("Shotguns")]
    public int numberOfPellets;
    public float spreadAngle;

    [Header("Visuals and Audio")]
    public AudioClip[] fireSounds;

    // These fields not setup from WeaponDataSO
    private float damageMultiplier = 1f;
    private float rangeMultiplier = 1f;
    private float firerateMultiplier = 1f;

    public float Range { get => range * rangeMultiplier; private set => range = value; }
    public float BaseFireRate { get => baseFireRate * firerateMultiplier; private set => baseFireRate = value; }



    public int GetDamage(out bool isCritical) {
        isCritical = false;
        if (Random.Range(0, 100) <= criticalChance) {
            isCritical = true;
            return Mathf.RoundToInt(baseDamageMax * baseCrititcalDmg);
        }
        return Mathf.RoundToInt(Random.Range(baseDamageMin * damageMultiplier, baseDamageMax * damageMultiplier));
    }

    

    //              --- Weapon modifications ---

    public void IncreaseDamageMultiplier(float increment) {
        damageMultiplier += increment;
    }

    public void IncreaseBaseDamage(int amount) {
        baseDamageMax += amount;
        baseDamageMin += amount;
        if (baseDamageMax < 0) baseDamageMax = 0;
        if (baseDamageMin < 0) baseDamageMin = 0;
    }

    public void IncreaseBaseFireRate(float amount) {
        firerateMultiplier += amount;
    }

    public void IncreaseCriticalDamage(float amount) {
        baseCrititcalDmg += amount;
    }

    public void IncreaseCriticalChance(float amount) {
        criticalChance += amount;
    }

    public void IncreaseRange(float amount) {
        rangeMultiplier += amount;
    }








    // Constructor
    public WeaponDataRuntime(WeaponDataSO weaponData) {

        this.BaseFireRate = weaponData.baseFireRate;
        this.baseDamageMin = weaponData.baseDamageMin;
        this.baseDamageMax = weaponData.baseDamageMax;
        this.baseCrititcalDmg = weaponData.baseCrititcalDmg;
        this.criticalChance = weaponData.criticalChance;
        this.Range = weaponData.range;
        this.isTwoHanded = weaponData.isTwoHanded;
        this.baseMagazineAmmo = weaponData.baseMagazineAmmo;
        this.baseReloadTime = weaponData.baseReloadTime;
        this.baseMaxTargetsPierce = weaponData.baseMaxTargetsPierce;
        this.aimingAngleThreshold = weaponData.aimingAngleThreshold;
        this.rotationSpeed = weaponData.rotationSpeed;
        this.targetLayerMask = weaponData.targetLayerMask;
        this.hittableLayerMask = weaponData.hittableLayerMask;

        this.numberOfPellets = weaponData.numberOfPellets;
        this.spreadAngle = weaponData.spreadAngle;

        this.fireSounds = weaponData.fireSounds;
        damageMultiplier = 1f;
    }
}
