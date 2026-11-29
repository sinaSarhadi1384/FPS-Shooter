
using System;
using UnityEngine;

public class ChaseState : State
{
    private readonly PlayerDetector playerDetector;
    private readonly NavigationTargetTracker targetTracker;
    private readonly INavigation navigation;

    private InvestigateState investigateState;

    private Transform target;

    public ChaseState(StateMachine stateMachine, PlayerDetector playerDetector,
        NavigationTargetTracker targetTracker, INavigation navigation) : base(stateMachine)
    {
        this.playerDetector = playerDetector;
        this.targetTracker = targetTracker;
        this.navigation = navigation;
    }

    public void SetInvestigateState(InvestigateState investigateState)
    {
        this.investigateState = investigateState;
    }

    public void SetTarget(Transform target)
    {
        if (target == null)
            throw new ArgumentNullException(nameof(target));

        this.target = target;
    }

    public override void Enter()
    {
        playerDetector.PlayerLost += OnPlayerLost;

        navigation.Resume();
        targetTracker.Track(target);
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        playerDetector.PlayerLost -= OnPlayerLost;

        targetTracker.StopTracking();
        navigation.Stop();
    }

    private void OnPlayerLost(Vector3 lastKnownPosition)
    {
        investigateState.SetTargetPosition(lastKnownPosition);

        RequestTransition(investigateState);
    }
}
