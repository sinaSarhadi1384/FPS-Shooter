using System;
using UnityEngine;

public class InvestigateState : State
{
    private readonly Awareness awareness;
    private readonly INavigation navigation;

    private Vector3 targetPosition;

    public override StateType Type => StateType.Investigate;

    public InvestigateState(TransitionTable transitionTable, Awareness awareness, INavigation navigation) : base(transitionTable)
    {
        this.awareness = awareness;
        this.navigation = navigation;
    }

    public override void OnTransition(object data)
    {
        if (data is not Vector3 position)
            throw new ArgumentException("InvestigateState requires a target position.");

        targetPosition = position;
    }

    public override void Enter()
    {
        awareness.PlayerIdentified += OnPlayerIdentified;

        navigation.Resume();
        navigation.SetDestination(targetPosition);
    }

    public override void Update()
    {
        if (navigation.HasReachedDestination)
        {
            RequestTransition(
                TransitionEvent.InvestigationCompleted,
                targetPosition
            );
        }
    }

    public override void Exit()
    {
        awareness.PlayerIdentified -= OnPlayerIdentified;

        navigation.Stop();
    }

    private void OnPlayerIdentified(Transform player)
    {
        RequestTransition(
            TransitionEvent.PlayerDetected,
            player
        );
    }
}