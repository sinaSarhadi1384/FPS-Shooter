
using UnityEngine;

public class MovementPhysics
{
    private readonly Rigidbody rb;

    public MovementPhysics(Rigidbody rb)
    {
        this.rb = rb;
    }

    public void Move(Vector3 direction, float speed)
    {
        Vector3 velocity = direction * speed;

        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
    }

    public void Jump(float jumpHeight)
    {
        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x,
            Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * jumpHeight),
            rb.linearVelocity.z
        );
    }
}
