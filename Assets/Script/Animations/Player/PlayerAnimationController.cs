using UnityEngine;

[DefaultExecutionOrder(50)]
[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    [Header("Animation Smoothing")]
    [SerializeField] private float inputDampTime = 0.12f;

    private static readonly int MoveXHash =
        Animator.StringToHash("MoveX");

    private static readonly int MoveYHash =
        Animator.StringToHash("MoveY");

    private static readonly int HorizontalSpeedHash =
        Animator.StringToHash("HorizontalSpeed");

    private static readonly int VerticalSpeedHash =
        Animator.StringToHash("VerticalSpeed");

    private static readonly int MovementStateHash =
        Animator.StringToHash("MovementState");

    private static readonly int IsGroundedHash =
        Animator.StringToHash("IsGrounded");

    private static readonly int CameraPitchHash =
        Animator.StringToHash("CameraPitch");

    private Animator animator;
    private PlayerMovement playerMovement;
    private Rigidbody playerRigidbody;
    private InputHandler inputHandler;
    private PlayerCamera playerCamera;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        playerMovement = GetComponentInParent<PlayerMovement>();
        playerRigidbody = GetComponentInParent<Rigidbody>();
        inputHandler = GetComponentInParent<InputHandler>();
        playerCamera = GetComponentInParent<PlayerCamera>();

        if (!HasRequiredReferences())
        {
            enabled = false;
            return;
        }

        ValidateAnimatorParameters();
    }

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

        Vector3 horizontalVelocity = new Vector3(
            velocity.x,
            0f,
            velocity.z
        );

        animator.SetFloat(
            MoveXHash,
            moveInput.x,
            inputDampTime,
            Time.deltaTime
        );

        animator.SetFloat(
            MoveYHash,
            moveInput.y,
            inputDampTime,
            Time.deltaTime
        );

        animator.SetFloat(
            HorizontalSpeedHash,
            horizontalVelocity.magnitude
        );

        animator.SetFloat(
            VerticalSpeedHash,
            velocity.y
        );
    }

    private void UpdateStateParameters()
    {
        animator.SetInteger(
            MovementStateHash,
            (int)playerMovement.CurrentState
        );

        animator.SetBool(
            IsGroundedHash,
            playerMovement.IsGrounded
        );
    }

    private void UpdateCameraParameters()
    {
        animator.SetFloat(
            CameraPitchHash,
            playerCamera.Pitch
        );
    }

    private bool HasRequiredReferences()
    {
        bool isValid = true;

        if (animator == null)
        {
            Debug.LogError("Animator reference is missing.", this);
            isValid = false;
        }

        if (playerMovement == null)
        {
            Debug.LogError("PlayerMovement reference is missing.", this);
            isValid = false;
        }

        if (playerRigidbody == null)
        {
            Debug.LogError("Player Rigidbody reference is missing.", this);
            isValid = false;
        }

        if (inputHandler == null)
        {
            Debug.LogError("InputHandler reference is missing.", this);
            isValid = false;
        }

        if (playerCamera == null)
        {
            Debug.LogError("PlayerCamera reference is missing.", this);
            isValid = false;
        }

        return isValid;
    }

    private void ValidateAnimatorParameters()
    {
        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogError(
                "Animator has no Runtime Animator Controller assigned.",
                this
            );

            return;
        }

        ValidateParameter("MoveX", AnimatorControllerParameterType.Float);
        ValidateParameter("MoveY", AnimatorControllerParameterType.Float);
        ValidateParameter("HorizontalSpeed", AnimatorControllerParameterType.Float);
        ValidateParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
        ValidateParameter("MovementState", AnimatorControllerParameterType.Int);
        ValidateParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        ValidateParameter("CameraPitch", AnimatorControllerParameterType.Float);
    }

    private void ValidateParameter(
        string parameterName,
        AnimatorControllerParameterType expectedType)
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name != parameterName)
                continue;

            if (parameter.type != expectedType)
            {
                Debug.LogError(
                    $"Animator parameter '{parameterName}' has the wrong type. " +
                    $"Expected: {expectedType}, Actual: {parameter.type}.",
                    this
                );
            }

            return;
        }

        Debug.LogError(
            $"Animator parameter '{parameterName}' does not exist.",
            this
        );
    }
}
