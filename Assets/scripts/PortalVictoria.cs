using UnityEngine;

public class PortalVictoria : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                // Verificar si recolectó todas las monedas
                if (GameManager.Instance.GetCoinsCollected() >= GameManager.Instance.GetTotalCoins())
                {
                    GameManager.Instance.TriggerVictory();
                }
                else
                {
                    Debug.Log("¡Recolecta todas las monedas primero!");
                }
            }
        }
    }
}