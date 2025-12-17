using UnityEngine;

public class CoinRotation : MonoBehaviour
{
    [Header("Configuración de Rotación")]
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private Vector3 rotationAxis = Vector3.up;

    void Update()
    {
        // Rotar la moneda continuamente
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
    }
}
