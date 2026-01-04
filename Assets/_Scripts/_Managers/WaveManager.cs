using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour {

    [Header("Spawn Settings")]
    [SerializeField] private List<Transform> spawnZones;
    [Tooltip("time between waves")]
    [SerializeField] private float waveInterval;
    [SerializeField] private int maxEnemiesOnScene;

    [Header("Wave Settings")]
    [SerializeField] private int basicEnemiesPerWave;
    [Tooltip("delay between enemies spawn")]
    [SerializeField] private float enemySpawnDelay;
    [SerializeField] private float waveStartDelay;
    //[Tooltip("if reaches this number will spawn next wave immidiately")]
    //[SerializeField] private int minEnemiesOnScene;

    [Header("Level Timer Settings")]
    [SerializeField] private float levelDuration;
    [SerializeField] private GameObject finalBossPrefab;

    [Header("Enemy Pool Refs")]
    [SerializeField] private List<GameObject> enemiesPrefabs;
    [SerializeField] private int poolSize = 30;

    private float levelTimer;
    private bool spawningActive = true;

    // Wave logic
    private float waveTimer;
    private int currentWave = 1;
    private bool waveInProgress=false;
    private float enemySpawnTimer;
    private int enemiesSpawnedInWave;

    private List<GameObject> enemyPool;
    private List<GameObject> activeEnemies = new List<GameObject>();


    private void Awake() {
        InitializePool();
    }

    private void InitializePool() {
        enemyPool = new List<GameObject>(poolSize);
        for (int i = 0; i < poolSize; i++)
        {
            GameObject e = Instantiate(enemiesPrefabs[Random.Range(0, enemiesPrefabs.Count)]);
            enemyPool.Add(e);
            e.SetActive(false);
            
        }
    }

    private void Start() {
        levelTimer = levelDuration;
        waveTimer = 3f;
    }

    private void Update() {
        if (!spawningActive) return;

        levelTimer -= Time.deltaTime;
        if (levelTimer <= 0) {
            // End of level, Spawn the boss
            spawningActive = false;
            SpawnFinalBoss();
            return;
        }

        // Wave is about toi start

        if (!waveInProgress) {
            waveTimer -= Time.deltaTime;

            if (waveTimer <= 0) {
                // begin the wave
                waveInProgress = true;
                enemiesSpawnedInWave = 0;
                enemySpawnTimer = 0f;

            }
        } else {
            HandleWaveSpawning();
        }
    }

    /// <summary>
    /// Spawns enemies in the current wave, with a small delay between spawns,
    /// and stops the wave when we reach enemiesPerWave or the scene is full.
    /// </summary>
    
    private void HandleWaveSpawning() {
        enemySpawnTimer -= Time.deltaTime;
        if (enemySpawnTimer <= 0) {
            // check if can spawn more
            if (activeEnemies.Count < maxEnemiesOnScene && enemiesSpawnedInWave < GetNumberOfEnemiesForWave(currentWave)) {
                SpawnOneEnemy();
                enemySpawnTimer = enemySpawnDelay;
                enemiesSpawnedInWave++;
            }
        }
        // If all enemies in wave are spawned or scene is full
        if (enemiesSpawnedInWave >= GetNumberOfEnemiesForWave(currentWave) || activeEnemies.Count >= maxEnemiesOnScene) {
            // wave done
            waveInProgress = false;
            currentWave++;
            waveTimer = waveInterval;
        }
            
    }

    private void SpawnOneEnemy() {
        GameObject enemyGO = GetFromPool();
        if (enemyGO == null) {
            Debug.Log("WAVE MANAGER: No more pooled enemies available!");
            return;
        }

        // pick random spawn zone
        UnityEngine.Transform zone = spawnZones[Random.Range(0, spawnZones.Count)];

        // get random point at the zone
        Vector2 pos = GetRandomPointInZone(zone);

        // set the enemy up
        enemyGO.transform.position = pos;
        enemyGO.SetActive(true);
        activeEnemies.Add(enemyGO);

        HealthSystem enemyHealthSystem = enemyGO.GetComponent<HealthSystem>();
        enemyHealthSystem.onDieCallback += OnEnemyDie;
    }

    private int GetNumberOfEnemiesForWave(int wave) {
        return basicEnemiesPerWave + wave * 2;
    }

    private void OnEnemyDie(GameObject enemyGO) {
        activeEnemies.Remove(enemyGO);  
        ReturnToPool(enemyGO);
        enemyGO.GetComponent<HealthSystem>().onDieCallback -= OnEnemyDie;
    }

    private void SpawnFinalBoss() {
        // TODO Add logic for spawning final boss
        Debug.Log("WAVE MANAGER: Spawning Final Boss!");
    }

    private GameObject GetFromPool() {
        for (int i = 0; i < enemyPool.Count; i++) {
            if (!enemyPool[i].activeInHierarchy) {
                return enemyPool[i];
            }
        }
        return null; // TODO expand the pool instead
    }

    private void ReturnToPool(GameObject enemyGO) {
        enemyGO.SetActive(false);
    }

    private Vector2 GetRandomPointInZone(UnityEngine.Transform zone) {

        BoxCollider2D box = zone.GetComponent<BoxCollider2D>();
        if (box != null) {
            Vector2 size = box.size;
            Vector2 center = (Vector2)zone.position + box.offset;

            float randX = Random.Range(center.x - size.x*0.5f, center.x + size.x * 0.5f);
            float randY = Random.Range(center.y - size.y * 0.5f, center.y + size.y * 0.5f);

            return new Vector2(randX, randY);
        }
        Debug.Log("Zone " + zone.name +" doesn't have box collider 2D!");
        return zone.position;
    }

}
