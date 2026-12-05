using UnityEngine;

public class WeaponGripController : MonoBehaviour
{
    [Header("IK Targets")]
    [SerializeField] private Transform rightHandTarget;
    [SerializeField] private Transform leftHandTarget;

    [Header("Weapon Grip Points")]
    [SerializeField] private Transform rightGrip;
    [SerializeField] private Transform leftGrip;

    private void Update()
    {
        ApplyGripPoints();
    }

    private void ApplyGripPoints()
    {
        if (rightHandTarget == null || leftHandTarget == null ||
            rightGrip == null || leftGrip == null)
        {
            return;
        }

        rightHandTarget.SetPositionAndRotation(
            rightGrip.position,
            rightGrip.rotation
        );

        leftHandTarget.SetPositionAndRotation(
            leftGrip.position,
            leftGrip.rotation
        );
    }
}
