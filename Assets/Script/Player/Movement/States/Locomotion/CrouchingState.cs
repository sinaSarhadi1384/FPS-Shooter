using Game.StateMachines;

public class CrouchingState : State<PlayerStateEvent>
{
    private readonly PlayerMovement playerMovement;
    private readonly InputHandler inputHandler;

    public CrouchingState(PlayerMovement playerMovement, InputHandler inputHandler)
    {
        this.playerMovement = playerMovement;
        this.inputHandler = inputHandler;
    }

    public override void Update()
    {
        if (!playerMovement.IsGrounded)
            return;

        if (inputHandler.IsProne)
        {
            if (playerMovement.TryChangeState(MovementState.Prone))
                RequestTransition(PlayerStateEvent.MoveToProne);

            return;
        }

        if (inputHandler.IsCrouching)
            return;

        if (playerMovement.CanSprint())
        {
            if (playerMovement.TryChangeState(MovementState.Sprinting))
                RequestTransition(PlayerStateEvent.MoveToSprinting);

            return;
        }

        if (playerMovement.TryChangeState(MovementState.Standing))
            RequestTransition(PlayerStateEvent.MoveToStanding);
    }
}
