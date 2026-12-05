
using UnityEngine;

[ExecuteAlways]
public class WeaponGripController : MonoBehaviour
{
    [Header("IK Targets")]
    [SerializeField] private Transform _rightHandTarget;
    [SerializeField] private Transform _leftHandTarget;

    [Header("Weapon Grip Points")]
    [SerializeField] private Transform _rightGrip;
    [SerializeField] private Transform _leftGrip;

    private void OnEnable()
    {
        ApplyGripPoints();
    }

    private void OnValidate()
    {
        ApplyGripPoints();
    }

    private void ApplyGripPoints()
    {
        if (_rightHandTarget == null || _leftHandTarget == null ||
            _rightGrip == null || _leftGrip == null)
        {
            return;
        }

        AttachTarget(_rightHandTarget, _rightGrip);
        AttachTarget(_leftHandTarget, _leftGrip);
    }

    private void AttachTarget(Transform target, Transform grip)
    {
        if (target.parent == grip)
            return;

        target.SetParent(grip, false);
        target.localPosition = Vector3.zero;
        target.localRotation = Quaternion.identity;
    }
}
