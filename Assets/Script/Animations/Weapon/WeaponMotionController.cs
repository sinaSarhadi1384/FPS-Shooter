using UnityEngine;

public class WeaponMotionController : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;

    [Header("References")]
    [SerializeField] private WeaponPresentation weaponPresentation;
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Transform cameraRoot;

    private WeaponIdleSway idleSway;
    private WeaponWalkMotion walkMotion;
    private WeaponSprintMotion sprintMotion;
    private WeaponAimLag aimLag;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private MovementState currentMovementState;

    private Vector3 currentPosePosition;
    private Quaternion currentPoseRotation = Quaternion.identity;

    private Vector3 targetPosePosition;
    private Quaternion targetPoseRotation = Quaternion.identity;

    private void Awake()
    {
        if (weaponPresentation == null || weaponPresentation.Profile == null ||
            inputHandler == null || playerRoot == null ||
            cameraRoot == null || playerMovement == null)
        {
            Debug.LogError(
                "WeaponMotionController references are incomplete.",
                this
            );

            enabled = false;
            return;
        }

        idleSway = new WeaponIdleSway();
        walkMotion = new WeaponWalkMotion(inputHandler);
        sprintMotion = new WeaponSprintMotion(inputHandler);
        aimLag = new WeaponAimLag(playerRoot, cameraRoot);

        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;

        currentMovementState = playerMovement.CurrentState;
        UpdateTargetPose();
    }

    private void Update()
    {
        WeaponPresentationProfile profile = weaponPresentation.Profile;
        float deltaTime = Time.deltaTime;

        bool isSprinting =
            playerMovement.CurrentState == MovementState.Sprinting;

        idleSway.CalculateMotion(
            profile,
            out Vector3 idlePosition,
            out Quaternion idleRotation
        );

        walkMotion.CalculateMotion(
            profile,
            !isSprinting,
            deltaTime,
            out Vector3 walkPosition,
            out Quaternion walkRotation
        );

        sprintMotion.CalculateMotion(
            profile,
            isSprinting,
            deltaTime,
            out Vector3 sprintPosition,
            out Quaternion sprintRotation
        );

        aimLag.CalculateMotion(
            profile,
            deltaTime,
            out Vector3 lagPosition,
            out Quaternion lagRotation
        );

        UpdateMovementPose(deltaTime);

        Vector3 finalPosition =
            idlePosition +
            walkPosition +
            sprintPosition +
            lagPosition +
            currentPosePosition;

        Quaternion finalRotation =
            idleRotation *
            walkRotation *
            sprintRotation *
            lagRotation *
            currentPoseRotation;

        transform.localPosition = initialPosition + finalPosition;
        transform.localRotation = initialRotation * finalRotation;
    }

    private void UpdateTargetPose()
    {
        WeaponMovementPose[] poses = weaponPresentation.Profile.movementPoses;

        foreach (WeaponMovementPose pose in poses)
        {
            if (pose.movementState != currentMovementState)
                continue;

            targetPosePosition = pose.positionOffset;
            targetPoseRotation = Quaternion.Euler(pose.rotationOffset);

            return;
        }

        targetPosePosition = Vector3.zero;
        targetPoseRotation = Quaternion.identity;
    }

    private void UpdateMovementPose(float deltaTime)
    {
        MovementState newState = playerMovement.CurrentState;

        if (newState != currentMovementState)
        {
            currentMovementState = newState;
            UpdateTargetPose();
        }

        float blend = 1f - Mathf.Exp(
            -weaponPresentation.Profile.poseTransitionSpeed * deltaTime
        );

        currentPosePosition = Vector3.Lerp(
            currentPosePosition,
            targetPosePosition,
            blend
        );

        currentPoseRotation = Quaternion.Slerp(
            currentPoseRotation,
            targetPoseRotation,
            blend
        );
    }

    private void OnDisable()
    {
        transform.localPosition = initialPosition;
        transform.localRotation = initialRotation;
    }
}
