
using UnityEngine;

public class SearchState : State
{
    private readonly INavigation navigation;
    private readonly Awareness awareness;
    private readonly SoundAwareness soundAwareness;

    private ChaseState chaseState;
    private IdleState idleState;
    private InvestigateState investigateState;

    private readonly float searchRadius = 8f;

    private const int MaxAttempts = 4;

    private int currentAttempt;

    private Vector3 targetPosition;

    public SearchState(StateMachine stateMachine, Awareness awareness, SoundAwareness soundAwareness, INavigation navigation) : base(stateMachine)
    {
        this.awareness = awareness;
        this.soundAwareness = soundAwareness;
        this.navigation = navigation;
    }

    public void SetChaseState(ChaseState chaseState)
    {
        this.chaseState = chaseState;
    }

    public void SetIdleState(IdleState idleState)
    {
        this.idleState = idleState;
    }

    public void SetInvestigateState(InvestigateState investigateState)
    {
        this.investigateState = investigateState;
    }

    public void SetTargetPosition(Vector3 position)
    {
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
            RequestTransition(idleState);
    }

    public override void Update()
    {
        if (!ShouldSelectNextDestination())
            return;

        if (currentAttempt >= MaxAttempts)
        {
            RequestTransition(idleState);
            return;
        }

        if (!SelectNextDestination())
            RequestTransition(idleState);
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
                searchRadius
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
        Vector2 randomOffset = Random.insideUnitCircle * radius;

        return center + new Vector3(
            randomOffset.x,
            0f,
            randomOffset.y
        );
    }

    private void OnPlayerIdentified(Transform player)
    {
        chaseState.SetTarget(player);

        RequestTransition(chaseState);
    }

    private void OnInvestigationRequired(Vector3 position)
    {
        investigateState.SetTargetPosition(position);

        RequestTransition(investigateState);
    }

    private bool ShouldSelectNextDestination()
    {
        if (navigation.HasReachedDestination)
            return true;

        if (navigation.HasPartialPath)
            return true;

        return false;
    }

    private void OnSoundDetected(Vector3 position, float intensity)
    {
        investigateState.SetTargetPosition(position);

        RequestTransition(investigateState);
    }
}
