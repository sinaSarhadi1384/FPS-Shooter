
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler inputHandler;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float proneSpeed = 1.5f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Slide")]
    [SerializeField] private float slideSpeed = 10f;
    [SerializeField] private float slideDuration = 0.8f;

    [Header("Collider")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchingHeight = 1.3f;
    [SerializeField] private float proneHeight = 0.6f;
    [SerializeField] private float slidingHeight = 0.6f;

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

    private MovementState currentState = MovementState.Standing;

    private bool isGrounded;
    private bool jumpRequested;

    private Vector3 slideDirection;
    private float slideTimer;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        movementPhysics = new MovementPhysics(body);
        movementCollider = new MovementCollider(capsule);

        groundChecker = new GroundChecker(
            capsule,
            groundLayers,
            groundCheckRadius,
            groundCheckDistance
        );

        spaceChecker = new SpaceChecker(capsule);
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
        isGrounded = groundChecker.IsGrounded();

        if (currentState == MovementState.Sliding)
        {
            UpdateSlide();
            return;
        }

        UpdateMovementState();
    }

    private void FixedUpdate()
    {
        HandleJump();
        HandleMovement();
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

        TryChangeState(MovementState.Standing);
    }

    private bool CanStartSlide()
    {
        return currentState == MovementState.Standing &&
               inputHandler.MoveInput.y > 0f;
    }

    private void StartSlide()
    {
        Vector2 input = inputHandler.MoveInput;

        Vector3 direction =
            transform.forward * input.y +
            transform.right * input.x;

        slideDirection = direction.normalized;
        slideTimer = slideDuration;

        TryChangeState(MovementState.Sliding);
    }

    private void UpdateSlide()
    {
        if (inputHandler.IsProne)
        {
            TryChangeState(MovementState.Prone);
            return;
        }

        if (!inputHandler.IsCrouching)
        {
            if (TryChangeState(MovementState.Standing))
                return;
        }

        UpdateSlideDirection();

        slideTimer -= Time.deltaTime;

        if (slideTimer <= 0f)
        {
            TryChangeState(MovementState.Crouching);
        }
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
        if (currentState == MovementState.Sliding)
        {
            movementPhysics.Move(slideDirection, slideSpeed);
            return;
        }

        Vector2 input = inputHandler.MoveInput;

        Vector3 direction =
            transform.forward * input.y +
            transform.right * input.x;

        direction = Vector3.ClampMagnitude(direction, 1f);

        movementPhysics.Move(direction, GetMovementSpeed());
    }

    private float GetMovementSpeed()
    {
        return currentState switch
        {
            MovementState.Crouching => crouchSpeed,
            MovementState.Prone => proneSpeed,

            _ => inputHandler.IsSprinting && isGrounded
                ? sprintSpeed
                : walkSpeed
        };
    }

    private void HandleJump()
    {
        if (!jumpRequested)
            return;

        jumpRequested = false;

        if (!isGrounded || currentState == MovementState.Prone)
            return;

        if (currentState != MovementState.Standing)
        {
            if (!TryChangeState(MovementState.Standing))
                return;
        }

        movementPhysics.Jump(jumpHeight);
    }

    private bool TryChangeState(MovementState newState)
    {
        if (currentState == newState)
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
        currentState = newState;

        return true;
    }

    private void OnJumpPressed()
    {
        jumpRequested = true;
    }
}
