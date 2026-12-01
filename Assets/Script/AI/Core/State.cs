public abstract class State
{
    protected TransitionTable transitionTable;

    protected State(TransitionTable transitionTable)
    {
        this.transitionTable = transitionTable;
    }

    public abstract StateType Type { get; }

    public virtual void Enter() { }
    public virtual void Update() { }
    public virtual void Exit() { }

    protected void RequestTransition(TransitionEvent transitionEvent, object data = null)
    {
        transitionTable.RequestTransition(transitionEvent, data);
    }

    public virtual void OnTransition(object data) { }
}