using UnityEngine;

public class GroundChecker
{
    private readonly CapsuleCollider capsule;
    private readonly LayerMask groundLayers;
    private readonly float checkRadius;
    private readonly float checkDistance;

    public GroundChecker(CapsuleCollider capsule, LayerMask groundLayers, float checkRadius, float checkDistance)
    {
        this.capsule = capsule;
        this.groundLayers = groundLayers;
        this.checkRadius = checkRadius;
        this.checkDistance = checkDistance;
    }

    public bool IsGrounded()
    {
        Bounds bounds = capsule.bounds;

        Vector3 origin = bounds.center - Vector3.up * (bounds.extents.y - checkRadius);

        origin += Vector3.up * checkDistance;

        return Physics.SphereCast(
            origin,
            checkRadius,
            Vector3.down,
            out _,
            checkDistance + 0.05f,
            groundLayers,
            QueryTriggerInteraction.Ignore
        );
    }
}
