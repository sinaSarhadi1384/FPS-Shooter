using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private InputHandler inputHandler;
    private Rigidbody rb;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float SprintSpeed = 10f;
    [SerializeField] private Transform cameraTransform;
    

    private void Awake()
    {
        inputHandler = GetComponent<InputHandler>();    
        rb = GetComponent<Rigidbody>();    
    }

    private void FixedUpdate()
    {
        Vector2 moveInput = inputHandler.MoveInput;
        bool isSprinting = inputHandler.SprintInput;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement = right * moveInput.x + forward * moveInput.y;
        
        Vector3 velocity = isSprinting ? movement * SprintSpeed : movement * moveSpeed ;

        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y , velocity.z);
    }
}
