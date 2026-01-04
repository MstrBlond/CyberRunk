using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamageable {

    private UnitDataHolder unitDataHolder;
    
    private int healthAmountMax = 1;
    private int healthAmount;

    private HealthRegenSystem healthRegen;

    public event Action<GameObject> onDieCallback;
    public event Action<int, Vector2, bool> onDamaged;
    //public event EventHandler onDied;
    public event Action<int, bool> onHealed;
    public event EventHandler onHealthAmountMaxChanged;

    public event Action onShieldApplied;
    public event Action onShieldRemoved;

    private bool hasShield = false;
    private int shieldHealth = 0;

    private void Start() {
        unitDataHolder = GetComponent<UnitDataHolder>();
        if (unitDataHolder.unitDataSO != null) {
            healthAmountMax = unitDataHolder.unitDataSO.maxHealthAmountMax;
            HealFull();
        } else {
            Debug.Log(this.name + " Doesn't have UnitDataHolder with attached UnitDataSO");
        }
        
    }

    public void SetHealthRegenSysetem(HealthRegenSystem healthRegenSystem) {
        healthRegen = healthRegenSystem;
    }

    public void DecreaseRegenTimerBy(float decrement) {
        healthRegen.DecreaseRegenDelayBy(decrement);
    }

    public void TakeDamage(int damage, Vector2 impactPoint, bool isCritical) {

        if (!unitDataHolder.unitDataSO.isIndestructable) {

            if (hasShield && shieldHealth > 0) {
                int shieldAbsorb = Mathf.Min(damage, shieldHealth);
                shieldHealth -= shieldAbsorb;
                damage -= shieldAbsorb;
                if (shieldHealth <= 0) {
                    RemoveShield();
                }
                Debug.Log($"Shield absorbs {shieldAbsorb} damage!");
            }
            // No shield, deal damage normally
            if (damage > 0) {
                healthAmount -= damage;
                healthAmount = Mathf.Clamp(healthAmount, 0, healthAmountMax);
            }

       
        }
        onDamaged?.Invoke(damage, impactPoint, isCritical);

        if (IsDead()) {
            //Debug.Log(this.name + " has died!");
            Die();
        }


    }

    public void Heal(int healing) {
        healthAmount += healing;
        healthAmount = Mathf.Clamp(healthAmount, 0, healthAmountMax);

        onHealed?.Invoke(healing, true);
    }

    public void HealFull() {
        int healing = healthAmountMax - healthAmount;
        healthAmount = healthAmountMax;
        onHealed?.Invoke(healing, false);
    }

    public void Die() {
        onDieCallback?.Invoke(gameObject);

        if (!unitDataHolder.unitDataSO.isHero) {
            XPManager.Instance.AddXP(unitDataHolder.unitDataSO.xpReward);
        }
    }

    public void SetHealthAmountMax(int newHealthAmountMax, bool healFull = false) {
        healthAmountMax = newHealthAmountMax;

        onHealthAmountMaxChanged?.Invoke(this, EventArgs.Empty);

        if (healFull) {
            HealFull();
        }
    }


    public void ApplyShield(int shieldAmount) {
        hasShield = true;
        shieldHealth = shieldAmount;
        onShieldApplied?.Invoke();
    }

    public void RemoveShield() {
        hasShield = false;
        onShieldRemoved?.Invoke();
    }


    public bool IsDead() {
        return healthAmount <= 0;
    }

    public bool IsFullHealth() {
        return healthAmount == healthAmountMax;
    }

    public int GetHealthAmount() {
        return healthAmount;
    }

    public int GetHealthAmountMax() {
        return healthAmountMax;
    }

    public float GetHealthAmountNormalized() {
        return (float)healthAmount / healthAmountMax;
    }

    
}
