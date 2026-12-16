using System;
using UnityEngine;
using Game.StateMachines;

public class InvestigateState : State<TransitionEvent>
{
    private readonly Awareness awareness;
    private readonly INavigation navigation;

    private Vector3 targetPosition;

    public InvestigateState(
        Awareness awareness,
        INavigation navigation)
    {
        this.awareness = awareness;
        this.navigation = navigation;
    }

    public override void OnTransition(object data)
    {
        if (data is not Vector3 position)
            throw new ArgumentException(
                "InvestigateState requires a target position.");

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
                targetPosition);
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
            player);
    }
}