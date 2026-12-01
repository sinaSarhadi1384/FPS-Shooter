using System;
using UnityEngine;

public class ChaseState : State
{
    private readonly Awareness awareness;
    private readonly NavigationTargetTracker targetTracker;
    private readonly INavigation navigation;

    private Transform target;

    public override StateType Type => StateType.Chase;

    public ChaseState(TransitionTable transitionTable, Awareness awareness,
        NavigationTargetTracker targetTracker, INavigation navigation) : base(transitionTable)
    {
        this.awareness = awareness;
        this.targetTracker = targetTracker;
        this.navigation = navigation;
    }

    public override void OnTransition(object data)
    {
        if (data is not Transform player)
            throw new ArgumentException("ChaseState requires a Transform target.");

        target = player;
    }

    public override void Enter()
    {
        awareness.VisualContactLost += OnVisualContactLost;

        navigation.Resume();
        targetTracker.Track(target);
    }

    public override void Exit()
    {
        awareness.VisualContactLost -= OnVisualContactLost;

        targetTracker.StopTracking();
        navigation.Stop();
    }

    private void OnVisualContactLost(Vector3 lastKnownPosition)
    {
        RequestTransition(TransitionEvent.PlayerLost, lastKnownPosition);
    }
}