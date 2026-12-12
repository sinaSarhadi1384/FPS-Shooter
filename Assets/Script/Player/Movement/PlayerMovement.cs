using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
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

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private float groundCheckDistance = 0.1f;

    private Rigidbody body;
    private CapsuleCollider capsule;

    private MovementPhysics movementPhysics;
    private MovementCollider movementCollider;
    private GroundChecker groundChecker;
    private SpaceChecker spaceChecker;
    private MovementSound movementSound;

    public MovementState CurrentState { get; private set; } =
        MovementState.Standing;

    public bool IsGrounded => isGrounded;

    private bool isGrounded;
    private bool jumpRequested;
    private bool hasLeftGround;

    private Vector3 slideDirection;
    private float slideTimer;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        movementSound = GetComponent<MovementSound>();

        movementPhysics = new MovementPhysics(body);

        movementCollider = new MovementCollider(
            capsule,
            stanceTransitionSmoothTime
        );

        groundChecker = new GroundChecker(
            capsule,
            groundLayers,
            groundCheckRadius,
            groundCheckDistance
        );

        spaceChecker = new SpaceChecker(capsule);

        isGrounded = groundChecker.IsGrounded();
    }

    private void OnEnable()
    {
        inputHandler.JumpPressed += OnJumpPressed;
    }

    private void OnDisable()
    {
        inputHandler.JumpPressed -= OnJumpPressed;
    }

    private void Update()
    {
        UpdateGroundedState();

        if (!jumpRequested && CurrentState != MovementState.Jumping)
        {
            if (CurrentState == MovementState.Sliding)
                UpdateSlide();
            else
                UpdateMovementState();
        }

        movementCollider.Update(Time.deltaTime);

        bool isMoving = inputHandler.MoveInput.sqrMagnitude > 0.01f;

        movementSound.UpdateFootsteps(
            CurrentState,
            isGrounded,
            isMoving
        );
    }

    private void FixedUpdate()
    {
        HandleJump();
        HandleMovement();
    }

    private void UpdateGroundedState()
    {
        bool wasGrounded = isGrounded;
        isGrounded = groundChecker.IsGrounded();

        if (!wasGrounded && isGrounded)
            movementSound.EmitLanding();

        if (CurrentState != MovementState.Jumping)
            return;

        if (!isGrounded)
            hasLeftGround = true;

        if (hasLeftGround && isGrounded)
            ResolveLanding();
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

    private void HandleMovement()
    {
        if (CurrentState == MovementState.Sliding)
        {
            movementPhysics.Move(slideDirection, slideSpeed);
            return;
        }

        Vector2 input = inputHandler.MoveInput;

        Vector3 direction = transform.forward * input.y + transform.right * input.x;

        movementPhysics.Move(direction, GetMovementSpeed());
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
        if (!jumpRequested)
            return;

        if (!isGrounded || CurrentState == MovementState.Prone)
        {
            jumpRequested = false;
            return;
        }

        if (CurrentState != MovementState.Standing &&
            CurrentState != MovementState.Sprinting &&
            CurrentState != MovementState.Crouching &&
            CurrentState != MovementState.Sliding)
        {
            jumpRequested = false;
            return;
        }

        jumpRequested = false;

        jumpMoveSpeed = GetMovementSpeed();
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

        if (targetHeight > capsule.height &&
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
}
