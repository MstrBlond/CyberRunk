using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterAnimationController : MonoBehaviour {
    [SerializeField] private bool isOriginallyLookingRight;
    private float scaleSodifier;
    /// <summary>
    /// Responsible for Animating the rig
    /// And Flipping Visual transform left and right
    /// </summary>
    private Animator animator;
    private const string IS_RUNNING = "isRunning";
  
    private void Awake() {
        if (isOriginallyLookingRight) {
            scaleSodifier = 1f;
        } else {
            scaleSodifier = -1f;
        }
        animator = GetComponent<Animator>();
        
    }
    // Flipping Hero's sprite is linked to input, that's why it happens here and not on a seperate script, to not link multple methods to the input system

    private void Update() {
        HandleVisual();
    }

    private void FlipRight() {
        Vector3 theScale = this.transform.localScale;
        theScale.x = scaleSodifier*Mathf.Abs(theScale.x);
        this.transform.localScale = theScale;
    }

    private void FlipLeft() {
        Vector3 theScale = this.transform.localScale;
        theScale.x = -scaleSodifier*Mathf.Abs(theScale.x);
        this.transform.localScale = theScale;
    }

    private void HandleVisual() {
        Vector2 moveInput = GameInput.Instance.GetMovementVectorNormalized();
        if (moveInput.x > 0) {
            FlipRight();
        } else if (moveInput.x < 0) {
            FlipLeft();
        }
        animator.SetBool(IS_RUNNING, moveInput != Vector2.zero);
        
    }

}
