using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IKnockbackable : MonoBehaviour {

    private Vector2 startPos;
    private Vector2 targetPos;
    private float knockbackDuration = 0.2f;
    private float elapsed = 0f;
    private bool isKnockingBack = false;

    public void Knockback(Vector2 direction, float distance = 0.2f, float duration = 0.2f) {
        startPos = transform.position;
        targetPos = startPos + direction.normalized * distance;
        knockbackDuration = duration;
        elapsed = 0f;
        isKnockingBack = true;
    }

    private void Update() {

        if (!isKnockingBack) {
            return;
        }
        elapsed += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(elapsed/knockbackDuration);
        transform.position = Vector2.Lerp(startPos, targetPos, t);

        if (t >= 1f) {
            isKnockingBack = false;
        }
    }
}
