
using System;

public class StateMachine
{
    private State currentState;
    private State pendingState;

    private bool isTransitioning;
    private bool isInitialized;

    public State CurrentState => currentState;

    public void Initialize(State initialState)
    {
        if (isInitialized)
            throw new InvalidOperationException("StateMachine is already initialized.");

        if (initialState == null)
            throw new ArgumentNullException(nameof(initialState));

        currentState = initialState;
        isInitialized = true;

        currentState.Enter();
        ProcessPendingTransitions();
    }

    public void Update()
    {
        if (!isInitialized || isTransitioning)
            return;

        currentState.Update();
    }

    public void ChangeState(State nextState)
    {
        if (nextState == null)
            throw new ArgumentNullException(nameof(nextState));

        if (!isInitialized)
            throw new InvalidOperationException("StateMachine has not been initialized.");

        if (isTransitioning)
        {
            pendingState = nextState;
            return;
        }

        if (currentState == nextState)
            return;

        isTransitioning = true;

        currentState.Exit();
        currentState = nextState;
        currentState.Enter();

        isTransitioning = false;

        ProcessPendingTransitions();
    }

    private void ProcessPendingTransitions()
    {
        while (pendingState != null)
        {
            State nextState = pendingState;
            pendingState = null;

            ChangeState(nextState);
        }
    }
}
