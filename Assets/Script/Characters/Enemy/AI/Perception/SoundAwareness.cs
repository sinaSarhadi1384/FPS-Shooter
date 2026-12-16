using System;
using UnityEngine;

public class SoundAwareness : MonoBehaviour
{
    public event Action<Vector3, float> SoundDetected;

    [Header("Sound Awareness Settings")]
    [SerializeField] private float attentionThreshold = 5f;

    private Vector3 lastKnownSoundPosition;
    private float lastHeardSoundIntensity;

    public Vector3 LastKnownSoundPosition => lastKnownSoundPosition;
    public float LastHeardSoundIntensity => lastHeardSoundIntensity;

    public void ReportSoundObservation(Vector3 position, float intensity)
    {
        if (intensity <= 0f)
            return;

        lastKnownSoundPosition = position;
        lastHeardSoundIntensity = intensity;

        if (intensity < attentionThreshold)
            return;

        SoundDetected?.Invoke(lastKnownSoundPosition, lastHeardSoundIntensity);
    }
}
