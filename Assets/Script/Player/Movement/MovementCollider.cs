
using UnityEngine;

public class MovementCollider
{
    private readonly CapsuleCollider capsule;
    private readonly float smoothTime;

    private float targetHeight;
    private float heightVelocity;

    public bool IsChangingHeight =>
        Mathf.Abs(capsule.height - targetHeight) > 0.001f;

    public MovementCollider(
        CapsuleCollider capsule,
        float smoothTime)
    {
        this.capsule = capsule;
        this.smoothTime = smoothTime;

        targetHeight = capsule.height;
    }

    public void SetHeight(float height)
    {
        targetHeight = height;
    }

    public void Update(float deltaTime)
    {
        float currentHeight = Mathf.SmoothDamp(
            capsule.height,
            targetHeight,
            ref heightVelocity,
            smoothTime,
            Mathf.Infinity,
            deltaTime
        );

        if (Mathf.Abs(currentHeight - targetHeight) <= 0.001f)
        {
            currentHeight = targetHeight;
            heightVelocity = 0f;
        }

        ApplyHeight(currentHeight);
    }

    private void ApplyHeight(float height)
    {
        Vector3 center = capsule.center;
        center.y = height / 2f;

        capsule.height = height;
        capsule.center = center;
    }
}
