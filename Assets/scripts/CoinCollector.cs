using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            // Incrementar contador en el GameManager
            GameManager.Instance.CollectCoin();
            
            // Destruir la moneda
            Destroy(other.gameObject);
        }
    }
}
