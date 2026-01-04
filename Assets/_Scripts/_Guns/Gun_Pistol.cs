using UnityEngine;

public class Gun_Pistol : BaseGun {

    protected override void Fire() {

        Vector2 direction = firePoint.right.normalized;
        Vector2 inaccurateDir = GetInaccurateDirection(direction);
        ShootRaycast(inaccurateDir);
        FireVisuals();
        FireSound();

        lastFireTime = Time.time;

        //int hitTargets = 0;

        //lastTargetImpactPosition = (Vector2)firePoint.position + inaccurateDir.normalized * weaponDataSO.range;

        //RaycastHit2D[] hits = Physics2D.RaycastAll(firePoint.position, inaccurateDir, weaponDataSO.range, hittableLayerMask);

        //foreach (RaycastHit2D hit in hits)
        //{
        //    if (hit.collider != null)
        //    {
        //        // TODO add statement for hitting barricade, a GO with barricade empty script, when hit hitTargets +=10

        //        // Hit something
        //        hitTargets += hit.collider.GetComponentInParent<UnitDataHolder>().unitDataSO.thicknessLayers;
        //        lastTargetImpactPosition = hit.point;

        //        IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
        //        if (damageable != null)
        //        {
        //            // Hit enemy
        //            damageable.TakeDamage(weaponDataSO.GetDamage(), hit.point);

        //        }
        //        if (hitTargets >= weaponDataSO.baseMaxTargetsPierce)
        //        {
        //            break;
        //        }
        //    }
        //}
        // TODO Add visual effects and sounds for damaging


    }

    private Vector2 GetInaccurateDirection(Vector2 direction) {
        float inaccuracyAngle = 20f; // TODO Through WeaponSO
        float randomAngle = Random.Range(-inaccuracyAngle * 0.5f, inaccuracyAngle * 0.5f);
        float rad = randomAngle * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        return new Vector2(
        direction.x * cos - direction.y * sin,
        direction.x * sin + direction.y * cos
        );
    }
    // TODO put this in base class
    //private void FireVisuals() {
    //    BulletTrail bulletTrail = Instantiate(bulletTrailPrefab, firePoint.position, Quaternion.identity).GetComponent<BulletTrail>();

    //    if (bulletTrail != null) {
    //        bulletTrail.ShowTrail(firePoint.position, lastTargetImpactPosition);
    //    }
    //}

    //private void FireSound() {
    //    if (weaponDataSO.fireSounds != null && SoundManager.Instance) {
    //        SoundManager.Instance.PlaySFX(weaponDataSO.fireSounds);
    //    }
    //}
}
