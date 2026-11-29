
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(PlayerDetector))]
[RequireComponent(typeof(NavMeshNavigation))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(NavigationTargetTracker))]
public class AgentController : MonoBehaviour
{
    private PlayerDetector playerDetector;
    private INavigation navigation;
    private NavigationTargetTracker targetTracker;

    private StateMachine stateMachine;

    private void Awake()
    {
        InitializeReferences();
        InitializeStateMachine();
    }

    private void Update()
    {
        stateMachine.Update();
    }

    private void InitializeReferences()
    {
        playerDetector = GetComponent<PlayerDetector>();
        navigation = GetComponent<NavMeshNavigation>();
        targetTracker = GetComponent<NavigationTargetTracker>();
    }

    private void InitializeStateMachine()
    {
        stateMachine = new StateMachine();

        IdleState idleState = new IdleState(
            stateMachine,
            playerDetector
        );

        ChaseState chaseState = new ChaseState(
            stateMachine,
            playerDetector,
            targetTracker,
            navigation
        );

        InvestigateState investigateState = new InvestigateState(
            stateMachine,
            playerDetector,
            navigation
        );

        SearchState searchState = new SearchState(
            stateMachine,
            playerDetector,
            navigation
        );

        idleState.SetChaseState(chaseState);

        chaseState.SetInvestigateState(investigateState);

        investigateState.SetChaseState(chaseState);
        investigateState.SetSearchState(searchState);

        searchState.SetChaseState(chaseState);
        searchState.SetIdleState(idleState);

        stateMachine.Initialize(idleState);
    }
}
