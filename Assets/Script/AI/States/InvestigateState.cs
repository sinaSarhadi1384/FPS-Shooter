
using UnityEngine;

public class InvestigateState : State
{
    private readonly Awareness awareness;
    private readonly INavigation navigation;

    private ChaseState chaseState;
    private SearchState searchState;

    private Vector3 targetPosition;

    public InvestigateState(StateMachine stateMachine, Awareness awareness, INavigation navigation) : base(stateMachine)
    {
        this.awareness = awareness;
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
        awareness.PlayerIdentified += OnPlayerIdentified;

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
        awareness.PlayerIdentified -= OnPlayerIdentified;

        navigation.Stop();
    }

    private void OnPlayerIdentified(Transform player)
    {
        chaseState.SetTarget(player);

        RequestTransition(chaseState);
    }
}
