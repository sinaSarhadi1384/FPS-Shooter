using UnityEngine;

public class PlayerAimController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraRoot;
    [SerializeField] private Transform spine02;
    [SerializeField] private Transform spineTarget;
    [SerializeField] private Transform weaponHolderPivot;

    private Quaternion initialTargetRotation;
    private Quaternion initialCameraLocalRotation;
    private Quaternion initialWeaponRotation;

    private Vector3 initialCameraOffset;
    private Vector3 initialWeaponOffset;

    private float initialPitch;

    private void Awake()
    {
        initialTargetRotation = spineTarget.localRotation;
        initialCameraLocalRotation = cameraRoot.localRotation;

        initialPitch = GetCameraPitch();

        Vector3 spinePosition =
            transform.InverseTransformPoint(spine02.position);

        initialCameraOffset =
            transform.InverseTransformPoint(cameraRoot.position)
            - spinePosition;

        initialWeaponOffset =
            transform.InverseTransformPoint(weaponHolderPivot.position)
            - spinePosition;

        initialWeaponRotation =
            Quaternion.Inverse(transform.rotation) *
            weaponHolderPivot.rotation;
    }

    private void Update()
    {
        ApplySpineAndWeaponAim();
    }

    private void LateUpdate()
    {
        ApplyCameraAim();
    }

    private Quaternion GetAimRotation()
    {
        float pitchDelta = GetCameraPitch() - initialPitch;

        return Quaternion.Euler(pitchDelta, 0f, 0f);
    }

    private void ApplySpineAndWeaponAim()
    {
        Quaternion aimRotation = GetAimRotation();

        spineTarget.localRotation =
            aimRotation * initialTargetRotation;

        Vector3 spinePosition = spine02.position;

        Vector3 weaponOffset =
            transform.rotation *
            (aimRotation * initialWeaponOffset);

        Quaternion weaponRotation =
            transform.rotation *
            aimRotation *
            initialWeaponRotation;

        weaponHolderPivot.SetPositionAndRotation(
            spinePosition + weaponOffset,
            weaponRotation
        );
    }

    private void ApplyCameraAim()
    {
        Quaternion aimRotation = GetAimRotation();

        Vector3 spinePosition = spine02.position;

        Vector3 cameraOffset =
            transform.rotation *
            (aimRotation * initialCameraOffset);

        Quaternion cameraRotation =
            transform.rotation *
            aimRotation *
            initialCameraLocalRotation;

        cameraRoot.SetPositionAndRotation(
            spinePosition + cameraOffset,
            cameraRotation
        );
    }

    private float GetCameraPitch()
    {
        return Mathf.DeltaAngle(
            0f,
            cameraRoot.localEulerAngles.x
        );
    }
}
