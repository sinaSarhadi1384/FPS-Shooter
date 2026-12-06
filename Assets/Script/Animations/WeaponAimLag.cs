using UnityEngine;

public class WeaponAimLag : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Transform cameraRoot;

    [Header("Position Lag")]
    [SerializeField] private float horizontalAmount = 0.0025f;
    [SerializeField] private float verticalAmount = 0.002f;
    [SerializeField] private float backwardAmount = 0.0015f;
    [SerializeField] private float maxPositionOffset = 0.025f;

    [Header("Rotation Lag")]
    [SerializeField] private float yawRotationAmount = 0.5f;
    [SerializeField] private float pitchRotationAmount = 0.5f;
    [SerializeField] private float maxRotationOffset = 5f;

    [Header("Smoothing")]
    [SerializeField] private float positionSmoothTime = 0.08f;
    [SerializeField] private float rotationSmoothSpeed = 14f;

    private Vector3 currentOffset;
    private Vector3 offsetVelocity;

    private Quaternion currentRotationOffset = Quaternion.identity;

    private float previousYaw;
    private float previousPitch;

    private void Awake()
    {
        previousYaw = playerRoot.eulerAngles.y;
        previousPitch = GetPitch();
    }

    private void Update()
    {
        ApplyAimLag();
    }

    private void ApplyAimLag()
    {
        float currentYaw = playerRoot.eulerAngles.y;
        float currentPitch = GetPitch();

        float yawDelta = Mathf.DeltaAngle(previousYaw, currentYaw);
        float pitchDelta = Mathf.DeltaAngle(previousPitch, currentPitch);

        previousYaw = currentYaw;
        previousPitch = currentPitch;

        Vector3 targetOffset = new Vector3(
            -yawDelta * horizontalAmount,
            -pitchDelta * verticalAmount,
            -Mathf.Sqrt(
                yawDelta * yawDelta +
                pitchDelta * pitchDelta
            ) * backwardAmount
        );

        targetOffset = Vector3.ClampMagnitude(
            targetOffset,
            maxPositionOffset
        );

        currentOffset = Vector3.SmoothDamp(
            currentOffset,
            targetOffset,
            ref offsetVelocity,
            positionSmoothTime
        );

        currentOffset = Vector3.ClampMagnitude(
            currentOffset,
            maxPositionOffset
        );

        Quaternion targetRotationOffset = Quaternion.Euler(
            -pitchDelta * pitchRotationAmount,
            -yawDelta * yawRotationAmount,
            0f
        );

        targetRotationOffset = Quaternion.RotateTowards(
            Quaternion.identity,
            targetRotationOffset,
            maxRotationOffset
        );

        float rotationBlend =
            1f - Mathf.Exp(-rotationSmoothSpeed * Time.deltaTime);

        currentRotationOffset = Quaternion.Slerp(
            currentRotationOffset,
            targetRotationOffset,
            rotationBlend
        );

        currentRotationOffset = Quaternion.RotateTowards(
            Quaternion.identity,
            currentRotationOffset,
            maxRotationOffset
        );

        Vector3 basePosition = transform.localPosition;
        Quaternion baseRotation = transform.localRotation;

        transform.localPosition = basePosition + currentOffset;
        transform.localRotation = baseRotation * currentRotationOffset;
    }

    private float GetPitch()
    {
        return Mathf.DeltaAngle(
            0f,
            cameraRoot.localEulerAngles.x
        );
    }
}
