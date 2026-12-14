using UnityEngine.InputSystem;
using UnityEngine;

namespace Game.StateMachines.Tests
{
    public class HFSMTestController : MonoBehaviour
    {
        private StateMachine<HFSMTestEvents> stateMachine;

        private HFSMTestState root;
        private HFSMTestState combat;
        private HFSMTestState idle;
        private HFSMTestState attack;
        private HFSMTestState movement;
        private HFSMTestState walk;
        private HFSMTestState run;

        private void Start()
        {
            CreateStateMachine();
            stateMachine.Initialize(root);
        }

        private void Update()
        {
            if (stateMachine == null || !stateMachine.IsInitialized)
                return;

            stateMachine.Update();

            HandleInput();
        }

        private void CreateStateMachine()
        {
            stateMachine = new StateMachine<HFSMTestEvents>();

            root = new HFSMTestState("Root");
            combat = new HFSMTestState("Combat");
            idle = new HFSMTestState("Idle");
            attack = new HFSMTestState("Attack");
            movement = new HFSMTestState("Movement");
            walk = new HFSMTestState("Walk");
            run = new HFSMTestState("Run");

            stateMachine.AddState(root);
            stateMachine.AddState(combat, root);
            stateMachine.AddState(idle, combat);
            stateMachine.AddState(attack, combat);
            stateMachine.AddState(movement, root);
            stateMachine.AddState(walk, movement);
            stateMachine.AddState(run, movement);

            stateMachine.SetInitialState(root, combat);
            stateMachine.SetInitialState(combat, idle);
            stateMachine.SetInitialState(movement, walk);

            stateMachine.AddTransition(
                idle,
                HFSMTestEvents.ToAttack,
                attack);

            stateMachine.AddTransition(
                attack,
                HFSMTestEvents.ToIdle,
                idle);

            stateMachine.AddTransition(
                walk,
                HFSMTestEvents.ToRun,
                run);

            stateMachine.AddTransition(
                run,
                HFSMTestEvents.ToWalk,
                walk);

            stateMachine.AddTransition(
                root,
                HFSMTestEvents.ToMovement,
                movement);

            stateMachine.AddTransition(
                root,
                HFSMTestEvents.ToCombat,
                combat);
        }

        private void HandleInput()
        {
            Keyboard keyboard = Keyboard.current;

            if (keyboard == null)
                return;

            if (keyboard.digit1Key.wasPressedThisFrame)
                idle.Request(HFSMTestEvents.ToAttack);

            if (keyboard.digit2Key.wasPressedThisFrame)
                attack.Request(HFSMTestEvents.ToIdle);

            if (keyboard.digit3Key.wasPressedThisFrame)
                walk.Request(HFSMTestEvents.ToRun);

            if (keyboard.digit4Key.wasPressedThisFrame)
                run.Request(HFSMTestEvents.ToWalk);

            if (keyboard.digit5Key.wasPressedThisFrame)
                stateMachine.SendEvent(HFSMTestEvents.ToMovement);

            if (keyboard.digit6Key.wasPressedThisFrame)
                stateMachine.SendEvent(HFSMTestEvents.ToCombat);
        }
    }
}
