using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] private PlayerCamera playerCamera;

    private static readonly int MoveXHash = Animator.StringToHash("MoveX");

    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    private static readonly int HorizontalSpeedHash = Animator.StringToHash("HorizontalSpeed");

    private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");

    private static readonly int MovementStateHash = Animator.StringToHash("MovementState");

    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    private static readonly int CameraPitchHash = Animator.StringToHash("CameraPitch");

    private void Update()
    {
        UpdateMovementParameters();
        UpdateStateParameters();
        UpdateCameraParameters();
    }

    private void UpdateMovementParameters()
    {
        Vector2 moveInput = inputHandler.MoveInput;

        Vector3 velocity = playerRigidbody.linearVelocity;

        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        animator.SetFloat(MoveXHash, moveInput.x);
        animator.SetFloat(MoveYHash, moveInput.y);

        animator.SetFloat(HorizontalSpeedHash, horizontalVelocity.magnitude);

        animator.SetFloat(VerticalSpeedHash, velocity.y);
    }

    private void UpdateStateParameters()
    {
        animator.SetInteger(MovementStateHash, (int)playerMovement.CurrentState);

        animator.SetBool(IsGroundedHash, playerMovement.IsGrounded);
    }

    private void UpdateCameraParameters()
    {
        animator.SetFloat(CameraPitchHash, playerCamera.Pitch);
    }
}
