using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDropBonus : MonoBehaviour {

    private UnitDataSO unitDataSO;
    HealthSystem healthSystem;

    private void Awake() {
        unitDataSO = GetComponent<UnitDataHolder>().unitDataSO;
        healthSystem = GetComponent<HealthSystem>();
        Debug.Log($"ENEMY DROP BONUS: Healthsystem assigned:  {healthSystem}");
        healthSystem.onDieCallback += OnDied;
    }
    

    private void OnDied(GameObject enemy) {
        // Drop stuff here
        Debug.Log("ENEMY DROP BONUS: onDied performed ");
        float xOffset = Random.Range(-0.5f, 0.5f);
        float yOffset = Random.Range(-0.5f, 0.5f);

        Vector2 dropPos = new Vector2(transform.position.x + xOffset, transform.position.y + yOffset);
        DropsPool.Instance.RequestCoin(5, dropPos);


        xOffset = Random.Range(-0.5f, 0.5f);
        yOffset = Random.Range(-0.5f, 0.5f);

        dropPos = new Vector2(transform.position.x + xOffset, transform.position.y + yOffset);
        DropsPool.Instance.RequestBrain(unitDataSO.xpReward, dropPos);
    }

    private void OnDestroy() {
        if (healthSystem!= null) healthSystem.onDieCallback -= OnDied;
    }
}
