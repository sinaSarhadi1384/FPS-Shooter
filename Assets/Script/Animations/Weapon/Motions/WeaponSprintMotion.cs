
using UnityEngine;

public class WeaponSprintMotion
{
    private readonly InputHandler inputHandler;

    private float bobTimer;
    private float movementWeight;

    private Vector3 currentPositionOffset;
    private Quaternion currentRotationOffset = Quaternion.identity;

    public WeaponSprintMotion(InputHandler inputHandler)
    {
        this.inputHandler = inputHandler;
    }

    public void CalculateMotion(
        WeaponPresentationProfile profile,
        bool isSprinting,
        float deltaTime,
        out Vector3 positionOffset,
        out Quaternion rotationOffset)
    {
        Vector2 moveInput = isSprinting
            ? inputHandler.MoveInput
            : Vector2.zero;

        movementWeight = Mathf.MoveTowards(
            movementWeight,
            Mathf.Clamp01(moveInput.magnitude),
            profile.movementSmoothSpeed * deltaTime
        );

        if (movementWeight > 0.01f)
            bobTimer += deltaTime * profile.sprintBobFrequency;

        Vector3 bobPosition = new Vector3(
            Mathf.Sin(bobTimer * 0.5f) * profile.sprintBobPositionAmplitude.x,
            Mathf.Cos(bobTimer) * profile.sprintBobPositionAmplitude.y,
            Mathf.Cos(bobTimer) * profile.sprintBobPositionAmplitude.z
        );

        Vector3 bobRotation = new Vector3(
            Mathf.Sin(bobTimer) * profile.sprintBobRotationAmplitude.x,
            Mathf.Cos(bobTimer * 0.5f) * profile.sprintBobRotationAmplitude.y,
            Mathf.Sin(bobTimer) * profile.sprintBobRotationAmplitude.z
        );

        Vector3 targetPositionOffset =
            Vector3.Scale(
                moveInput.x * Vector3.right +
                moveInput.y * Vector3.forward,
                profile.sprintPositionAmount
            ) + bobPosition;

        targetPositionOffset *= movementWeight;

        targetPositionOffset = Vector3.ClampMagnitude(
            targetPositionOffset,
            profile.maxSprintPositionOffset
        );

        Vector3 targetRotation = Vector3.Scale(
            new Vector3(moveInput.y, moveInput.x, -moveInput.x),
            profile.sprintRotationAmount
        ) + bobRotation;

        targetRotation *= movementWeight;

        targetRotation = Vector3.ClampMagnitude(
            targetRotation,
            profile.maxSprintRotationAngle
        );

        currentPositionOffset = Vector3.Lerp(
            currentPositionOffset,
            targetPositionOffset,
            profile.positionSmoothSpeed * deltaTime
        );

        currentRotationOffset = Quaternion.Slerp(
            currentRotationOffset,
            Quaternion.Euler(targetRotation),
            profile.rotationSmoothSpeed * deltaTime
        );

        positionOffset = currentPositionOffset;
        rotationOffset = currentRotationOffset;
    }
}
