using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour {

    public static GameInput Instance { get; private set; }

    private PlayerInput playerInput;
    private Vector2 aimInput;
    private Vector2 mouseScreenPos;

    private void Awake() {
        if (Instance == null)
        {
            Instance = this;
            playerInput = new();
        }
        else
        {
            Destroy(gameObject);
        }
        // Here we will sign up for all button presed events.
    }
    private void OnEnable() { 
        playerInput.Hero.Enable();
        // This is another way to read Vector2 from composite input.
        playerInput.Hero.AimmingCircle.performed += OnAimPerformed;
        playerInput.Hero.AimmingCircle.canceled += OnAimCanceled;
        playerInput.Hero.AimingMouse.performed += OnAimPosition;
        playerInput.Hero.AimingMouse.canceled += OnAimPosition;

    }

    private void OnAimPosition(InputAction.CallbackContext obj) {
        mouseScreenPos = obj.ReadValue<Vector2>();
    }

    private void OnAimCanceled(InputAction.CallbackContext obj) {
        aimInput = Vector2.zero;
    }

    private void OnAimPerformed(InputAction.CallbackContext obj) {
        aimInput = obj.ReadValue<Vector2>().normalized;
    }


    public Vector2 GetMouseScreenPos() {
        return mouseScreenPos;
    }

    public Vector2 GetAimInputNormalized() {
        return aimInput;
    }

    public Vector2 GetMovementVectorNormalized() {
        Vector2 inputVector = playerInput.Hero.Movement.ReadValue<Vector2>();
        return inputVector.normalized;
    }
    
    private void OnDisable() {
        playerInput.Hero.AimmingCircle.performed -= OnAimPerformed;
        playerInput.Hero.AimmingCircle.canceled -= OnAimCanceled;
        playerInput.Hero.AimingMouse.performed -= OnAimPosition;
        playerInput.Hero.AimingMouse.canceled -= OnAimPosition;
        playerInput.Disable();
    }

    private void OnDestroy() {
        playerInput.Dispose();
              
        if (Instance == this) {
            Instance = null;
        }
        
    }
}
