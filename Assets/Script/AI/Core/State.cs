public abstract class State
{
    protected StateMachine stateMachine;

    protected State(StateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    public abstract void Enter();

    public abstract void Update();

    public abstract void Exit();

    protected void RequestTransition(State nextState)
    {
        stateMachine.ChangeState(nextState);
    }
}
