using UnityEngine;

[RequireComponent(typeof(InputHandler))]
public class PlayerCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraRoot;

    [Header("Look Settings")]
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float minPitch = -85f;
    [SerializeField] private float maxPitch = 85f;

    private InputHandler inputHandler;

    private float yaw;
    private float pitch;

    public float Pitch => pitch;

    private void Awake()
    {
        inputHandler = GetComponent<InputHandler>();
        yaw = transform.eulerAngles.y;
    }

    private void LateUpdate()
    {
        Vector2 lookInput = inputHandler.LookInput;

        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
