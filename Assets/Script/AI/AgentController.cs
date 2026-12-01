
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Awareness))]
[RequireComponent(typeof(Vision))]
[RequireComponent(typeof(NavMeshNavigation))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(NavigationTargetTracker))]
public class AgentController : MonoBehaviour
{
    private Awareness awareness;
    private SoundAwareness soundAwareness;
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
        awareness = GetComponent<Awareness>();
        soundAwareness  = GetComponent<SoundAwareness>();
        navigation = GetComponent<NavMeshNavigation>();
        targetTracker = GetComponent<NavigationTargetTracker>();
    }

    private void InitializeStateMachine()
    {
        stateMachine = new StateMachine();

        IdleState idleState = new IdleState(
            stateMachine,
            awareness,
            soundAwareness
        );

        ChaseState chaseState = new ChaseState(
            stateMachine,
            awareness,
            targetTracker,
            navigation
        );

        InvestigateState investigateState = new InvestigateState(
            stateMachine,
            awareness,
            navigation
        );

        SearchState searchState = new SearchState(
            stateMachine,
            awareness,
            soundAwareness,
            navigation
        );

        idleState.SetChaseState(chaseState);
        idleState.SetInvestigateState(investigateState);

        chaseState.SetInvestigateState(investigateState);

        investigateState.SetChaseState(chaseState);
        investigateState.SetSearchState(searchState);

        searchState.SetChaseState(chaseState);
        searchState.SetIdleState(idleState);
        searchState.SetInvestigateState(investigateState);

        stateMachine.Initialize(idleState);
    }
}
