using System;
using Game.StateMachines;

public class JumpingState : State<PlayerStateEvent>
{
    private readonly PlayerMovement playerMovement;

    public JumpingState(PlayerMovement playerMovement)
    {
        this.playerMovement = playerMovement;
    }

    public override void OnTransition(object data)
    {
        if (data is not float movementSpeed)
        {
            throw new ArgumentException(
                "JumpingState requires a movement speed.");
        }

        playerMovement.BeginJump(movementSpeed);
    }

    public override void Update()
    {
        if (playerMovement.IsGrounded)
            return;

        if (playerMovement.VerticalVelocity <= 0f)
        {
            RequestTransition(PlayerStateEvent.StartFalling);
        }
    }
}
