using Game.StateMachines;

public class SprintingState : State<PlayerStateEvent>
{
    private readonly PlayerMovement playerMovement;
    private readonly InputHandler inputHandler;

    public SprintingState(PlayerMovement playerMovement, InputHandler inputHandler)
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
        {
            if (inputHandler.IsSprinting &&
                playerMovement.TryStartSlide())
            {
                RequestTransition(PlayerStateEvent.StartSliding);
                return;
            }

            if (playerMovement.TryChangeState(MovementState.Crouching))
                RequestTransition(PlayerStateEvent.MoveToCrouching);

            return;
        }

        if (!playerMovement.CanSprint())
        {
            if (playerMovement.TryChangeState(MovementState.Standing))
                RequestTransition(PlayerStateEvent.MoveToStanding);
        }
    }
}
