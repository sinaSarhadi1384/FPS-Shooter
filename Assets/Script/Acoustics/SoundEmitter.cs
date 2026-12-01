using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    public void Emit(float intensity)
    {
        if (SoundManager.Instance == null)
            return;

        SoundManager.Instance.EmitSound(transform.position, intensity);
    }
}