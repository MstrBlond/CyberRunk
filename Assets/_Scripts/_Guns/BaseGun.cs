using UnityEngine;

public abstract class BaseGun : MonoBehaviour {

    //[SerializeField] protected HeroStats heroStats;
    protected UnitDataHolder unitDataHolder;
    [Header("Gun Settings")]
    [SerializeField] protected InventoryItemSO inventoryItemSO;
    protected WeaponDataSO weaponDataSO;
    protected WeaponDataRuntime weaponDataRuntime;
    [SerializeField] protected Transform firePoint;
    protected LayerMask targetLayerMask;
    protected LayerMask hittableLayerMask;
    [SerializeField] protected GameObject bulletTrailPrefab;
    protected float targetCheckInterval = 0.2f;

    [Header("Aiming Settings")]
    [Tooltip("Threshold for aiming")]
    protected Transform aimingCircleTransform;

    [SerializeField] protected GameObject targetMarker;

    protected Vector2 lastTargetImpactPosition;

    protected GameObject currentTargetMarker; // HACK Remove it later

    protected float lastFireTime;
    protected float lastTargetCheckTime = 0f;
    protected Transform target;

    protected bool isFirstFrame = true;

    protected virtual void Awake() {
        unitDataHolder = GetComponentInParent<UnitDataHolder>();
        aimingCircleTransform = unitDataHolder.transform;
        InitializeWeaponData();
    }

    protected void OnEnable() {
            //Debug.Log("OnEnable Performed ... ");
        if (unitDataHolder.unitDataSO.isHero) {
            AimingCircleEvents.OnAimingCircleInitialized += OnAimingCircleInitialized;
            AimingCircleEvents.ReplayLastAimingCircle(OnAimingCircleInitialized);
            //Debug.Log("OnAimingCircleInitialized Performed ... ");
        }
    }

    protected virtual void Start() {

        //  heroStats = GameObject.FindWithTag("Player").GetComponent<HeroStats>();
       if (!unitDataHolder.unitDataSO.isHero) aimingCircleTransform = unitDataHolder.transform;
        //Debug.Log(this.name + " gun Start performed");
    }
    // FIXME it doesn't work for enemies' guns. make seperate class for enemies or adopt it

    private bool weaponDataInitialized = false;

    private void InitializeWeaponData() {
        if (weaponDataInitialized) return;
        if (inventoryItemSO.Details is WeaponDataSO)
        {
            weaponDataSO = (WeaponDataSO)inventoryItemSO.Details;

            weaponDataRuntime = new WeaponDataRuntime(weaponDataSO);

            targetLayerMask = weaponDataRuntime.targetLayerMask;
            hittableLayerMask = weaponDataRuntime.hittableLayerMask;

            weaponDataInitialized = true;

        }
        else
        {
            Debug.LogWarning("inventoryItemSO.Details doesn't have weaponDataSO");
        }
    }
    
    protected virtual void Update() {

        
        if (isFirstFrame) {
            InitializeWeaponData();
            isFirstFrame = false;
        }

        if (Time.time - lastTargetCheckTime >= targetCheckInterval) {

            FindTarget();
            lastTargetCheckTime = Time.time;
        }

        AimAtTarget(target);

        if (target != null && CanShoot() && isAimedAtTarget()) {
            Fire();
        }
    }

    //protected void CheckAimingCirlce() {
    //    if (aimingCircle == null) {
    //        aimingCircle = n
    //    }
    //}

    protected virtual void FindTarget() {

        Collider2D[] potentialTargets = Physics2D.OverlapCircleAll(aimingCircleTransform.position, unitDataHolder.unitDataSO.baseAimingRange, targetLayerMask);

        //Debug.Log("aimingCircleTransform for " + this.name + " is " + aimingCircleTransform);

        Transform closetTarget = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D collider in potentialTargets)
        {

            float distance = Vector2.Distance(transform.position, collider.transform.position);
            if (distance < closestDistance)
            {
                closetTarget = collider.transform;
                closestDistance = distance;
            }
        }
        target = closetTarget;
        if (currentTargetMarker != null) Destroy(currentTargetMarker);
        //if (target != null)
        //{
        //    currentTargetMarker = Instantiate(targetMarker, target.position, Quaternion.identity);
        //}

    }

    protected virtual void AimAtTarget(Transform target) {
        // rotate gun towards the target

        if (target == null) return;

        Vector2 direction = target.position - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * weaponDataRuntime.rotationSpeed);

        
    }

    protected virtual bool isAimedAtTarget() {
        // Checks if gun is pointed at target
        // TODO Add check if enemy is not too close, in that case use meele weapon
        if (target == null) return false;

        Vector2 directionToTarget = target.position - firePoint.position;
        float angleToTarget = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
        float currentGunAngle = transform.rotation.eulerAngles.z;

        return Mathf.Abs(Mathf.DeltaAngle(currentGunAngle, angleToTarget)) < weaponDataRuntime.aimingAngleThreshold;
    }

    protected virtual bool CanShoot() {

        return Time.time - lastFireTime >= 1f / weaponDataRuntime.BaseFireRate;

    }

    protected abstract void Fire();

    protected void ShootRaycast(Vector2 direction) {
        int hitTargets = 0;

        lastTargetImpactPosition = (Vector2)firePoint.position + direction.normalized * weaponDataRuntime.Range;

        RaycastHit2D[] hits = Physics2D.RaycastAll(firePoint.position, direction, weaponDataRuntime.Range, hittableLayerMask);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != null)
            {
                // TODO add statement for hitting barricade, a GO with barricade empty script, when hit hitTargets +=10

                // Hit something
                hitTargets += hit.collider.GetComponentInParent<UnitDataHolder>().unitDataSO.thicknessLayers;
                lastTargetImpactPosition = hit.point;

                IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable != null)
                {
                    // Hit enemy
                    damageable.TakeDamage(weaponDataRuntime.GetDamage(out bool isCritical), hit.point, isCritical);

                }
                if (hitTargets >= weaponDataRuntime.baseMaxTargetsPierce)
                {
                    break;
                }
            }
        }
    }

    protected void FireVisuals()
    {
        BulletTrail bulletTrail = Instantiate(bulletTrailPrefab, firePoint.position, Quaternion.identity).GetComponent<BulletTrail>();

        if (bulletTrail != null)
        {
            bulletTrail.ShowTrail(firePoint.position, lastTargetImpactPosition);
        }
    }

    protected void FireSound()
    {
        if (weaponDataRuntime.fireSounds != null && SoundManager.Instance)
        {
            SoundManager.Instance.PlaySFX(weaponDataRuntime.fireSounds);
        }
    }

    // TODO Add all methods to get gun's parameters and upgraded parameters



    //protected virtual void OnDrawGizmosSelected()
    //{
    //    // Draw range for debugging
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(transform.position, heroStats.baseAimingRange);
    //}
    protected void OnAimingCircleInitialized(AimingCircle obj) {
        //Debug.Log("OnAimingCircleInitialized Performed. Recieved object is ... " + obj.name);
        aimingCircleTransform = obj.transform;
    }

    protected void OnDisable() {
        if (unitDataHolder.unitDataSO.isHero) {
            AimingCircleEvents.OnAimingCircleInitialized -= OnAimingCircleInitialized;
        }
    }

    public WeaponDataRuntime GetWeaponDataRuntime() {
        return weaponDataRuntime;
    }
}
