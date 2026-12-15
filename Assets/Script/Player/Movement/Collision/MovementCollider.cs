using UnityEngine;

public class MovementCollider
{
    private readonly CharacterController controller;
    private readonly float smoothTime;

    private readonly float initialHeight;
    private readonly float initialBottom;
    private readonly Vector3 initialCenter;

    private float targetHeight;
    private float heightVelocity;

    public bool IsChangingHeight => Mathf.Abs(controller.height - targetHeight) > 0.001f;

    public MovementCollider(CharacterController controller, float smoothTime)
    {
        this.controller = controller;
        this.smoothTime = smoothTime;

        initialHeight = controller.height;
        initialCenter = controller.center;
        initialBottom = initialCenter.y - initialHeight / 2f;

        targetHeight = initialHeight;
    }

    public void SetHeight(float height)
    {
        targetHeight = Mathf.Max(height, controller.radius * 2f);
    }

    public void Update(float deltaTime)
    {
        float currentHeight = Mathf.SmoothDamp(
            controller.height,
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
        Vector3 center = initialCenter;

        center.y = initialBottom + height / 2f;

        controller.height = height;
        controller.center = center;
    }
}
