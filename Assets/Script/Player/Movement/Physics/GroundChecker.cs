
using UnityEngine;

public class GroundChecker
{
    private readonly CharacterController controller;
    private readonly LayerMask groundLayers;
    private readonly float probeDistance;

    private readonly RaycastHit[] hits = new RaycastHit[8];

    public GroundChecker(
        CharacterController controller,
        LayerMask groundLayers,
        float probeDistance)
    {
        this.controller = controller;
        this.groundLayers = groundLayers;
        this.probeDistance = probeDistance;
    }

    public bool IsGrounded(float verticalVelocity)
    {
        if (verticalVelocity > 0.01f)
            return false;

        Bounds bounds = controller.bounds;

        float scale = Mathf.Max(
            Mathf.Abs(controller.transform.lossyScale.x),
            Mathf.Abs(controller.transform.lossyScale.z)
        );

        float radius = controller.radius * scale * 0.85f;

        float skinWidth = controller.skinWidth * scale;

        Vector3 origin = new Vector3(
            bounds.center.x,
            bounds.min.y + radius + skinWidth,
            bounds.center.z
        );

        float castDistance = probeDistance + skinWidth;

        int hitCount = Physics.SphereCastNonAlloc(
            origin,
            radius,
            Vector3.down,
            hits,
            castDistance,
            groundLayers,
            QueryTriggerInteraction.Ignore
        );

        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = hits[i].collider;

            if (hitCollider == null)
                continue;

            Transform hitTransform = hitCollider.transform;

            if (hitTransform == controller.transform ||
                hitTransform.IsChildOf(controller.transform))
            {
                continue;
            }

            float angle = Vector3.Angle(
                hits[i].normal,
                Vector3.up
            );

            if (angle <= controller.slopeLimit)
                return true;
        }

        return false;
    }
}
