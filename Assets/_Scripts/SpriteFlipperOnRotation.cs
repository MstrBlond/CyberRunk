using UnityEngine;

public class SpriteFlipperOnRotation : MonoBehaviour {

    private void Update() {
        float angle = transform.eulerAngles.z;
        if (angle > 180f) angle -= 360f;

        Vector3 scale = transform.localScale;
        if (angle > 90 || angle < -90) {
            scale.y = -Mathf.Abs(scale.y);
        }
        else {
            scale.y = Mathf.Abs(scale.y);
        }
        transform.localScale = scale;

    }

}
