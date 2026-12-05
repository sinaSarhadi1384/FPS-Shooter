
using UnityEngine;

public class MovementCollider
{
    private readonly CapsuleCollider capsule;
    private readonly Transform cameraRoot;

    private readonly float standingHeight;
    private readonly float cameraStandingHeight;
    private readonly float smoothTime;

    private float targetHeight;
    private float heightVelocity;

    public bool IsChangingHeight =>
        Mathf.Abs(capsule.height - targetHeight) > 0.001f;

    public MovementCollider(CapsuleCollider capsule, Transform cameraRoot, float standingHeight, float smoothTime)
    {
        this.capsule = capsule;
        this.cameraRoot = cameraRoot;
        this.standingHeight = standingHeight;
        this.smoothTime = smoothTime;

        cameraStandingHeight = cameraRoot.localPosition.y;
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

        Vector3 cameraPosition = cameraRoot.localPosition;

        cameraPosition.y =
            cameraStandingHeight - (standingHeight - height);

        cameraRoot.localPosition = cameraPosition;
    }
}
