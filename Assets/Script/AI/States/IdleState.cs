
using UnityEngine;

public class IdleState : State
{
    private readonly PlayerDetector playerDetector;
    private ChaseState chaseState;

    public IdleState(StateMachine stateMachine, PlayerDetector playerDetector) : base(stateMachine)
    {
        this.playerDetector = playerDetector;
    }

    public void SetChaseState(ChaseState chaseState)
    {
        this.chaseState = chaseState;
    }

    public override void Enter()
    {
        playerDetector.PlayerDetected += OnPlayerDetected;
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        playerDetector.PlayerDetected -= OnPlayerDetected;
    }

    private void OnPlayerDetected(Transform player)
    {
        chaseState.SetTarget(player);
        RequestTransition(chaseState);
    }
}
