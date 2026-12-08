using UnityEngine;

public class WeaponAimLag
{
    private readonly Transform playerRoot;
    private readonly Transform cameraRoot;

    private Vector3 currentOffset;
    private Vector3 offsetVelocity;

    private Quaternion currentRotationOffset = Quaternion.identity;

    private float previousYaw;
    private float previousPitch;

    public WeaponAimLag(Transform playerRoot, Transform cameraRoot)
    {
        this.playerRoot = playerRoot;
        this.cameraRoot = cameraRoot;

        previousYaw = playerRoot.eulerAngles.y;
        previousPitch = GetPitch();
    }

    public void CalculateMotion(WeaponPresentationProfile profile, float deltaTime, out Vector3 positionOffset, out Quaternion rotationOffset)
    {
        float currentYaw = playerRoot.eulerAngles.y;
        float currentPitch = GetPitch();

        float yawDelta = Mathf.DeltaAngle(previousYaw, currentYaw);
        float pitchDelta = Mathf.DeltaAngle(previousPitch, currentPitch);

        previousYaw = currentYaw;
        previousPitch = currentPitch;

        Vector3 targetOffset = new Vector3(
            -yawDelta * profile.horizontalLagAmount,
            -pitchDelta * profile.verticalLagAmount,
            -Mathf.Sqrt(
                yawDelta * yawDelta +
                pitchDelta * pitchDelta
            ) * profile.backwardLagAmount
        );

        targetOffset = Vector3.ClampMagnitude(
            targetOffset,
            profile.maxLagPositionOffset
        );

        currentOffset = Vector3.SmoothDamp(
            currentOffset,
            targetOffset,
            ref offsetVelocity,
            profile.lagPositionSmoothTime,
            Mathf.Infinity,
            deltaTime
        );

        currentOffset = Vector3.ClampMagnitude(
            currentOffset,
            profile.maxLagPositionOffset
        );

        Quaternion targetRotationOffset = Quaternion.Euler(
            -pitchDelta * profile.pitchLagRotationAmount,
            -yawDelta * profile.yawLagRotationAmount,
            0f
        );

        targetRotationOffset = Quaternion.RotateTowards(
            Quaternion.identity,
            targetRotationOffset,
            profile.maxLagRotationOffset
        );

        float rotationBlend =
            1f - Mathf.Exp(-profile.lagRotationSmoothSpeed * deltaTime);

        currentRotationOffset = Quaternion.Slerp(
            currentRotationOffset,
            targetRotationOffset,
            rotationBlend
        );

        currentRotationOffset = Quaternion.RotateTowards(
            Quaternion.identity,
            currentRotationOffset,
            profile.maxLagRotationOffset
        );

        positionOffset = currentOffset;
        rotationOffset = currentRotationOffset;
    }

    private float GetPitch()
    {
        return Mathf.DeltaAngle(
            0f,
            cameraRoot.localEulerAngles.x
        );
    }
}