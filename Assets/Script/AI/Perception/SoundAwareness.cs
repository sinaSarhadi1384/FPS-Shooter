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

    public void ReportSoundObservation(SoundData soundData, float receivedIntensity)
    {
        if (receivedIntensity <= 0f)
            return;

        lastKnownSoundPosition = soundData.Position;
        lastHeardSoundIntensity = receivedIntensity;

        if (receivedIntensity < attentionThreshold)
            return;

        SoundDetected?.Invoke(lastKnownSoundPosition, lastHeardSoundIntensity);
    }
}
