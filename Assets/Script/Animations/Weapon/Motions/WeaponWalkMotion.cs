using UnityEngine;

public class WeaponWalkMotion
{
    private readonly InputHandler inputHandler;

    private float bobTimer;
    private float movementWeight;

    private Vector3 currentPositionOffset;
    private Quaternion currentRotationOffset = Quaternion.identity;

    public WeaponWalkMotion(InputHandler inputHandler)
    {
        this.inputHandler = inputHandler;
    }

    public void CalculateMotion(
        WeaponPresentationProfile profile,
        bool isActive,
        float deltaTime,
        out Vector3 positionOffset,
        out Quaternion rotationOffset)
    {
        Vector2 moveInput = isActive
            ? inputHandler.MoveInput
            : Vector2.zero;

        float targetWeight = isActive
            ? Mathf.Clamp01(moveInput.magnitude)
            : 0f;

        movementWeight = Mathf.MoveTowards(
            movementWeight,
            targetWeight,
            profile.movementSmoothSpeed * deltaTime
        );

        if (movementWeight > 0.01f)
            bobTimer += deltaTime * profile.bobFrequency;

        Vector3 bobPosition = new Vector3(
            Mathf.Sin(bobTimer * 0.5f) * profile.bobPositionAmplitude.x,
            Mathf.Sin(bobTimer) * profile.bobPositionAmplitude.y,
            Mathf.Cos(bobTimer) * profile.bobPositionAmplitude.z
        );

        Vector3 bobRotation = new Vector3(
            Mathf.Sin(bobTimer) * profile.bobRotationAmplitude.x,
            Mathf.Cos(bobTimer * 0.5f) * profile.bobRotationAmplitude.y,
            Mathf.Cos(bobTimer) * profile.bobRotationAmplitude.z
        );

        Vector3 targetPositionOffset =
            Vector3.Scale(
                moveInput.x * Vector3.right +
                moveInput.y * Vector3.forward,
                profile.walkPositionAmount
            ) + bobPosition;

        targetPositionOffset *= movementWeight;

        targetPositionOffset = Vector3.ClampMagnitude(
            targetPositionOffset,
            profile.maxWalkPositionOffset
        );

        Vector3 targetRotation = Vector3.Scale(
            new Vector3(moveInput.y, moveInput.x, -moveInput.x),
            profile.walkRotationAmount
        ) + bobRotation;

        targetRotation *= movementWeight;

        targetRotation = Vector3.ClampMagnitude(
            targetRotation,
            profile.maxWalkRotationAngle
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
