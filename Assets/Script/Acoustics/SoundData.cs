using UnityEngine;

public struct SoundData
{
    public Vector3 Position { get; }
    public float Intensity { get; }

    public SoundData(Vector3 position, float intensity)
    {
        Position = position;
        Intensity = intensity;
    }
}
