using Game.StateMachines;

public class ProneState : State<PlayerStateEvent>
{
    private readonly PlayerMovement playerMovement;
    private readonly InputHandler inputHandler;

    public ProneState(PlayerMovement playerMovement, InputHandler inputHandler)
    {
        this.playerMovement = playerMovement;
        this.inputHandler = inputHandler;
    }

    public override void Update()
    {
        if (!playerMovement.IsGrounded)
            return;

        if (inputHandler.IsProne)
            return;

        if (inputHandler.IsCrouching)
        {
            if (playerMovement.TryChangeState(MovementState.Crouching))
                RequestTransition(PlayerStateEvent.MoveToCrouching);

            return;
        }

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
