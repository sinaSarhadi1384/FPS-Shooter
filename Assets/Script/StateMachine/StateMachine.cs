using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Game.StateMachines
{
    public sealed class StateMachine<TEvent> where TEvent : notnull
    {
        private readonly HashSet<State<TEvent>> states = new();

        private readonly Dictionary<State<TEvent>, State<TEvent>> parents = new();

        private readonly Dictionary<State<TEvent>, List<State<TEvent>>> children = new();

        private readonly Dictionary<State<TEvent>, State<TEvent>> initialChildren = new();

        private readonly Dictionary<(State<TEvent>, TEvent), State<TEvent>> transitions = new();

        private readonly Queue<TransitionRequest> transitionQueue = new();

        private readonly List<State<TEvent>> activePath = new();

        private readonly ReadOnlyCollection<State<TEvent>> readOnlyActivePath;

        private State<TEvent> rootState;

        private const int MaxTransitionsPerQueueProcessing = 100;
        private bool isInitialized;
        private bool isRunning;
        private bool isProcessingQueue;
        private bool isChangingLifecycle;

        public State<TEvent> CurrentState => activePath.Count > 0 ? activePath[activePath.Count - 1] : null;

        public State<TEvent> RootState => rootState;

        public IReadOnlyList<State<TEvent>> ActiveStates => readOnlyActivePath;

        public bool IsInitialized => isInitialized;

        public bool IsRunning => isRunning;

        public StateMachine()
        {
            readOnlyActivePath = activePath.AsReadOnly();
        }

        public void AddState(State<TEvent> state, State<TEvent> parent = null)
        {
            EnsureNotInitialized();

            if (state == null)
                throw new ArgumentNullException(nameof(state));

            if (states.Contains(state))
                throw new InvalidOperationException("State is already registered.");

            if (parent != null && !states.Contains(parent))
                throw new ArgumentException("Parent state is not registered.");

            if (parent == null && rootState != null)
                throw new InvalidOperationException("Root state already exists.");

            state.Bind(this);

            states.Add(state);
            parents.Add(state, parent);
            children.Add(state, new List<State<TEvent>>());

            if (parent != null)
                children[parent].Add(state);
            else
                rootState = state;
        }

        public void SetInitialState(State<TEvent> parent, State<TEvent> initialChild)
        {
            EnsureNotInitialized();

            if (!states.Contains(parent))
                throw new ArgumentException("Parent state is not registered.");

            if (!states.Contains(initialChild))
                throw new ArgumentException("Initial child is not registered.");

            if (parents[initialChild] != parent)
                throw new ArgumentException(
                    "Initial child must be a direct child of the parent.");

            initialChildren[parent] = initialChild;
        }

        public void RemoveState(State<TEvent> state)
        {
            EnsureNotInitialized();

            if (state == null)
                throw new ArgumentNullException(nameof(state));

            if (!states.Contains(state))
                throw new ArgumentException("State is not registered.");

            if (children[state].Count > 0)
                throw new InvalidOperationException(
                    "Remove child states before removing their parent.");

            State<TEvent> parent = parents[state];

            if (parent != null)
            {
                children[parent].Remove(state);

                if (initialChildren.TryGetValue(parent, out State<TEvent> initialChild)
                    && initialChild == state)
                {
                    initialChildren.Remove(parent);
                }
            }
            else
            {
                rootState = null;
            }

            initialChildren.Remove(state);

            var transitionsToRemove = new List<(State<TEvent>, TEvent)>();

            foreach (var transition in transitions)
            {
                if (transition.Key.Item1 == state ||
                    transition.Value == state)
                {
                    transitionsToRemove.Add(transition.Key);
                }
            }

            foreach (var key in transitionsToRemove)
                transitions.Remove(key);

            states.Remove(state);
            parents.Remove(state);
            children.Remove(state);

            state.Unbind(this);
        }

        public void AddTransition(State<TEvent> source, TEvent transitionEvent, State<TEvent> target)
        {
            EnsureNotInitialized();

            if (!states.Contains(source))
                throw new ArgumentException("Source state is not registered.");

            if (!states.Contains(target))
                throw new ArgumentException("Target state is not registered.");

            transitions.Add((source, transitionEvent), target);
        }

        public bool RemoveTransition(State<TEvent> source, TEvent transitionEvent)
        {
            EnsureNotInitialized();

            if (!states.Contains(source))
                throw new ArgumentException("Source state is not registered.");

            return transitions.Remove((source, transitionEvent));
        }

        public void Initialize(State<TEvent> initialState)
        {
            if (isInitialized)
                throw new InvalidOperationException(
                    "StateMachine is already initialized.");

            if (initialState == null)
                throw new ArgumentNullException(nameof(initialState));

            if (initialState != rootState)
                throw new ArgumentException(
                    "Initial state must be the registered root state.");

            ValidateConfiguration();
            BuildInitialPath(initialState);

            isInitialized = true;

            Start();
        }

        public void Start()
        {
            if (!isInitialized)
                throw new InvalidOperationException(
                    "StateMachine has not been initialized.");

            if (isRunning)
                return;

            if (isProcessingQueue || isChangingLifecycle)
                throw new InvalidOperationException("Cannot start StateMachine during a state transition or lifecycle operation.");

            List<State<TEvent>> initialPath = BuildInitialPath(rootState);

            isChangingLifecycle = true;
            isRunning = true;

            try
            {
                activePath.AddRange(initialPath);

                foreach (State<TEvent> state in initialPath)
                {
                    if (!isRunning)
                        break;

                    state.Enter();
                }
            }
            finally
            {
                isChangingLifecycle = false;
            }

            if (isRunning)
                ProcessTransitionQueue();
        }
        
        public void Update()
        {
            if (!isRunning)
                return;

            State<TEvent>[] currentPath = activePath.ToArray();

            foreach (State<TEvent> state in currentPath)
            {
                if (!isRunning)
                    break;

                if (activePath.Contains(state))
                    state.Update();
            }

            if (isRunning)
                ProcessTransitionQueue();
        }

        public void Stop()
        {
            if (!isRunning)
                return;

            if (isProcessingQueue || isChangingLifecycle)
                throw new InvalidOperationException("Cannot stop StateMachine during a state transition or lifecycle operation.");

            isChangingLifecycle = true;
            isRunning = false;

            State<TEvent>[] currentPath = activePath.ToArray();

            activePath.Clear();
            transitionQueue.Clear();

            try
            {
                for (int i = currentPath.Length - 1; i >= 0; i--)
                    currentPath[i].Exit();
            }
            finally
            {
                activePath.Clear();
                transitionQueue.Clear();
                isChangingLifecycle = false;
            }
        }

        public void SendEvent(TEvent transitionEvent, object data = null)
        {
            if (!isInitialized)
                throw new InvalidOperationException(
                    "StateMachine has not been initialized.");

            if (!isRunning)
                return;

            State<TEvent> currentState = CurrentState;

            if (currentState == null)
                return;

            transitionQueue.Enqueue(
                new TransitionRequest(currentState, transitionEvent, data));
        }

        internal void RequestTransition(State<TEvent> requester, TEvent transitionEvent, object data)
        {
            if (!isInitialized)
                throw new InvalidOperationException(
                    "StateMachine has not been initialized.");

            if (!isRunning || !activePath.Contains(requester))
                return;

            transitionQueue.Enqueue(
                new TransitionRequest(requester, transitionEvent, data));
        }

        private void ProcessTransitionQueue()
        {
            if (isProcessingQueue)
                return;

            isProcessingQueue = true;

            int processedTransitions = 0;

            try
            {
                while (isRunning && transitionQueue.Count > 0)
                {
                    if (processedTransitions >= MaxTransitionsPerQueueProcessing)
                    {
                        transitionQueue.Clear();

                        throw new InvalidOperationException(
                            "Maximum transition limit exceeded. Possible infinite transition loop.");
                    }

                    TransitionRequest request = transitionQueue.Dequeue();

                    if (!activePath.Contains(request.Requester))
                        continue;

                    if (!TryGetTransition(
                        request.Requester,
                        request.Event,
                        out State<TEvent> target))
                    {
                        continue;
                    }

                    processedTransitions++;

                    ExecuteTransition(target, request.Data);
                }
            }
            finally
            {
                isProcessingQueue = false;
            }
        }

        private bool TryGetTransition(State<TEvent> source, TEvent transitionEvent, out State<TEvent> target)
        {
            State<TEvent> current = source;

            while (current != null)
            {
                if (transitions.TryGetValue(
                    (current, transitionEvent),
                    out target))
                {
                    return true;
                }

                current = parents[current];
            }

            target = null;
            return false;
        }

        private void ExecuteTransition(State<TEvent> target, object data)
        {
            List<State<TEvent>> targetPath = BuildInitialPath(target);

            int commonPathLength = 0;

            while (commonPathLength < activePath.Count && commonPathLength < targetPath.Count &&
                activePath[commonPathLength] == targetPath[commonPathLength])
            {
                commonPathLength++;
            }

            if (commonPathLength == activePath.Count && commonPathLength == targetPath.Count)
            {
                return;
            }

            target.OnTransition(data);

            for (int i = activePath.Count - 1; i >= commonPathLength; i--)
                activePath[i].Exit();

            activePath.RemoveRange(commonPathLength, activePath.Count - commonPathLength);

            for (int i = commonPathLength; i < targetPath.Count; i++)
            {
                State<TEvent> state = targetPath[i];

                activePath.Add(state);
                state.Enter();
            }
        }

        private List<State<TEvent>> BuildInitialPath(State<TEvent> state)
        {
            if (!states.Contains(state))
                throw new ArgumentException("State is not registered.");

            List<State<TEvent>> path = new();

            State<TEvent> current = state;

            while (current != null)
            {
                path.Add(current);
                current = parents[current];
            }

            path.Reverse();

            current = state;

            while (children[current].Count > 0)
            {
                if (!initialChildren.TryGetValue(current, out State<TEvent> initialChild))
                {
                    throw new InvalidOperationException(
                        $"State {current.GetType().Name} has children " +
                        "but no initial child is assigned.");
                }

                path.Add(initialChild);
                current = initialChild;
            }

            return path;
        }

        private void ValidateConfiguration()
        {
            if (rootState == null)
                throw new InvalidOperationException(
                    "StateMachine does not have a root state.");

            foreach (State<TEvent> state in states)
            {
                if (children[state].Count == 0)
                    continue;

                if (!initialChildren.TryGetValue(
                    state, out State<TEvent> initialChild))
                {
                    throw new InvalidOperationException(
                        $"State {state.GetType().Name} has children " +
                        "but no initial child is assigned.");
                }

                if (!children[state].Contains(initialChild))
                    throw new InvalidOperationException(
                        "Initial child is not a valid child of its parent.");
            }
        }

        private void EnsureNotInitialized()
        {
            if (isInitialized)
                throw new InvalidOperationException("StateMachine configuration cannot be changed after initialization.");
        }

        private readonly struct TransitionRequest
        {
            public readonly State<TEvent> Requester;
            public readonly TEvent Event;
            public readonly object Data;

            public TransitionRequest(State<TEvent> requester, TEvent transitionEvent, object data)
            {
                Requester = requester;
                Event = transitionEvent;
                Data = data;
            }
        }
    }
}
