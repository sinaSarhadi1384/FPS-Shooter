using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField, Min(0f)] private float groundProbeDistance = 0.1f;

    private CharacterController controller;

    private MovementPhysics movementPhysics;
    private GroundChecker groundChecker;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        movementPhysics = new MovementPhysics(controller);

        groundChecker = new GroundChecker(
            controller,
            groundLayers,
            groundProbeDistance
        );
    }

    public void Move(Vector3 desiredVelocity)
    {
        Vector3 horizontalVelocity = Vector3.ProjectOnPlane(
            desiredVelocity,
            Vector3.up
        );

        float speed = horizontalVelocity.magnitude;

        Vector3 direction = speed > 0.001f
            ? horizontalVelocity / speed
            : Vector3.zero;

        bool isGrounded = groundChecker.IsGrounded(
            movementPhysics.VerticalVelocity
        );

        movementPhysics.Move(
            direction,
            speed,
            isGrounded,
            Time.deltaTime
        );
    }
}
