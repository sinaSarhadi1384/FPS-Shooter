using Game.StateMachines;

public class FallingState : State<PlayerStateEvent>
{
    private readonly PlayerMovement playerMovement;

    public FallingState(PlayerMovement playerMovement)
    {
        this.playerMovement = playerMovement;
    }

    public override void Update()
    {
        if (!playerMovement.IsGrounded)
            return;

        PlayerStateEvent landingEvent = playerMovement.ResolveLanding();

        RequestTransition(landingEvent);
    }
}
