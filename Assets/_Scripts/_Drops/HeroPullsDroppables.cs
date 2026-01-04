using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroPullsDroppables : MonoBehaviour {

    [Header("Pull settings")]
    [SerializeField] private float pullSpeed = 8f;
    [SerializeField] private float pickupDistance = 0.7f;

    [Header("Layer")]
    [SerializeField] private LayerMask dropablesLayer;

    PlayerStatsRuntime playerStatsRuntime;
    private float pullDistance;

    private void Start() {
        playerStatsRuntime = GetComponentInParent<UnitDataHolder>().PlayerStatsRuntime;
        if (playerStatsRuntime != null) {
            playerStatsRuntime.OnStatsChanged += PlayerStatsRuntime_OnStatsChanged;
        }
        SetPullingDistance();
    }

    private void PlayerStatsRuntime_OnStatsChanged() {
        SetPullingDistance();
    }

    private void SetPullingDistance() {
        pullDistance = playerStatsRuntime.pullDropsDistance;
    }

    private void Update() {

        Vector2 heroPos = transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(heroPos, pullDistance, dropablesLayer);

            for (int i = 0; i < hits.Length; i++) {
            // Try get IDroppable
            IDroppable droppable = hits[i].GetComponent<IDroppable>();
                if (droppable != null) {
                // Move item towards hero
                Transform itemTransform = droppable.GetTransform();
                Vector2 itemPos = itemTransform.position;

                // Move
                Vector2 newPos = Vector2.MoveTowards(itemPos, heroPos, pullSpeed * Time.deltaTime);
                itemTransform.position = newPos;

                // if close enough - pick it up

                float distance = Vector2.Distance(heroPos, newPos);
                    if (distance <= pickupDistance) {
                        droppable.Pickup();
                    }
                }
            }
    }

    public void IncreasePullDistance(float increment) {
        pullDistance += increment;
    }

    private void OnDrawGizmosSelected() {
        // just to visualize pullRadius
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pullDistance);
    }

    private void OnDestroy() {
        playerStatsRuntime.OnStatsChanged -= PlayerStatsRuntime_OnStatsChanged;
    }
}
