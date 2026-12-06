using UnityEngine;

public class WeaponWalkMotion : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputHandler inputHandler;

    [Header("Bobbing")]
    [SerializeField] private float bobFrequency = 15f;
    [SerializeField] private Vector3 bobPositionAmplitude =
        new Vector3(0.01f, 0.02f, 0.01f);
    [SerializeField] private Vector3 bobRotationAmplitude =
        new Vector3(2f, 0f, 2f);

    [Header("Position")]
    [SerializeField] private Vector3 positionAmount =
        new Vector3(0.02f, 0.02f, 0.02f);
    [SerializeField] private float maxPositionOffset = 0.05f;

    [Header("Rotation")]
    [SerializeField] private Vector3 rotationAmount =
        new Vector3(2f, 2f, 2f);
    [SerializeField] private float maxRotationAngle = 5f;

    [Header("Smoothing")]
    [SerializeField] private float movementSmoothSpeed = 5f;
    [SerializeField] private float positionSmoothSpeed = 10f;
    [SerializeField] private float rotationSmoothSpeed = 10f;

    private float bobTimer;
    private float movementWeight;

    private Vector3 currentPositionOffset;
    private Quaternion currentRotationOffset = Quaternion.identity;

    private void Update()
    {
        HandleWalkMotion();
    }

    private void HandleWalkMotion()
    {
        Vector2 moveInput = inputHandler.MoveInput;

        movementWeight = Mathf.MoveTowards(
            movementWeight,
            Mathf.Clamp01(moveInput.magnitude),
            movementSmoothSpeed * Time.deltaTime
        );

        if (movementWeight > 0.01f)
        {
            bobTimer += Time.deltaTime * bobFrequency;
        }

        Vector3 bobPosition = new Vector3(
            Mathf.Sin(bobTimer * 0.5f) * bobPositionAmplitude.x,
            Mathf.Sin(bobTimer) * bobPositionAmplitude.y,
            Mathf.Cos(bobTimer) * bobPositionAmplitude.z
        );

        Vector3 bobRotation = new Vector3(
            Mathf.Sin(bobTimer) * bobRotationAmplitude.x,
            Mathf.Cos(bobTimer * 0.5f) * bobRotationAmplitude.y,
            Mathf.Cos(bobTimer) * bobRotationAmplitude.z
        );

        Vector3 targetPositionOffset =
            Vector3.Scale(moveInput.x * Vector3.right +
                          moveInput.y * Vector3.forward, positionAmount)
            + bobPosition;

        targetPositionOffset *= movementWeight;

        targetPositionOffset = Vector3.ClampMagnitude(
            targetPositionOffset,
            maxPositionOffset
        );

        Vector3 targetRotation =
            Vector3.Scale(
                new Vector3(moveInput.y, moveInput.x, moveInput.x),
                rotationAmount
            ) + bobRotation;

        targetRotation *= movementWeight;

        targetRotation = Vector3.ClampMagnitude(
            targetRotation,
            maxRotationAngle
        );

        currentPositionOffset = Vector3.Lerp(
            currentPositionOffset,
            targetPositionOffset,
            positionSmoothSpeed * Time.deltaTime
        );

        currentRotationOffset = Quaternion.Slerp(
            currentRotationOffset,
            Quaternion.Euler(targetRotation),
            rotationSmoothSpeed * Time.deltaTime
        );

        Vector3 basePosition = transform.localPosition;
        Quaternion baseRotation = transform.localRotation;

        transform.localPosition = basePosition + currentPositionOffset;
        transform.localRotation = baseRotation * currentRotationOffset;
    }
}
