
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Animations.Rigging;

[System.Serializable]
public struct WeaponGripData : IAnimationJobData
{
    [SyncSceneToStream]
    public Transform rightGrip;

    [SyncSceneToStream]
    public Transform leftGrip;

    public Transform rightHandTarget;
    public Transform leftHandTarget;

    public bool IsValid()
    {
        return rightGrip != null &&
               leftGrip != null &&
               rightHandTarget != null &&
               leftHandTarget != null;
    }

    public void SetDefaultValues()
    {
        rightGrip = null;
        leftGrip = null;
        rightHandTarget = null;
        leftHandTarget = null;
    }
}

public struct WeaponGripJob : IWeightedAnimationJob
{
    public ReadOnlyTransformHandle rightGrip;
    public ReadOnlyTransformHandle leftGrip;

    public ReadWriteTransformHandle rightHandTarget;
    public ReadWriteTransformHandle leftHandTarget;

    public FloatProperty jobWeight { get; set; }

    public void ProcessRootMotion(AnimationStream stream)
    {
    }

    public void ProcessAnimation(AnimationStream stream)
    {
        float weight = jobWeight.Get(stream);

        if (weight <= 0f)
            return;

        rightGrip.GetGlobalTR(
            stream,
            out Vector3 rightPosition,
            out Quaternion rightRotation
        );

        leftGrip.GetGlobalTR(
            stream,
            out Vector3 leftPosition,
            out Quaternion leftRotation
        );

        rightHandTarget.GetGlobalTR(
            stream,
            out Vector3 currentRightPosition,
            out Quaternion currentRightRotation
        );

        leftHandTarget.GetGlobalTR(
            stream,
            out Vector3 currentLeftPosition,
            out Quaternion currentLeftRotation
        );

        rightHandTarget.SetGlobalTR(
            stream,
            Vector3.Lerp(currentRightPosition, rightPosition, weight),
            Quaternion.Slerp(currentRightRotation, rightRotation, weight)
        );

        leftHandTarget.SetGlobalTR(
            stream,
            Vector3.Lerp(currentLeftPosition, leftPosition, weight),
            Quaternion.Slerp(currentLeftRotation, leftRotation, weight)
        );
    }
}

public class WeaponGripBinder :
    AnimationJobBinder<WeaponGripJob, WeaponGripData>
{
    public override WeaponGripJob Create(
        Animator animator,
        ref WeaponGripData data,
        Component component)
    {
        return new WeaponGripJob
        {
            rightGrip = ReadOnlyTransformHandle.Bind(
                animator,
                data.rightGrip
            ),

            leftGrip = ReadOnlyTransformHandle.Bind(
                animator,
                data.leftGrip
            ),

            rightHandTarget = ReadWriteTransformHandle.Bind(
                animator,
                data.rightHandTarget
            ),

            leftHandTarget = ReadWriteTransformHandle.Bind(
                animator,
                data.leftHandTarget
            ),

            jobWeight = FloatProperty.Bind(
                animator,
                component,
                "m_Weight"
            )
        };
    }

    public override void Destroy(WeaponGripJob job)
    {
    }
}

[AddComponentMenu("Animation Rigging/Weapon Grip Controller")]
public class WeaponGripController :
    RigConstraint<WeaponGripJob, WeaponGripData, WeaponGripBinder>
{
    private void Awake()
    {
        if (Application.isPlaying)
            weight = 0f;
    }

    private void Update()
    {
        if (!Application.isPlaying)
            return;

        if (!data.IsValid())
            return;

        data.rightHandTarget.SetPositionAndRotation(
            data.rightGrip.position,
            data.rightGrip.rotation
        );

        data.leftHandTarget.SetPositionAndRotation(
            data.leftGrip.position,
            data.leftGrip.rotation
        );
    }
}
