using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthRegenSystem : MonoBehaviour {

    private HealthSystem healthSystem;
    [SerializeField] private float timerMax;
    private float timer;
    [SerializeField] private int healAmount;

    public bool isHealing = true;

    private void Start() {
        healthSystem = GetComponent<HealthSystem>();
        if (healthSystem != null) {
            healthSystem.SetHealthRegenSysetem(this);
        }
    }

    private void Update() {
        if (healthSystem == null) {
            Debug.Log("HEALTH REGEN SYSTEM: health system hasn't been assigned.");
            return;
        }

        Heal();
    }
    private void Heal() {
        if (isHealing && !healthSystem.IsFullHealth()) { 
            if (timer >= timerMax) {
                healthSystem.Heal(healAmount);
                timer = 0f;
            } else {
                timer += Time.deltaTime;
            }
        }
    }

    public void DecreaseRegenDelayBy(float decrement) {
        timerMax -= decrement;
        timerMax = Mathf.Clamp(timerMax, 0.1f, 3);
    }

}
