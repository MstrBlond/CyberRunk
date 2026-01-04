using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMelee : MonoBehaviour {

    private UnityEngine.Transform target;

    private float attackRange= 1.8f;
    private float attackInterval = 1f;
    private int attackDamage;
    private float lastAttackTime;

    private UnitDataHolder unitDataHolder;

    private void Awake() {
        unitDataHolder = GetComponent<UnitDataHolder>();
    }
    private void Start() {
        attackDamage = unitDataHolder.unitDataSO.meleeDamage;
        target = GameObject.FindWithTag("Player").transform;
    }

    private void Update() {
        if (target == null) return;
        float distanceToTarget = Vector2.Distance(transform.position, target.position);

        if (distanceToTarget <= attackRange && Time.time > lastAttackTime + attackInterval) {
            MeleeAttack();
        }
    }

    private void MeleeAttack() {
        lastAttackTime = Time.time;
        if (target.TryGetComponent(out HealthSystem targetHealthSystem)) {
            targetHealthSystem.TakeDamage(attackDamage, target.transform.position, false);
        }

        if (unitDataHolder.unitDataSO.meleeAttackVFX != null) {
            CreateAttackEffect();
        }
    }

    private void CreateAttackEffect() {

    }
}
