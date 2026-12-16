using Game.StateMachines;

public class LocomotionState : State<PlayerStateEvent>
{
    private readonly PlayerMovement playerMovement;

    public LocomotionState(PlayerMovement playerMovement)
    {
        this.playerMovement = playerMovement;
    }

    public override void Update()
    {
        if (!playerMovement.IsGrounded)
        {
            RequestTransition(PlayerStateEvent.StartFalling);
        }
    }
}
