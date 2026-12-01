using UnityEngine;

public class IdleState : State
{
    private readonly Awareness awareness;
    private readonly SoundAwareness soundAwareness;

    public override StateType Type => StateType.Idle;

    public IdleState(TransitionTable transitionTable, Awareness awareness, SoundAwareness soundAwareness) : base(transitionTable)
    {
        this.awareness = awareness;
        this.soundAwareness = soundAwareness;
    }

    public override void Enter()
    {
        awareness.PlayerIdentified += OnPlayerIdentified;
        awareness.InvestigationRequired += OnInvestigationRequired;

        soundAwareness.SoundDetected += OnSoundDetected;
    }

    public override void Exit()
    {
        awareness.PlayerIdentified -= OnPlayerIdentified;
        awareness.InvestigationRequired -= OnInvestigationRequired;

        soundAwareness.SoundDetected -= OnSoundDetected;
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
}