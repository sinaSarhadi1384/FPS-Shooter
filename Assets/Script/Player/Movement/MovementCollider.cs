using UnityEngine;

public class MovementCollider
{
    private readonly CapsuleCollider capsule;

    public MovementCollider(CapsuleCollider capsule)
    {
        this.capsule = capsule;
    }

    public void SetHeight(float height)
    {
        Vector3 center = capsule.center;

        center.y = height / 2f;

        capsule.height = height;
        capsule.center = center;
    }
}
