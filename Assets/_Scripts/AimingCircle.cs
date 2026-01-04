using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimingCircle : MonoBehaviour {

    [SerializeField] private float moveSpeed = 15f;

    private UnitDataHolder unitDataHolder;
    private SpriteRenderer sr;
    private GameInput gameInput;

    private Vector2 currentOffset;
    private Vector2 targetOffset;

    private Camera mainCamera;
    [SerializeField] private UnityEngine.Transform hero;

    [SerializeField] private bool aimWithKeys = false;

    private void Awake() {
        AimingCircleNormalizeScale();
    }

    private void Start() {
        mainCamera = Camera.main;

        gameInput = GameInput.Instance;
        unitDataHolder = GetComponentInParent<UnitDataHolder>();
        AimingCircleEvents.AimingCircleInitialized(this);
        //Debug.Log("AimingCircle Start performed ...");
        SetAimingCircleVisualScale();
    }

    private void Update() {

        if (aimWithKeys) {
            AimWithKeys();
        } else {
            AimWithMouse();
        }
    }

    private void AimWithMouse() {
        if (mainCamera == null) {
            Debug.Log("Main camera not setup!");
            return;
        }
        

        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(gameInput.GetMouseScreenPos().x, gameInput.GetMouseScreenPos().y, -mainCamera.transform.position.z));
        mouseWorldPos.z = 0f;
        //Debug.Log("Mouse position " + mouseWorldPos);

        Vector3 offset = mouseWorldPos - hero.position;

        if (offset.magnitude > unitDataHolder.unitDataSO.baseAimingRange) {
            offset = offset.normalized * unitDataHolder.unitDataSO.baseAimingRange;
        }
        transform.localPosition = offset;
    }

    private void AimWithKeys() {
        if (gameInput.GetAimInputNormalized().sqrMagnitude > 0.05f) {
            targetOffset = gameInput.GetAimInputNormalized() * unitDataHolder.unitDataSO.baseAimingRange;
        } else {
            targetOffset = Vector2.zero;
        }
        currentOffset = Vector2.Lerp(currentOffset, targetOffset, Time.deltaTime * moveSpeed);
        transform.localPosition = currentOffset;
    }

    private void AimingCircleNormalizeScale() {

        sr = GetComponentInChildren<SpriteRenderer>();
        Vector3 spriteSize = sr.sprite.bounds.size;
        float scaleFactor = 1 / spriteSize.x;
        sr.GetComponent<Transform>().localScale = new Vector3(scaleFactor, scaleFactor, 1);
    }

    public void SetAimingCircleVisualScale() {
        transform.localScale = new Vector3(unitDataHolder.unitDataSO.baseAimingRange * 2, unitDataHolder.unitDataSO.baseAimingRange * 2, 1);
    }

    public Vector2 GetAimingCirclePosition() {
        return this.transform.position;
    }

}

public static class AimingCircleEvents { // Можно не создавать отдельный статичный класс, а просто сделать статичные ивент и метод в AimingCircle
    public static event Action<AimingCircle> OnAimingCircleInitialized;

    private static AimingCircle _lastAimingCircle;

    public static void AimingCircleInitialized(AimingCircle aimingCircle) {
        _lastAimingCircle = aimingCircle;
        OnAimingCircleInitialized?.Invoke(aimingCircle);
    }

    public static void ReplayLastAimingCircle(Action<AimingCircle> action) {
        if (_lastAimingCircle != null) {
            action?.Invoke(_lastAimingCircle);
        }
    }
}
