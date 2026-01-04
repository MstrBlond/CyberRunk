using UnityEngine;

public class Gun_Shotgun : BaseGun {

    protected override void Fire() {

        Vector2 baseDirection = firePoint.right.normalized;
        int pelletsToFire = weaponDataRuntime.numberOfPellets;
        float angleSpread = weaponDataRuntime.spreadAngle;

        // shoot for each pellet

        for (int i = 0; i < pelletsToFire; i++) {
            // get ramndom angle in spread
            float randomAngle = Random.Range(-angleSpread*0.5f, angleSpread*0.5f);

            Vector2 pelletDir = RotateVector(baseDirection, randomAngle);
            ShootRaycast(pelletDir);
            FireVisuals();
        }

        FireSound();
        lastFireTime = Time.time;

    }

    //private void ShootRaycast(Vector2 direction) {
    //    int hitTargets = 0;
        
    //    lastTargetImpactPosition = (Vector2)firePoint.position +  direction.normalized * weaponDataSO.range;

    //    RaycastHit2D[] hits = Physics2D.RaycastAll(firePoint.position, direction, weaponDataSO.range, hittableLayerMask);
    //    foreach (RaycastHit2D hit in hits)
    //    {
    //        if (hit.collider != null)
    //        {
    //            // TODO add statement for hitting barricade, a GO with barricade empty script, when hit hitTargets +=10

    //            // Hit something
    //            hitTargets += hit.collider.GetComponentInParent<UnitDataHolder>().unitDataSO.thicknessLayers;
    //            lastTargetImpactPosition = hit.point;

    //            IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
    //            if (damageable != null)
    //            {
    //                // Hit enemy
    //                damageable.TakeDamage(weaponDataSO.GetDamage(), hit.point);

    //            }
    //            if (hitTargets >= weaponDataSO.baseMaxTargetsPierce)
    //            {
    //                break;
    //            }
    //        } 
    //    }
        
    //}

    private Vector2 RotateVector(Vector2 dir, float angleDeg) {
        float rad = angleDeg * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        return new Vector2(
            dir.x * cos - dir.y * sin,
            dir.x * sin + dir.y * cos);
    }

    //private void FireVisuals() {
    //    BulletTrail bulletTrail = Instantiate(bulletTrailPrefab, firePoint.position, Quaternion.identity).GetComponent<BulletTrail>();

    //    if (bulletTrail != null)
    //    {
    //        bulletTrail.ShowTrail(firePoint.position, lastTargetImpactPosition);
    //    }
    //}

    //private void FireSound()
    //{
    //    if (weaponDataSO.fireSounds != null && SoundManager.Instance)
    //    {
    //        SoundManager.Instance.PlaySFX(weaponDataSO.fireSounds);
    //    }
    //}

}
