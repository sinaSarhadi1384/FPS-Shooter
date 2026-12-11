
using UnityEngine;

[DefaultExecutionOrder(100)]
public class PlayerAimController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraRoot;
    [SerializeField] private Transform spine02;
    [SerializeField] private Transform spineTarget;
    [SerializeField] private Transform weaponHolderPivot;

    private Quaternion initialTargetRotation;

    private Vector3 initialCameraOffset;
    private Vector3 initialWeaponOffset;
    private Quaternion initialWeaponRotation;

    private float initialPitch;

    private void Awake()
    {
        if (cameraRoot == null ||
            spine02 == null ||
            spineTarget == null ||
            weaponHolderPivot == null)
        {
            Debug.LogError(
                "PlayerAimController references are incomplete.",
                this
            );

            enabled = false;
            return;
        }

        initialTargetRotation = spineTarget.localRotation;
        initialPitch = GetCameraPitch();

        Vector3 spinePosition =
            transform.InverseTransformPoint(spine02.position);

        Vector3 cameraPosition =
            transform.InverseTransformPoint(cameraRoot.position);

        initialCameraOffset = cameraPosition - spinePosition;

        initialWeaponOffset =
            cameraRoot.InverseTransformPoint(weaponHolderPivot.position);

        initialWeaponRotation =
            Quaternion.Inverse(cameraRoot.rotation) *
            weaponHolderPivot.rotation;
    }

    private void Update()
    {
        Quaternion aimRotation = GetAimRotation();

        ApplySpineAim(aimRotation);
        ApplyCameraPosition(aimRotation);
        ApplyWeaponAim();
    }

    private void ApplySpineAim(Quaternion aimRotation)
    {
        spineTarget.localRotation =
            aimRotation * initialTargetRotation;
    }

    private void ApplyCameraPosition(Quaternion aimRotation)
    {
        Vector3 cameraOffset =
            transform.rotation *
            (aimRotation * initialCameraOffset);

        cameraRoot.position =
            spine02.position + cameraOffset;
    }

    private void ApplyWeaponAim()
    {
        weaponHolderPivot.SetPositionAndRotation(
            cameraRoot.TransformPoint(initialWeaponOffset),
            cameraRoot.rotation * initialWeaponRotation
        );
    }

    private Quaternion GetAimRotation()
    {
        float pitchDelta = GetCameraPitch() - initialPitch;

        return Quaternion.Euler(pitchDelta, 0f, 0f);
    }

    private float GetCameraPitch()
    {
        return Mathf.DeltaAngle(
            0f,
            cameraRoot.localEulerAngles.x
        );
    }
}
