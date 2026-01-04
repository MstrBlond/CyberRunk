using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orb : MonoBehaviour {

    private OrbManager orbManager;

    private int maxHits;
    private int damagePerHit;

    private Transform heroTransform;
    private int hitsDone = 0;

    public void SetManager(OrbManager manager) {
        orbManager = manager;
        heroTransform = orbManager.GetHeroTransform();
        if (heroTransform == null) {
            Debug.Log("ORB: hero Transform hasn't been assigned");

        }
    }


    private void Update() {
        float angleSpeed = 100f;
        transform.RotateAround(heroTransform.position, Vector3.forward, angleSpeed*Time.deltaTime);
        transform.rotation = Quaternion.identity;
    }

    public void Init(int i, int orbCount, int maxHits, int damagePerHit) {
        this.maxHits = maxHits;
        this.damagePerHit = damagePerHit;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        // TODO implement damaging enemies logic here!

        if (collision.GetComponentInParent<IDamageable>() != null) {
            IDamageable damagable = collision.GetComponentInParent<IDamageable>();
            damagable.TakeDamage(damagePerHit, collision.transform.position, false);
            hitsDone++;
            if (hitsDone >= maxHits) {
                orbManager.OnOrbDepleted(this);
            }
        }
    }

    public void ResetOrb() {
        hitsDone = 0;
    }
}
