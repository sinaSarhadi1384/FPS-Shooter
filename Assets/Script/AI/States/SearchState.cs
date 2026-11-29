
using UnityEngine;

public class SearchState : State
{
    private readonly PlayerDetector playerDetector;
    private readonly INavigation navigation;

    private ChaseState chaseState;
    private IdleState idleState;

    private readonly float searchDuration = 15f;
    private readonly float searchRadius = 8f;

    private const int MaxAttempts = 10;

    private float searchStartTime;
    private Vector3 targetPosition;

    public SearchState(StateMachine stateMachine, PlayerDetector playerDetector,
        INavigation navigation) : base(stateMachine)
    {
        this.playerDetector = playerDetector;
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

    public void SetTargetPosition(Vector3 position)
    {
        targetPosition = position;
    }

    public override void Enter()
    {
        playerDetector.PlayerDetected += OnPlayerDetected;

        searchStartTime = Time.time;

        navigation.Resume();
        SelectNextDestination();
    }

    public override void Update()
    {
        if (Time.time - searchStartTime >= searchDuration)
        {
            RequestTransition(idleState);
            return;
        }

        if (ShouldSelectNextDestination())
        {
            SelectNextDestination();
        }
    }

    public override void Exit()
    {
        playerDetector.PlayerDetected -= OnPlayerDetected;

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

            if (navigation.SetDestination(validPosition))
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

    private void OnPlayerDetected(Transform player)
    {
        chaseState.SetTarget(player);

        RequestTransition(chaseState);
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
