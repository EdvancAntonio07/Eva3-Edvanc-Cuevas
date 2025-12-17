using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target; // El jugador

    [Header("Configuración de Cámara")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f); // Posición relativa al jugador
    [SerializeField] private float smoothSpeed = 10f; // Suavidad del seguimiento
    [SerializeField] private float rotationSpeed = 5f; // Velocidad de rotación

    [Header("Límites de Rotación")]
    [SerializeField] private float minYAngle = -20f;
    [SerializeField] private float maxYAngle = 60f;

    private float currentX = 0f;
    private float currentY = 20f;

    void Start()
    {
        // Si no se asignó target, buscar el jugador
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        // Bloquear cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Obtener input del mouse
        currentX += Input.GetAxis("Mouse X") * rotationSpeed;
        currentY -= Input.GetAxis("Mouse Y") * rotationSpeed;

        // Limitar ángulo vertical
        currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);

        // Calcular rotación y posición
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0f);
        Vector3 desiredPosition = target.position + rotation * offset;

        // Mover cámara suavemente
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // Mirar al jugador
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }

    // Método para desbloquear cursor (útil para menús)
    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
