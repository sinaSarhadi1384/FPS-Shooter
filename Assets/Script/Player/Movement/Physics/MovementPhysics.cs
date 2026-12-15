using UnityEngine;

public class MovementPhysics
{
    private readonly CharacterController controller;

    private float verticalVelocity;

    public Vector3 Velocity => controller.velocity;
    public float VerticalVelocity => verticalVelocity;

    public MovementPhysics(CharacterController controller)
    {
        this.controller = controller;
    }

    public void Move(Vector3 direction, float speed, bool isGrounded, float deltaTime)
    {
        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += Physics.gravity.y * deltaTime;
        }

        Vector3 horizontalVelocity = direction * speed;

        Vector3 velocity = horizontalVelocity +
                           Vector3.up * verticalVelocity;

        controller.Move(velocity * deltaTime);
    }

    public void Jump(float jumpHeight)
    {
        verticalVelocity = Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * jumpHeight
        );
    }
}
