using UnityEngine;

public class WeaponIdleSway
{
    private const float TwoPi = Mathf.PI * 2f;

    public void CalculateMotion(WeaponPresentationProfile profile, out Vector3 positionOffset, out Quaternion rotationOffset)
    {
        float time = Time.time * profile.idleFrequency * TwoPi;

        positionOffset = new Vector3(
            Mathf.Sin(time) * profile.idlePositionAmplitude.x,
            Mathf.Sin(time * 0.85f + 1.3f) * profile.idlePositionAmplitude.y,
            Mathf.Sin(time * 1.15f + 2.1f) * profile.idlePositionAmplitude.z
        );

        Vector3 rotation = new Vector3(
            Mathf.Sin(time * 0.9f + 2f) * profile.idleRotationAmplitude.x,
            Mathf.Sin(time * 1.1f + 0.7f) * profile.idleRotationAmplitude.y,
            Mathf.Sin(time * 0.8f + 1.8f) * profile.idleRotationAmplitude.z
        );

        rotationOffset = Quaternion.Euler(rotation);
    }
}
