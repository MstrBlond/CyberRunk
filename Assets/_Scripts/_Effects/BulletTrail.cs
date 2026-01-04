using UnityEngine;

public class BulletTrail : MonoBehaviour {

    private LineRenderer lineRenderer;

    [SerializeField] private float trailDuration = 0.1f;

    private void Awake() {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }

    public void ShowTrail(Vector2 start, Vector2 end) {
        Vector3 startPos = new Vector3(start.x, start.y, 0);
        Vector3 endPos = new Vector3(end.x, end.y, 0);

        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);
        lineRenderer.enabled = true;
        Invoke(nameof(HideTrail), trailDuration);
    }

    private void HideTrail() {
        lineRenderer.enabled = false;
        Destroy(this.gameObject);
    }
}
