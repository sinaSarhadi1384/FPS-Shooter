
using System;
using UnityEngine;

public class ChaseState : State
{
    private readonly Awareness awareness;
    private readonly NavigationTargetTracker targetTracker;
    private readonly INavigation navigation;

    private InvestigateState investigateState;

    private Transform target;

    public ChaseState(StateMachine stateMachine, Awareness awareness,
        NavigationTargetTracker targetTracker, INavigation navigation) : base(stateMachine)
    {
        this.awareness = awareness;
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
        awareness.VisualContactLost += OnVisualContactLost;

        navigation.Resume();
        targetTracker.Track(target);
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        awareness.VisualContactLost -= OnVisualContactLost;

        targetTracker.StopTracking();
        navigation.Stop();
    }

    private void OnVisualContactLost(Vector3 lastKnownPosition)
    {
        investigateState.SetTargetPosition(lastKnownPosition);

        RequestTransition(investigateState);
    }
}
