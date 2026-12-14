using System;

namespace Game.StateMachines
{
    public abstract class State<TEvent> where TEvent : notnull
    {
        private StateMachine<TEvent> stateMachine;

        public virtual void Enter() { }

        public virtual void Update() { }

        public virtual void Exit() { }

        public virtual void OnTransition(object data) { }

        protected void RequestTransition(TEvent transitionEvent, object data = null)
        {
            if (stateMachine == null)
                throw new InvalidOperationException("State is not registered in a StateMachine.");

            stateMachine.RequestTransition(this, transitionEvent, data);
        }

        internal void Bind(StateMachine<TEvent> machine)
        {
            if (stateMachine != null && stateMachine != machine)
                throw new InvalidOperationException("State already belongs to another StateMachine.");

            stateMachine = machine;
        }

        internal void Unbind(StateMachine<TEvent> machine)
        {
            if (stateMachine == machine)
                stateMachine = null;
        }
    }
}
