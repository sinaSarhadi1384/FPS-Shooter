using UnityEngine;

public class SpaceChecker
{
    private readonly CapsuleCollider capsule;

    public SpaceChecker(CapsuleCollider capsule)
    {
        this.capsule = capsule;
    }

    public bool CanFit(float height)
    {
        Vector3 scale = capsule.transform.lossyScale;

        float radius = capsule.radius * Mathf.Max(scale.x, scale.z);
        float worldHeight = height * scale.y;

        radius = Mathf.Min(radius, worldHeight / 2f);

        float halfSegment = worldHeight / 2f - radius;

        Vector3 center = capsule.transform.TransformPoint(
            new Vector3(
                capsule.center.x,
                height / 2f,
                capsule.center.z
            )
        );

        Vector3 point1 = center + Vector3.up * halfSegment;
        Vector3 point2 = center - Vector3.up * halfSegment;

        Collider[] overlaps = Physics.OverlapCapsule(
            point1,
            point2,
            radius,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider overlap in overlaps)
        {
            if (overlap == capsule ||
                overlap.attachedRigidbody == capsule.attachedRigidbody)
            {
                continue;
            }

            return false;
        }

        return true;
    }
}
