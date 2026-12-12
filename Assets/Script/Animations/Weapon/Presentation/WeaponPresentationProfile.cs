
using UnityEngine;
using System;

[Serializable]
public class WeaponMovementPose
{
    public MovementState movementState;

    public Vector3 positionOffset;

    public Vector3 rotationOffset;
}

[CreateAssetMenu(fileName = "WeaponPresentationProfile", menuName = "Weapons/Presentation Profile")]
public class WeaponPresentationProfile : ScriptableObject
{
    [Header("Movement State Poses")]
    public WeaponMovementPose[] movementPoses =
    {
        new WeaponMovementPose { movementState = MovementState.Standing },
        new WeaponMovementPose { movementState = MovementState.Sprinting },
        new WeaponMovementPose { movementState = MovementState.Crouching },
        new WeaponMovementPose { movementState = MovementState.Prone },
        new WeaponMovementPose { movementState = MovementState.Sliding },
        new WeaponMovementPose { movementState = MovementState.Jumping }
    };

    public float poseTransitionSpeed = 8f;

    [Header("Idle Sway")]
    public Vector3 idlePositionAmplitude = new Vector3(0.004f, 0.006f, 0.002f);
    public Vector3 idleRotationAmplitude = new Vector3(0.5f, 0.4f, 0.3f);
    public float idleFrequency = 2.5f;

    [Header("Walk Motion - Bobbing")]
    public float bobFrequency = 15f;
    public Vector3 bobPositionAmplitude = new Vector3(0.01f, 0.02f, 0.01f);
    public Vector3 bobRotationAmplitude = new Vector3(2f, 0f, 2f);

    [Header("Walk Motion - Movement")]
    public Vector3 walkPositionAmount = new Vector3(0.02f, 0.02f, 0.02f);
    public float maxWalkPositionOffset = 0.05f;
    public Vector3 walkRotationAmount = new Vector3(2f, 2f, 2f);
    public float maxWalkRotationAngle = 25f;

    [Header("Walk Motion - Smoothing")]
    public float movementSmoothSpeed = 5f;
    public float positionSmoothSpeed = 10f;
    public float rotationSmoothSpeed = 10f;

    [Header("Sprint Motion - Bobbing")]
    public float sprintBobFrequency = 20f;
    public Vector3 sprintBobPositionAmplitude;
    public Vector3 sprintBobRotationAmplitude;

    [Header("Sprint Motion - Movement")]
    public Vector3 sprintPositionAmount;
    public float maxSprintPositionOffset = 0.05f;
    public Vector3 sprintRotationAmount;
    public float maxSprintRotationAngle = 20f;

    [Header("Sprint Motion - Smoothing")]
    public float sprintMovementSmoothSpeed = 8f;
    public float sprintPositionSmoothSpeed = 12f;
    public float sprintRotationSmoothSpeed = 12f;

    [Header("Aim Lag - Position")]
    public float horizontalLagAmount = 0.0025f;
    public float verticalLagAmount = 0.002f;
    public float backwardLagAmount = 0.0015f;
    public float maxLagPositionOffset = 0.025f;

    [Header("Aim Lag - Rotation")]
    public float yawLagRotationAmount = 0.5f;
    public float pitchLagRotationAmount = 0.5f;
    public float maxLagRotationOffset = 5f;

    [Header("Aim Lag - Smoothing")]
    public float lagPositionSmoothTime = 0.08f;
    public float lagRotationSmoothSpeed = 14f;
}
