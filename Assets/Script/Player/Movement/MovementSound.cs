using UnityEngine;

[RequireComponent(typeof(SoundEmitter))]
public class MovementSound : MonoBehaviour
{
    [Header("Movement Intensities")]
    [SerializeField] private float walkIntensity = 6f;
    [SerializeField] private float sprintIntensity = 12f;
    [SerializeField] private float crouchIntensity = 4f;
    [SerializeField] private float proneIntensity = 1f;
    [SerializeField] private float slideIntensity = 8f;

    [Header("Action Intensities")]
    [SerializeField] private float jumpIntensity = 4f;
    [SerializeField] private float landingIntensity = 10f;

    [Header("Footstep Settings")]
    [SerializeField] private float footstepInterval = 0.15f;

    private SoundEmitter soundEmitter;
    private float soundTimer;

    private void Awake()
    {
        soundEmitter = GetComponent<SoundEmitter>();
    }

    public void UpdateFootsteps(
        MovementState state,
        bool isGrounded,
        bool isMoving,
        bool isSprinting)
    {
        if (!isGrounded || (!isMoving && state != MovementState.Sliding))
        {
            soundTimer = 0f;
            return;
        }

        float intensity = state switch
        {
            MovementState.Crouching => crouchIntensity,
            MovementState.Prone => proneIntensity,
            MovementState.Sliding => slideIntensity,
            _ => isSprinting ? sprintIntensity : walkIntensity
        };

        soundTimer -= Time.deltaTime;

        if (soundTimer > 0f)
            return;

        soundEmitter.Emit(intensity);
        soundTimer = footstepInterval;
    }

    public void EmitStateSound(MovementState state)
    {
        switch (state)
        {
            case MovementState.Crouching:
                soundEmitter.Emit(crouchIntensity);
                break;

            case MovementState.Prone:
                soundEmitter.Emit(proneIntensity);
                break;

            case MovementState.Sliding:
                soundEmitter.Emit(slideIntensity);
                break;
        }
    }

    public void EmitJump()
    {
        soundEmitter.Emit(jumpIntensity);
    }

    public void EmitLanding()
    {
        soundEmitter.Emit(landingIntensity);
    }
}
