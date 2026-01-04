using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class OrbManager : MonoBehaviour {

    [Header("Orb Manager Settings")]
    [SerializeField] private Sprite perkIcon;
    [SerializeField] private GameObject orbPrefab;
    [SerializeField] private int orbCount;
    [SerializeField] private float orbitRadius;

    [SerializeField] private int minOrbCount;
    [SerializeField] private int maxOrbCount;

    [Header("Orb timers settings")]
    [SerializeField] private float orbCooldown;
    [SerializeField] private float orbsLifeTime;

    [Header("Orb Settings")]
    [SerializeField] private int maxHits;
    [SerializeField] private int damagePerHit;

    private Transform hero;

    private List<Orb> activeOrbs = new();

    private enum OrbState { Inactive, Active, Cooldown}

    private float timer = 0f;
    private float nextActionTime = 0f;

    private OrbState currentState = OrbState.Inactive;


    public event Action<float> OnCoolDownProgressChanged;
    public event Action<Sprite> OnPerkFirstActivated;
    

    private bool isPerkActive = false;

    private void Awake() {
        // Orb manager is on Hero gameObject
        hero = GetComponent<Transform>();
    }

    private void Update() {
       
        timer += Time.deltaTime;

        switch (currentState) {
            case OrbState.Inactive:

                break;

            case OrbState.Active:
                // If reached the time limit

                if (timer >= nextActionTime) {
                    ClearOrbs();
                    currentState = OrbState.Cooldown;
                    timer = 0f;
                    nextActionTime = orbCooldown;
                }
                break;

            case OrbState.Cooldown:
                // If finished the cooldown
                OnCoolDownProgressChanged?.Invoke(timer/nextActionTime);
                if (timer >= nextActionTime) {
                    // Spawn orbs again
                    SpawnOrbs();
                    currentState = OrbState.Active;
                    timer = 0f;
                    nextActionTime = orbsLifeTime;
                }

                break;
        }

    }

    public void StartOrbs() {
        if (!isPerkActive) {
            // Perk is activated for the first time.
            // Here we add visual icon to the active perks panel.
            OnPerkFirstActivated?.Invoke(perkIcon);
            isPerkActive = true; 
        }
        SpawnOrbs();
        currentState = OrbState.Active;
        timer = 0f;
        nextActionTime = orbsLifeTime;
    }

    private void SpawnOrbs() {
        ClearOrbs();

        for (int i = 0; i < orbCount; i++) {
            float angle = 2 * Mathf.PI * i / orbCount;
            Vector2 spawnPos = (Vector2)hero.position + new Vector2(Mathf.Cos(angle)*orbitRadius, Mathf.Sin(angle) * orbitRadius);

            GameObject orbGO = Instantiate(orbPrefab, spawnPos, Quaternion.identity, hero);
            Orb orb = orbGO.GetComponent<Orb>();
            orb.SetManager(this);
            orb.Init(i, orbCount, maxHits, damagePerHit);
            activeOrbs.Add(orb);
        }

        FunctionTimer.Create(ClearOrbs, orbsLifeTime); //Orbs will be stopped after some time anyway.
    }
    
    public void OnOrbDepleted(Orb orb) {
        // орб сгорел по лимиту урона. отключаем его и начинаем кулдаун...
        orb.gameObject.SetActive(false);
        //FunctionTimer.Create(SpawnOrbs, orbCooldown);
    }

    private void ClearOrbs() {
        foreach (var orb in activeOrbs) {
            if (orb != null) {
                Destroy(orb.gameObject);
            }
        }
        activeOrbs.Clear();
        
    }

    public Transform GetHeroTransform() {
        return hero.transform;
    }


    // MODIFICATIONS

    public void IncreaseNumberOfOrbsByOne() {
        orbCount++;
        orbCount = Mathf.Clamp(orbCount, minOrbCount, maxOrbCount);
        StartOrbs();
    }

    public void IncreaseOrbDamageBy(int increment) {
        damagePerHit += increment;
        StartOrbs();
    }

    public void IncreaseOrbMaxHitsBy(int increment = 2) {
        maxHits += increment;
        StartOrbs();
    }
}
