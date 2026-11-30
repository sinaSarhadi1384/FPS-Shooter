using UnityEngine;

public class MouseRotation : MonoBehaviour
{
    private InputHandler inputHandler;
    [SerializeField] private Transform cameraTransform;

    [SerializeField] private float sensitivity = 75f;

    private float xRotation = 0f;

    private void Awake()
    {
        inputHandler = GetComponent<InputHandler>();
    }

    private void Update()
    {

        Vector2 lookInput = inputHandler.LookInput;

        float mouseX = lookInput.x * sensitivity;
        float mouseY = lookInput.y * sensitivity;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}
