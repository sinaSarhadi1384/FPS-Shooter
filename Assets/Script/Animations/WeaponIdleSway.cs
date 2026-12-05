using UnityEngine;

public class WeaponIdleSway : MonoBehaviour
{
    [Header("Position")]
    [SerializeField] private Vector3 positionAmplitude =
        new Vector3(0.004f, 0.006f, 0.002f);

    [Header("Rotation")]
    [SerializeField] private Vector3 rotationAmplitude =
        new Vector3(0.5f, 0.4f, 0.3f);

    [Header("Speed")]
    [SerializeField] private float frequency = 2.5f;

    private const float TwoPi = Mathf.PI * 2f;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private void Awake()
    {
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    private void Update()
    {
        float time = Time.time * frequency * TwoPi;

        Vector3 positionOffset = new Vector3(
            Mathf.Sin(time) * positionAmplitude.x,
            Mathf.Sin(time * 0.85f + 1.3f) * positionAmplitude.y,
            Mathf.Sin(time * 1.15f + 2.1f) * positionAmplitude.z
        );

        Vector3 rotationOffset = new Vector3(
            Mathf.Sin(time * 0.9f + 2f) * rotationAmplitude.x,
            Mathf.Sin(time * 1.1f + 0.7f) * rotationAmplitude.y,
            Mathf.Sin(time * 0.8f + 1.8f) * rotationAmplitude.z
        );

        transform.localPosition = initialPosition + positionOffset;

        transform.localRotation =
            initialRotation * Quaternion.Euler(rotationOffset);
    }

    private void OnDisable()
    {
        transform.localPosition = initialPosition;
        transform.localRotation = initialRotation;
    }
}
