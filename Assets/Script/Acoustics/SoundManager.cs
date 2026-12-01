using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public event Action<SoundData> SoundEmitted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void EmitSound(Vector3 position, float intensity)
    {
        if (intensity <= 0f)
            return;

        SoundData soundData = new SoundData(position, intensity);

        SoundEmitted?.Invoke(soundData);
    }
}
