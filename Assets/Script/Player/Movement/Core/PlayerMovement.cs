using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(SoundEmitter))]
[RequireComponent(typeof(MovementSound))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler inputHandler;

    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float proneSpeed = 1.5f;

    private float jumpMoveSpeed;

    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Slide Settings")]
    [SerializeField] private float slideSpeed = 10f;
    [SerializeField] private float slideDuration = 0.8f;

    [Header("Collider Settings")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchingHeight = 1.3f;
    [SerializeField] private float proneHeight = 0.6f;
    [SerializeField] private float slidingHeight = 0.6f;
    [SerializeField] private float stanceTransitionSmoothTime = 0.15f;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField, Min(0.01f)] private float groundProbeDistance = 0.1f;

    [Header("Push Settings")]
    [SerializeField] private float pushForce = 2f;

    private CharacterController controller;

    private MovementPhysics movementPhysics;
    private MovementCollider movementCollider;
    private GroundChecker groundChecker;
    private SpaceChecker spaceChecker;
    private MovementSound movementSound;

    public MovementState CurrentState { get; private set; } =
        MovementState.Standing;

    public bool IsGrounded => isGrounded;

    public Vector3 Velocity => movementPhysics.Velocity;

    private bool isGrounded;
    private bool jumpRequested;
    private bool hasLeftGround;

    private Vector3 slideDirection;
    private float slideTimer;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        movementSound = GetComponent<MovementSound>();

        movementPhysics = new MovementPhysics(controller);

        movementCollider = new MovementCollider(
            controller,
            stanceTransitionSmoothTime
        );

        groundChecker = new GroundChecker(controller, groundLayers, groundProbeDistance);
        spaceChecker = new SpaceChecker(controller);

        isGrounded = controller.isGrounded;
    }

    private void OnEnable()
    {
        if (inputHandler != null)
            inputHandler.JumpPressed += OnJumpPressed;
    }

    private void OnDisable()
    {
        if (inputHandler != null)
            inputHandler.JumpPressed -= OnJumpPressed;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        UpdateGroundedState();

        if (jumpRequested)
        {
            HandleJump();
        }

        if (CurrentState != MovementState.Jumping &&
            !jumpRequested)
        {
            if (CurrentState == MovementState.Sliding)
                UpdateSlide();
            else
                UpdateMovementState();
        }

        movementCollider.Update(deltaTime);

        bool isMoving =
            inputHandler.MoveInput.sqrMagnitude > 0.01f;

        movementSound.UpdateFootsteps(
            CurrentState,
            isGrounded,
            isMoving
        );

        HandleMovement(deltaTime);

        UpdateGroundedAfterMovement();
    }

    private void UpdateGroundedState()
    {
        isGrounded = groundChecker.IsGrounded(movementPhysics.VerticalVelocity);

        if (CurrentState == MovementState.Jumping && !isGrounded)
            hasLeftGround = true;
    }

    private void UpdateGroundedAfterMovement()
    {
        bool wasGrounded = isGrounded;

        isGrounded = groundChecker.IsGrounded(movementPhysics.VerticalVelocity);

        if (!isGrounded)
            return;

        if (!wasGrounded)
        {
            movementSound.EmitLanding();

            if (CurrentState == MovementState.Jumping && hasLeftGround)
                ResolveLanding();
        }
    }

    private void UpdateMovementState()
    {
        if (!isGrounded)
            return;

        if (inputHandler.IsProne)
        {
            TryChangeState(MovementState.Prone);
            return;
        }

        if (inputHandler.IsCrouching)
        {
            if (inputHandler.IsSprinting && CanStartSlide())
            {
                StartSlide();
                return;
            }

            TryChangeState(MovementState.Crouching);
            return;
        }

        if (CanSprint())
        {
            TryChangeState(MovementState.Sprinting);
            return;
        }

        TryChangeState(MovementState.Standing);
    }

    private bool CanSprint()
    {
        return isGrounded &&
               inputHandler.IsSprinting &&
               inputHandler.MoveInput.y > 0f &&
               (CurrentState == MovementState.Standing ||
                CurrentState == MovementState.Sprinting);
    }

    private bool CanStartSlide()
    {
        return CurrentState == MovementState.Standing ||
               CurrentState == MovementState.Sprinting;
    }

    private void StartSlide()
    {
        if (!TryChangeState(MovementState.Sliding))
            return;

        Vector2 input = inputHandler.MoveInput;

        Vector3 direction =
            transform.forward * input.y +
            transform.right * input.x;

        slideDirection = direction.normalized;
        slideTimer = slideDuration;
    }

    private void UpdateSlide()
    {
        if (!isGrounded)
            return;

        if (inputHandler.IsProne)
        {
            TryChangeState(MovementState.Prone);
            return;
        }

        if (!inputHandler.IsCrouching)
        {
            if (!TryChangeState(MovementState.Standing))
                TryChangeState(MovementState.Crouching);

            return;
        }

        UpdateSlideDirection();

        slideTimer -= Time.deltaTime;

        if (slideTimer <= 0f)
            TryChangeState(MovementState.Crouching);
    }

    private void UpdateSlideDirection()
    {
        Vector2 input = inputHandler.MoveInput;

        if (input.y <= 0f)
            return;

        Vector3 direction =
            transform.forward * input.y +
            transform.right * input.x;

        slideDirection = direction.normalized;
    }

    private void HandleMovement(float deltaTime)
    {
        if (CurrentState == MovementState.Sliding)
        {
            movementPhysics.Move(
                slideDirection,
                slideSpeed,
                isGrounded,
                deltaTime
            );

            return;
        }

        Vector2 input = inputHandler.MoveInput;

        Vector3 direction =
            transform.forward * input.y +
            transform.right * input.x;

        movementPhysics.Move(
            direction,
            GetMovementSpeed(),
            isGrounded,
            deltaTime
        );
    }

    private float GetMovementSpeed()
    {
        switch (CurrentState)
        {
            case MovementState.Sprinting:
                return sprintSpeed;

            case MovementState.Crouching:
                return crouchSpeed;

            case MovementState.Prone:
                return proneSpeed;

            case MovementState.Jumping:
                return jumpMoveSpeed;

            default:
                return walkSpeed;
        }
    }

    private void HandleJump()
    {
        jumpRequested = false;

        if (!isGrounded || CurrentState == MovementState.Prone)
            return;

        if (CurrentState != MovementState.Standing &&
            CurrentState != MovementState.Sprinting &&
            CurrentState != MovementState.Crouching &&
            CurrentState != MovementState.Sliding)
        {
            return;
        }

        jumpMoveSpeed = CurrentState == MovementState.Sliding
            ? slideSpeed
            : GetMovementSpeed();

        CurrentState = MovementState.Jumping;
        hasLeftGround = false;

        movementSound.EmitJump();

        movementPhysics.Jump(jumpHeight);
    }

    private void ResolveLanding()
    {
        hasLeftGround = false;

        if (inputHandler.IsProne)
        {
            TryChangeState(MovementState.Prone);
            return;
        }

        if (inputHandler.IsCrouching)
        {
            TryChangeState(MovementState.Crouching);
            return;
        }

        if (TryChangeState(MovementState.Standing))
        {
            UpdateMovementState();
            return;
        }

        if (TryChangeState(MovementState.Crouching))
            return;

        TryChangeState(MovementState.Prone);
    }

    private bool TryChangeState(MovementState newState)
    {
        if (CurrentState == newState)
            return true;

        float targetHeight = newState switch
        {
            MovementState.Crouching => crouchingHeight,
            MovementState.Prone => proneHeight,
            MovementState.Sliding => slidingHeight,
            _ => standingHeight
        };

        if (targetHeight > controller.height &&
            !spaceChecker.CanFit(targetHeight))
        {
            return false;
        }

        movementCollider.SetHeight(targetHeight);

        CurrentState = newState;

        movementSound.EmitStateSound(newState);

        return true;
    }

    private void OnJumpPressed()
    {
        jumpRequested = true;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody targetRigidbody = hit.rigidbody;

        if (targetRigidbody == null || targetRigidbody.isKinematic)
            return;

        if (hit.collider.GetComponentInParent<PushableObject>() == null)
            return;

        Vector3 pushDirection = hit.moveDirection;
        pushDirection.y = 0f;

        if (pushDirection.sqrMagnitude < 0.001f)
            return;

        targetRigidbody.AddForce(
            pushDirection.normalized * pushForce,
            ForceMode.Impulse
        );
    }
}
