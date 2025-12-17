using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float rotationSpeed = 10f;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        // Obtener input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Obtener dirección de la cámara principal
        Transform cam = Camera.main.transform;
        Vector3 cameraForward = cam.forward;
        Vector3 cameraRight = cam.right;

        // Eliminar componente Y para movimiento horizontal
        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();

        // Calcular dirección de movimiento
        Vector3 moveDirection = cameraRight * horizontal + cameraForward * vertical;

        // Solo rotar y mover si hay input
        if (moveDirection.magnitude > 0.1f)
        {
            // Rotar jugador hacia la dirección de movimiento
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Mover
            controller.Move(moveDirection * moveSpeed * Time.deltaTime);
        }

        // Aplicar gravedad
        if (controller.isGrounded)
        {
            velocity.y = -2f;

            // Salto
            if (Input.GetButtonDown("Jump"))
            {
                velocity.y = jumpForce;
            }
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        // Aplicar gravedad
        controller.Move(velocity * Time.deltaTime);
    }
}
