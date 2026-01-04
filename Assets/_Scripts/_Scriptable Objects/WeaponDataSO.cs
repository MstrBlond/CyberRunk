using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapons/WeaponData")]

public class WeaponDataSO : ScriptableObject {

    [Header("Basic values")]
    public string weaponName;
    [Tooltip("Shots per second")]
    public float baseFireRate; // shots per second
    public int baseDamageMin;
    public int baseDamageMax;
    [Tooltip("Multiplier of baseDamageMax")]
    public float baseCrititcalDmg; 
    public float criticalChance;
    public float range;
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

}
