using System;
using System.Collections.Generic;

public class TransitionTable
{
    private readonly StateMachine stateMachine;

    private readonly Dictionary<StateType, State> states = new();

    private readonly Dictionary<(StateType, TransitionEvent), StateType> transitions = new();

    public TransitionTable(StateMachine stateMachine)
    {
        this.stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
    }

    public void RegisterState(State state)
    {
        if (state == null)
            throw new ArgumentNullException(nameof(state));

        states.Add(state.Type, state);
    }

    public void AddTransition(
        StateType source,
        TransitionEvent transitionEvent,
        StateType target)
    {
        if (!states.ContainsKey(source))
            throw new ArgumentException($"Source state {source} is not registered.");

        if (!states.ContainsKey(target))
            throw new ArgumentException($"Target state {target} is not registered.");

        transitions.Add(
            (source, transitionEvent),
            target
        );
    }

    public void RequestTransition(
        TransitionEvent transitionEvent,
        object data = null)
    {
        State currentState = stateMachine.CurrentState;

        if (currentState == null)
            return;

        if (!transitions.TryGetValue(
                (currentState.Type, transitionEvent),
                out StateType targetType))
        {
            return;
        }

        if (!states.TryGetValue(targetType, out State targetState))
            return;

        targetState.OnTransition(data);

        stateMachine.ChangeState(targetState);
    }
}