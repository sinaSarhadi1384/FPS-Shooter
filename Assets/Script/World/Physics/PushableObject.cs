using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PushableObject : MonoBehaviour
{
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Push(Vector3 direction, float force)
    {
        if (rb.isKinematic)
            return;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        rb.AddForce(
            direction.normalized * force,
            ForceMode.Impulse
        );
    }
}
