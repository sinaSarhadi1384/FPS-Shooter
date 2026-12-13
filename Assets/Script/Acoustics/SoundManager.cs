using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public event Action<Vector3, float> SoundEmitted;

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

        SoundEmitted?.Invoke(position, intensity);
    }
}
