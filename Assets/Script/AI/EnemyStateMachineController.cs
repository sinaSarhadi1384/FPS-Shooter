using UnityEngine;
using UnityEngine.AI;
using Game.StateMachines;

[RequireComponent(typeof(Awareness))]
[RequireComponent(typeof(SoundAwareness))]
[RequireComponent(typeof(Hearing))]
[RequireComponent(typeof(Vision))]
[RequireComponent(typeof(NavMeshNavigation))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(NavigationTargetTracker))]
public class EnemyStateMachineController : MonoBehaviour
{
    private Awareness awareness;
    private SoundAwareness soundAwareness;
    private INavigation navigation;
    private NavigationTargetTracker targetTracker;

    private StateMachine<TransitionEvent> stateMachine;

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
        stateMachine = new StateMachine<TransitionEvent>();

        AgentRootState rootState = new();
        IdleState idleState = new(awareness, soundAwareness);
        AlertedState alertedState = new();

        ChaseState chaseState = new(
            awareness,
            targetTracker,
            navigation);

        InvestigateState investigateState = new(
            awareness,
            navigation);

        SearchState searchState = new(
            awareness,
            soundAwareness,
            navigation);

        RegisterStates(
            rootState,
            idleState,
            alertedState,
            chaseState,
            investigateState,
            searchState);

        RegisterTransitions(
            idleState,
            alertedState,
            chaseState,
            investigateState,
            searchState);

        stateMachine.Initialize(rootState);
    }

    private void RegisterStates(
        AgentRootState root,
        IdleState idle,
        AlertedState alerted,
        ChaseState chase,
        InvestigateState investigate,
        SearchState search)
    {
        stateMachine.AddState(root);

        stateMachine.AddState(idle, root);
        stateMachine.AddState(alerted, root);

        stateMachine.AddState(chase, alerted);
        stateMachine.AddState(investigate, alerted);
        stateMachine.AddState(search, alerted);

        stateMachine.SetInitialState(root, idle);
        stateMachine.SetInitialState(alerted, investigate);
    }

    private void RegisterTransitions(
        IdleState idle,
        AlertedState alerted,
        ChaseState chase,
        InvestigateState investigate,
        SearchState search)
    {
        stateMachine.AddTransition(
            idle,
            TransitionEvent.PlayerDetected,
            chase);

        stateMachine.AddTransition(
            idle,
            TransitionEvent.SoundDetected,
            investigate);

        stateMachine.AddTransition(
            idle,
            TransitionEvent.InvestigationRequired,
            investigate);

        stateMachine.AddTransition(
            alerted,
            TransitionEvent.PlayerDetected,
            chase);

        stateMachine.AddTransition(
            chase,
            TransitionEvent.PlayerLost,
            investigate);

        stateMachine.AddTransition(
            investigate,
            TransitionEvent.InvestigationCompleted,
            search);

        stateMachine.AddTransition(
            search,
            TransitionEvent.SoundDetected,
            investigate);

        stateMachine.AddTransition(
            search,
            TransitionEvent.InvestigationRequired,
            investigate);

        stateMachine.AddTransition(
            search,
            TransitionEvent.SearchCompleted,
            idle);
    }
}