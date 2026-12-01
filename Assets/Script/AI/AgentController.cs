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
    private TransitionTable transitionTable;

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
        soundAwareness = GetComponent<SoundAwareness>();
        navigation = GetComponent<NavMeshNavigation>();
        targetTracker = GetComponent<NavigationTargetTracker>();
    }

    private void InitializeStateMachine()
    {
        stateMachine = new StateMachine();

        transitionTable = new TransitionTable(stateMachine);

        IdleState idleState = new IdleState(
            transitionTable,
            awareness,
            soundAwareness
        );

        ChaseState chaseState = new ChaseState(
            transitionTable,
            awareness,
            targetTracker,
            navigation
        );

        InvestigateState investigateState = new InvestigateState(
            transitionTable,
            awareness,
            navigation
        );

        SearchState searchState = new SearchState(
            transitionTable,
            awareness,
            soundAwareness,
            navigation
        );

        RegisterStates(
            idleState,
            chaseState,
            investigateState,
            searchState
        );

        RegisterTransitions();

        stateMachine.Initialize(idleState);
    }

    private void RegisterStates(params State[] states)
    {
        foreach (State state in states)
        {
            transitionTable.RegisterState(state);
        }
    }

    private void RegisterTransitions()
    {
        transitionTable.AddTransition(
            StateType.Idle,
            TransitionEvent.PlayerDetected,
            StateType.Chase
        );

        transitionTable.AddTransition(
            StateType.Idle,
            TransitionEvent.SoundDetected,
            StateType.Investigate
        );

        transitionTable.AddTransition(
            StateType.Idle,
            TransitionEvent.InvestigationRequired,
            StateType.Investigate
        );

        transitionTable.AddTransition(
            StateType.Chase,
            TransitionEvent.PlayerLost,
            StateType.Investigate
        );

        transitionTable.AddTransition(
            StateType.Investigate,
            TransitionEvent.PlayerDetected,
            StateType.Chase
        );

        transitionTable.AddTransition(
            StateType.Investigate,
            TransitionEvent.InvestigationCompleted,
            StateType.Search
        );

        transitionTable.AddTransition(
            StateType.Search,
            TransitionEvent.PlayerDetected,
            StateType.Chase
        );

        transitionTable.AddTransition(
            StateType.Search,
            TransitionEvent.SoundDetected,
            StateType.Investigate
        );

        transitionTable.AddTransition(
            StateType.Search,
            TransitionEvent.InvestigationRequired,
            StateType.Investigate
        );

        transitionTable.AddTransition(
            StateType.Search,
            TransitionEvent.SearchCompleted,
            StateType.Idle
        );
    }
}