
using UnityEngine;

public class InvestigateState : State
{
    private readonly PlayerDetector playerDetector;
    private readonly INavigation navigation;

    private ChaseState chaseState;
    private SearchState searchState;

    private Vector3 targetPosition;

    public InvestigateState(StateMachine stateMachine, PlayerDetector playerDetector, INavigation navigation) : base(stateMachine)
    {
        this.playerDetector = playerDetector;
        this.navigation = navigation;
    }

    public void SetChaseState(ChaseState chaseState)
    {
        this.chaseState = chaseState;
    }

    public void SetSearchState(SearchState searchState)
    {
        this.searchState = searchState;
    }

    public void SetTargetPosition(Vector3 position)
    {
        targetPosition = position;
    }

    public override void Enter()
    {
        playerDetector.PlayerDetected += OnPlayerDetected;

        navigation.Resume();
        navigation.SetDestination(targetPosition);
    }

    public override void Update()
    {
        if (navigation.HasReachedDestination)
        {
            searchState.SetTargetPosition(targetPosition);
            RequestTransition(searchState);
        }
    }

    public override void Exit()
    {
        playerDetector.PlayerDetected -= OnPlayerDetected;

        navigation.Stop();
    }

    private void OnPlayerDetected(Transform player)
    {
        chaseState.SetTarget(player);

        RequestTransition(chaseState);
    }
}
