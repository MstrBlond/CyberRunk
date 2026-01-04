using UnityEngine;
using UnityEngine.InputSystem;

public class HeroMovement : MonoBehaviour {
    [SerializeField] GameInput gameInput;
    
    PlayerStatsRuntime playerStatsRuntime;

    private float runSpeed;

    private Vector2 moveInput;
    private Rigidbody2D rb;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start() {
        playerStatsRuntime = GetComponent<UnitDataHolder>().PlayerStatsRuntime;
        playerStatsRuntime.OnStatsChanged += PlayerStatsRuntime_OnStatsChanged;
        SetUnitSpeed();
    }

    private void PlayerStatsRuntime_OnStatsChanged() {
        SetUnitSpeed();
    }

    public void SetUnitSpeed() {
        if (playerStatsRuntime != null) {
            runSpeed = playerStatsRuntime.speed;
        }
    }
    
    private void FixedUpdate() {
        HandleMovement();
        HandleHacks();

    }

    //public void OnMove(InputAction.CallbackContext context) {
    //    moveInput = context.ReadValue<Vector2>();

    //    
    //}
    // HACK
    private void HandleHacks() {
        if (Input.GetKeyDown(KeyCode.H)) {
            GetComponent<HealthSystem>().Heal(20);
        }
    }

    private void HandleMovement() {
        moveInput = gameInput.GetMovementVectorNormalized();
        rb.velocity = moveInput * runSpeed;
    }

    private void OnDestroy() {
        playerStatsRuntime.OnStatsChanged -= PlayerStatsRuntime_OnStatsChanged;
    }
}
