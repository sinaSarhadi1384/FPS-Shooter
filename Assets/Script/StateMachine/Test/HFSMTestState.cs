using UnityEngine;

namespace Game.StateMachines.Tests
{
    public class HFSMTestState : State<HFSMTestEvents>
    {
        private readonly string stateName;

        public HFSMTestState(string stateName)
        {
            this.stateName = stateName;
        }

        public override void Enter()
        {
            Debug.Log($"[HFSM] Enter: {stateName}");
        }

        public override void Update()
        {
            // Lifecycle Update
        }

        public override void Exit()
        {
            Debug.Log($"[HFSM] Exit: {stateName}");
        }

        public override void OnTransition(object data)
        {
            Debug.Log(
                $"[HFSM] Transition to {stateName} | Data: {data}");
        }

        public void Request(HFSMTestEvents transitionEvent, object data = null)
        {
            RequestTransition(transitionEvent, data);
        }
    }
}