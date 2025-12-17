using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("Configuración de Transición")]
    [SerializeField] private string nextSceneName = "Escenario2";
    [SerializeField] private int coinsRequiredToUnlock = 10;

    private bool canTransition = false;

    void Update()
    {
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.GetCoinsCollected() >= coinsRequiredToUnlock)
            {
                canTransition = true;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && canTransition)
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else if (other.CompareTag("Player") && !canTransition)
        {
            Debug.Log("Necesitas " + coinsRequiredToUnlock + " monedas para avanzar");
        }
    }
}