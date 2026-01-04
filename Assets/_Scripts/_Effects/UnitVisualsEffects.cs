using UnityEngine;

public class UnitVisualsEffects : MonoBehaviour {

    private HealthSystem healthSystem;

    private UnitDataSO unitDataSO;
    private float particlesGOLifeTime = 1.5f;
    private Vector3 damagePopupOffset;

    private void Awake() {
        unitDataSO = GetComponent<UnitDataHolder>().unitDataSO;
        healthSystem = GetComponent<HealthSystem>();
        damagePopupOffset = new Vector3(0, 0, 1);
    }

    private void OnEnable() {
        healthSystem.onDamaged += OnDamaged;
        healthSystem.onHealed += OnHealed;
    }

    private void OnHealed(int healing, bool showPopup) {
        // Because walls are indestructable
        if (!unitDataSO.isIndestructable && showPopup) {
            DamagePopupManager.Instance.ShowHeal(this.transform.position + damagePopupOffset, healing);
        }    }

    private void OnDamaged(int damage, Vector2 impactPoint, bool isCritical) {
        TriggerBloodEffect(impactPoint);
        // Because walls are indestructable
        if (!unitDataSO.isIndestructable) {
            DamagePopupManager.Instance.ShowDamage(this.transform.position + damagePopupOffset, damage, isCritical);
        }
    }

    // TODO make more blood if isCritical
    private void TriggerBloodEffect(Vector2 impactPoint)
    {
        if (unitDataSO.bloodParticles != null)
        {
            ParticleSystem particles = Instantiate(unitDataSO.bloodParticles, impactPoint, Quaternion.identity);
            particles.Play();
            Destroy(particles.gameObject, particlesGOLifeTime);
        }

    }



    private void OnDisable() {
        healthSystem.onDamaged -= OnDamaged;
    }
}
