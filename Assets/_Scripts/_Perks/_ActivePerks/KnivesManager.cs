using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnivesManager : MonoBehaviour {

    [Header("Knives settings")]
    [SerializeField] private GameObject knifePrefab;
    [SerializeField] private int knifeDamage;
    [SerializeField] private float knifeSpeed = 10f;
    [SerializeField] private int knifePenetration = 3;
    [SerializeField] private float spawnInterval = 0.5f;
    [SerializeField] private float pushDistance = 2f;
    [SerializeField] private int numberOfKnives = 3;
    [SerializeField] private float autoAimRadius;
    [SerializeField] LayerMask enemyHitBoxLayerMask;

    [Header("Active Perk Timing")]
    //[SerializeField] private float perkDuration = 10f;
    [SerializeField] private float cooldownDuration = 5f;

    private float spawnTimer;
    private bool isActive = false;
    private bool isOnCooldown = false;
    //TODO make an enum switch
    
    private float cooldownTimer;
    private int knivesRemaining = 0;

    private void Update() {

        if (isActive) {
            HandleActiveState();
        } else if (isOnCooldown) {
            HandleCoolDown();
        }

    }

    private void HandleActiveState() {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval) {

            SpawnKnife();
            spawnTimer = 0f;
            knivesRemaining--;

            if (knivesRemaining <= 0) {
                isActive = false;
                isOnCooldown = true;
                cooldownTimer = 0f;
                knivesRemaining = numberOfKnives;
            }
        }
    }

    private void HandleCoolDown() {
        cooldownTimer += Time.deltaTime;
        if (cooldownTimer >= cooldownDuration) {
            isOnCooldown = false;
            isActive = true;
            spawnTimer = 0f;
        }
    }

    private void SpawnKnife() {
        // Add if to aim at enemies at range or if no enemies at random direction

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, autoAimRadius, enemyHitBoxLayerMask);
        List<Vector2> targetsPos = new();
        foreach (var h in hits) {
            if (h.GetComponentInParent<Enemy>() != null) {
                targetsPos.Add(h.transform.position);
            }
        }

        if (targetsPos.Count == 0)
        {
            ThrowKnifeAtDir(Random.insideUnitCircle.normalized);
            return;
        } else {
            // Pick 1 collider randomly
            int idx = Random.Range(0, targetsPos.Count);
            //Transform target = targetsPos[idx].transform;
            Vector2 dir = (targetsPos[idx] - (Vector2)transform.position).normalized;
            ThrowKnifeAtDir(dir);
        }

       
    }

    private void ThrowKnifeAtDir(Vector2 dir) {
        //float angle = Random.Range(0f, 360f);
        //float rad = angle * Mathf.Deg2Rad;
        //Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;

        var knifeGO = Instantiate(knifePrefab, transform.position, Quaternion.identity);
        knifeGO.GetComponent<Knife>().Initialize(dir, knifeDamage, knifeSpeed, knifePenetration, pushDistance);
    }

    public void ActivatePerk() {
        // This will happen only once in the beginning
        if (!isActive && !isOnCooldown) {
            isActive = true;
            spawnTimer = 0f;
            knivesRemaining = numberOfKnives;
        }

    }


    // MODIFICATIONS

    public void IncreasePenetration(int increment) {
        knifePenetration += increment;
    }

    public void IncreaseDamage(int increment) {
        knifeDamage += increment;
    }

    public void IncreaseNumberOfKnives(int increment) {
        numberOfKnives += increment;
    }
}
