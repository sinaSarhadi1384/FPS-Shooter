using UnityEngine;

public class SpaceChecker
{
    private readonly CharacterController controller;

    public SpaceChecker(CharacterController controller)
    {
        this.controller = controller;
    }

    public bool CanFit(float height)
    {
        Vector3 scale = controller.transform.lossyScale;

        float radius = controller.radius *
                       Mathf.Max(scale.x, scale.z);

        float worldHeight = height * scale.y;

        float skinWidth = controller.skinWidth * Mathf.Max(scale.x, scale.y, scale.z);

        float checkRadius = Mathf.Max(0.01f, radius - skinWidth);

        if (worldHeight < checkRadius * 2f)
            return false;

        float halfSegment = worldHeight / 2f - radius;

        Vector3 center = controller.transform.TransformPoint(
            new Vector3(
                controller.center.x,
                controller.center.y + (height - controller.height) / 2f,
                controller.center.z
            )
        );

        Vector3 point1 = center + Vector3.up * halfSegment;

        Vector3 point2 = center - Vector3.up * halfSegment + Vector3.up * skinWidth * 2f;

        Collider[] overlaps = Physics.OverlapCapsule(
            point1,
            point2,
            checkRadius,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider overlap in overlaps)
        {
            if (overlap.transform == controller.transform ||
                overlap.transform.IsChildOf(controller.transform))
            {
                continue;
            }

            return false;
        }

        return true;
    }
}
