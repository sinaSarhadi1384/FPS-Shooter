using UnityEngine;
using Game.StateMachines;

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

    private StateMachine<PlayerStateEvent> stateMachine;

    public MovementState CurrentState { get; private set; } = MovementState.Standing;

    public bool IsGrounded => isGrounded;

    public Vector3 Velocity => movementPhysics.Velocity;

    public float VerticalVelocity => movementPhysics.VerticalVelocity;

    private bool isGrounded;
    private bool jumpRequested;

    private float jumpMoveSpeed;

    private Vector3 slideDirection;
    private float slideTimer;

    private void Awake()
    {
        InitializeReferences();
        InitializeMovementSystems();
        InitializeStateMachine();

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
        HandleJumpRequest();

        stateMachine.Update();

        movementCollider.Update(deltaTime);

        bool isMoving = inputHandler.MoveInput.sqrMagnitude > 0.01f;

        movementSound.UpdateFootsteps(
            CurrentState,
            isGrounded,
            isMoving
        );

        HandleMovement(deltaTime);

        UpdateGroundedAfterMovement();
    }

    private void InitializeReferences()
    {
        controller = GetComponent<CharacterController>();

        movementSound = GetComponent<MovementSound>();

        if (inputHandler == null)
            inputHandler = GetComponent<InputHandler>();
    }

    private void InitializeMovementSystems()
    {
        movementPhysics = new MovementPhysics(controller);

        movementCollider = new MovementCollider(
            controller,
            stanceTransitionSmoothTime
        );

        groundChecker = new GroundChecker(
            controller,
            groundLayers,
            groundProbeDistance
        );

        spaceChecker = new SpaceChecker(controller);
    }

    private void InitializeStateMachine()
    {
        stateMachine = new StateMachine<PlayerStateEvent>();

        PlayerRootState rootState = new();

        LocomotionState locomotionState = new(this);

        AirborneState airborneState = new();

        StandingState standingState = new(this, inputHandler);
        SprintingState sprintingState = new(this, inputHandler);
        CrouchingState crouchingState = new(this, inputHandler);
        ProneState proneState = new(this, inputHandler);
        SlidingState slidingState = new(this, inputHandler);

        JumpingState jumpingState = new(this);
        FallingState fallingState = new(this);

        RegisterStates(
            rootState,
            locomotionState,
            airborneState,
            standingState,
            sprintingState,
            crouchingState,
            proneState,
            slidingState,
            jumpingState,
            fallingState
        );

        RegisterTransitions(
            locomotionState,
            standingState,
            sprintingState,
            crouchingState,
            proneState,
            slidingState,
            jumpingState,
            fallingState
        );

        stateMachine.Initialize(rootState);
    }

    private void RegisterStates(
        PlayerRootState root,
        LocomotionState locomotion,
        AirborneState airborne,
        StandingState standing,
        SprintingState sprinting,
        CrouchingState crouching,
        ProneState prone,
        SlidingState sliding,
        JumpingState jumping,
        FallingState falling)
    {
        stateMachine.AddState(root);

        stateMachine.AddState(locomotion, root);
        stateMachine.AddState(airborne, root);

        stateMachine.AddState(standing, locomotion);
        stateMachine.AddState(sprinting, locomotion);
        stateMachine.AddState(crouching, locomotion);
        stateMachine.AddState(prone, locomotion);
        stateMachine.AddState(sliding, locomotion);

        stateMachine.AddState(jumping, airborne);
        stateMachine.AddState(falling, airborne);

        stateMachine.SetInitialState(root, locomotion);
        stateMachine.SetInitialState(locomotion, standing);
        stateMachine.SetInitialState(airborne, jumping);
    }

    private void RegisterTransitions(
        LocomotionState locomotion,
        StandingState standing,
        SprintingState sprinting,
        CrouchingState crouching,
        ProneState prone,
        SlidingState sliding,
        JumpingState jumping,
        FallingState falling)
    {
        stateMachine.AddTransition(
            locomotion,
            PlayerStateEvent.StartFalling,
            falling
        );

        RegisterJumpTransition(standing, jumping);
        RegisterJumpTransition(sprinting, jumping);
        RegisterJumpTransition(crouching, jumping);
        RegisterJumpTransition(sliding, jumping);

        stateMachine.AddTransition(
            standing,
            PlayerStateEvent.MoveToSprinting,
            sprinting
        );

        stateMachine.AddTransition(
            standing,
            PlayerStateEvent.MoveToCrouching,
            crouching
        );

        stateMachine.AddTransition(
            standing,
            PlayerStateEvent.MoveToProne,
            prone
        );

        stateMachine.AddTransition(
            standing,
            PlayerStateEvent.StartSliding,
            sliding
        );

        stateMachine.AddTransition(
            sprinting,
            PlayerStateEvent.MoveToStanding,
            standing
        );

        stateMachine.AddTransition(
            sprinting,
            PlayerStateEvent.MoveToCrouching,
            crouching
        );

        stateMachine.AddTransition(
            sprinting,
            PlayerStateEvent.MoveToProne,
            prone
        );

        stateMachine.AddTransition(
            sprinting,
            PlayerStateEvent.StartSliding,
            sliding
        );

        stateMachine.AddTransition(
            crouching,
            PlayerStateEvent.MoveToStanding,
            standing
        );

        stateMachine.AddTransition(
            crouching,
            PlayerStateEvent.MoveToSprinting,
            sprinting
        );

        stateMachine.AddTransition(
            crouching,
            PlayerStateEvent.MoveToProne,
            prone
        );

        stateMachine.AddTransition(
            prone,
            PlayerStateEvent.MoveToStanding,
            standing
        );

        stateMachine.AddTransition(
            prone,
            PlayerStateEvent.MoveToSprinting,
            sprinting
        );

        stateMachine.AddTransition(
            prone,
            PlayerStateEvent.MoveToCrouching,
            crouching
        );

        stateMachine.AddTransition(
            sliding,
            PlayerStateEvent.MoveToStanding,
            standing
        );

        stateMachine.AddTransition(
            sliding,
            PlayerStateEvent.MoveToCrouching,
            crouching
        );

        stateMachine.AddTransition(
            sliding,
            PlayerStateEvent.MoveToProne,
            prone
        );

        stateMachine.AddTransition(
            jumping,
            PlayerStateEvent.StartFalling,
            falling
        );

        RegisterLandingTransitions(jumping, standing, sprinting, crouching, prone);
        RegisterLandingTransitions(falling, standing, sprinting, crouching, prone);
    }

    private void RegisterJumpTransition(
        State<PlayerStateEvent> source,
        JumpingState jumping)
    {
        stateMachine.AddTransition(
            source,
            PlayerStateEvent.Jump,
            jumping
        );
    }

    private void RegisterLandingTransitions(
        State<PlayerStateEvent> source,
        StandingState standing,
        SprintingState sprinting,
        CrouchingState crouching,
        ProneState prone)
    {
        stateMachine.AddTransition(
            source,
            PlayerStateEvent.LandStanding,
            standing
        );

        stateMachine.AddTransition(
            source,
            PlayerStateEvent.LandSprinting,
            sprinting
        );

        stateMachine.AddTransition(
            source,
            PlayerStateEvent.LandCrouching,
            crouching
        );

        stateMachine.AddTransition(
            source,
            PlayerStateEvent.LandProne,
            prone
        );
    }

    private void UpdateGroundedState()
    {
        isGrounded = groundChecker.IsGrounded(
            movementPhysics.VerticalVelocity
        );
    }

    private void UpdateGroundedAfterMovement()
    {
        isGrounded = groundChecker.IsGrounded(
            movementPhysics.VerticalVelocity
        );
    }

    private void HandleJumpRequest()
    {
        if (!jumpRequested)
            return;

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

        stateMachine.SendEvent(
            PlayerStateEvent.Jump,
            GetMovementSpeed()
        );
    }

    public void BeginJump(float movementSpeed)
    {
        jumpMoveSpeed = movementSpeed;

        CurrentState = MovementState.Jumping;

        movementSound.EmitJump();

        movementPhysics.Jump(jumpHeight);
    }

    public bool TryChangeState(MovementState newState)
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

    public bool CanSprint()
    {
        return isGrounded &&
               inputHandler.IsSprinting &&
               inputHandler.MoveInput.y > 0f &&
               (CurrentState == MovementState.Standing ||
                CurrentState == MovementState.Sprinting);
    }

    public bool TryStartSlide()
    {
        if (CurrentState != MovementState.Standing &&
            CurrentState != MovementState.Sprinting)
        {
            return false;
        }

        if (!TryChangeState(MovementState.Sliding))
            return false;

        Vector2 input = inputHandler.MoveInput;

        Vector3 direction =
            transform.forward * input.y +
            transform.right * input.x;

        slideDirection = direction.normalized;

        slideTimer = slideDuration;

        return true;
    }

    public void UpdateSlideDirection()
    {
        Vector2 input = inputHandler.MoveInput;

        if (input.y <= 0f)
            return;

        Vector3 direction =
            transform.forward * input.y +
            transform.right * input.x;

        slideDirection = direction.normalized;
    }

    public bool UpdateSlideTimer()
    {
        slideTimer -= Time.deltaTime;

        return slideTimer <= 0f;
    }

    public PlayerStateEvent ResolveLanding()
    {
        movementSound.EmitLanding();

        if (inputHandler.IsProne)
        {
            if (TryChangeState(MovementState.Prone))
                return PlayerStateEvent.LandProne;
        }

        if (inputHandler.IsCrouching)
        {
            if (TryChangeState(MovementState.Crouching))
                return PlayerStateEvent.LandCrouching;
        }

        if (TryChangeState(MovementState.Standing))
        {
            if (CanSprint() &&
                TryChangeState(MovementState.Sprinting))
            {
                return PlayerStateEvent.LandSprinting;
            }

            return PlayerStateEvent.LandStanding;
        }

        if (TryChangeState(MovementState.Crouching))
            return PlayerStateEvent.LandCrouching;

        TryChangeState(MovementState.Prone);

        return PlayerStateEvent.LandProne;
    }

    private void HandleMovement(float deltaTime)
    {
        Vector3 direction = GetMovementDirection();

        movementPhysics.Move(
            direction,
            GetMovementSpeed(),
            isGrounded,
            deltaTime
        );
    }

    private Vector3 GetMovementDirection()
    {
        if (CurrentState == MovementState.Sliding)
            return slideDirection;

        Vector2 input = inputHandler.MoveInput;

        return transform.forward * input.y +
               transform.right * input.x;
    }

    private float GetMovementSpeed()
    {
        return CurrentState switch
        {
            MovementState.Sprinting => sprintSpeed,
            MovementState.Crouching => crouchSpeed,
            MovementState.Prone => proneSpeed,
            MovementState.Sliding => slideSpeed,
            MovementState.Jumping => jumpMoveSpeed,
            _ => walkSpeed
        };
    }

    private void OnJumpPressed()
    {
        jumpRequested = true;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        PushableObject pushableObject =
            hit.collider.GetComponentInParent<PushableObject>();

        if (pushableObject == null)
            return;

        pushableObject.Push(hit.moveDirection, pushForce);
    }
}
