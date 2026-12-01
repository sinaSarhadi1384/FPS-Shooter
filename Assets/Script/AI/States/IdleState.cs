
using UnityEngine;

public class IdleState : State
{
    private readonly Awareness awareness;
    private readonly SoundAwareness soundAwareness;

    private ChaseState chaseState;
    private InvestigateState investigateState;

    public IdleState(StateMachine stateMachine, Awareness awareness, SoundAwareness soundAwareness) : base(stateMachine)
    {
        this.awareness = awareness;
        this.soundAwareness = soundAwareness;
    }

    public void SetChaseState(ChaseState chaseState)
    {
        this.chaseState = chaseState;
    }

    public void SetInvestigateState(InvestigateState investigateState)
    {
        this.investigateState = investigateState;
    }

    public override void Enter()
    {
        awareness.PlayerIdentified += OnPlayerIdentified;
        awareness.InvestigationRequired += OnInvestigationRequired;

        soundAwareness.SoundDetected += OnSoundDetected;
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        awareness.PlayerIdentified -= OnPlayerIdentified;
        awareness.InvestigationRequired -= OnInvestigationRequired;

        soundAwareness.SoundDetected -= OnSoundDetected;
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

    private void OnSoundDetected(Vector3 position, float intensity)
    {
        investigateState.SetTargetPosition(position);
        RequestTransition(investigateState);
    }
}
