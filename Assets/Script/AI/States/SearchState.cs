using System;
using UnityEngine;

public class SearchState : State
{
    private readonly INavigation navigation;
    private readonly Awareness awareness;
    private readonly SoundAwareness soundAwareness;

    private const float SearchRadius = 8f;
    private const int MaxAttempts = 4;

    private int currentAttempt;

    private Vector3 targetPosition;

    public override StateType Type => StateType.Search;

    public SearchState(
        TransitionTable transitionTable,
        Awareness awareness,
        SoundAwareness soundAwareness,
        INavigation navigation) : base(transitionTable)
    {
        this.awareness = awareness;
        this.soundAwareness = soundAwareness;
        this.navigation = navigation;
    }

    public override void OnTransition(object data)
    {
        if (data is not Vector3 position)
            throw new ArgumentException("SearchState requires a target position.");

        targetPosition = position;
    }

    public override void Enter()
    {
        soundAwareness.SoundDetected += OnSoundDetected;
        awareness.InvestigationRequired += OnInvestigationRequired;
        awareness.PlayerIdentified += OnPlayerIdentified;

        currentAttempt = 0;

        navigation.Resume();

        if (!SelectNextDestination())
            RequestTransition(TransitionEvent.SearchCompleted);
    }

    public override void Update()
    {
        if (!ShouldSelectNextDestination())
            return;

        if (currentAttempt >= MaxAttempts)
        {
            RequestTransition(TransitionEvent.SearchCompleted);
            return;
        }

        if (!SelectNextDestination())
            RequestTransition(TransitionEvent.SearchCompleted);
    }

    public override void Exit()
    {
        soundAwareness.SoundDetected -= OnSoundDetected;
        awareness.InvestigationRequired -= OnInvestigationRequired;
        awareness.PlayerIdentified -= OnPlayerIdentified;

        navigation.Stop();
    }

    private bool SelectNextDestination()
    {
        for (int i = 0; i < MaxAttempts; i++)
        {
            Vector3 randomPosition = GetRandomPosition(
                targetPosition,
                SearchRadius
            );

            if (!navigation.TryGetValidPosition(
                randomPosition,
                2f,
                1.5f,
                out Vector3 validPosition))
            {
                continue;
            }

            if (!navigation.SetDestination(validPosition))
                continue;

            currentAttempt++;
            return true;
        }

        return false;
    }

    private Vector3 GetRandomPosition(Vector3 center, float radius)
    {
        Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * radius;

        return center + new Vector3(
            randomOffset.x,
            0f,
            randomOffset.y
        );
    }

    private void OnPlayerIdentified(Transform player)
    {
        RequestTransition(
            TransitionEvent.PlayerDetected,
            player
        );
    }

    private void OnInvestigationRequired(Vector3 position)
    {
        RequestTransition(
            TransitionEvent.InvestigationRequired,
            position
        );
    }

    private void OnSoundDetected(Vector3 position, float intensity)
    {
        RequestTransition(
            TransitionEvent.SoundDetected,
            position
        );
    }

    private bool ShouldSelectNextDestination()
    {
        if (navigation.HasReachedDestination)
            return true;

        if (navigation.HasPartialPath)
            return true;

        return false;
    }
}