using Game.StateMachines;

public class SlidingState : State<PlayerStateEvent>
{
    private readonly PlayerMovement playerMovement;
    private readonly InputHandler inputHandler;

    public SlidingState(PlayerMovement playerMovement, InputHandler inputHandler)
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

        if (!inputHandler.IsCrouching)
        {
            if (playerMovement.TryChangeState(MovementState.Standing))
            {
                RequestTransition(PlayerStateEvent.MoveToStanding);
                return;
            }

            if (playerMovement.TryChangeState(MovementState.Crouching))
                RequestTransition(PlayerStateEvent.MoveToCrouching);

            return;
        }

        playerMovement.UpdateSlideDirection();

        if (playerMovement.UpdateSlideTimer())
        {
            if (playerMovement.TryChangeState(MovementState.Crouching))
                RequestTransition(PlayerStateEvent.MoveToCrouching);
        }
    }
}
