using UnityEngine;

[CreateAssetMenu(fileName = "NewUnit", menuName = "Units/UnitData")]

public class UnitDataSO : ScriptableObject {

    public string unitName;
    public int maxHealthAmountMax;
    public bool isIndestructable = false;
    public float pullDropsDistance;
    public int xpReward;

    public float speed;

    public int meleeDamage;
    public float baseAimingRange;
    public float radiusOfSight; //Used for AI pathfinding

    public int thicknessLayers = 1;

    public ParticleSystem bloodParticles;
    public GameObject meleeAttackVFX;

    public bool isHero;
}
