using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referencias UI")]
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TextMeshProUGUI victoryText;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Configuración del Juego")]
    [SerializeField] private int totalCoinsInLevel = 10;

    private int coinsCollected = 0;
    private float elapsedTime = 0f;
    private bool gameEnded = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        UpdateCoinUI();
        UpdateTimerUI();
        
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (!gameEnded)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    public void CollectCoin()
    {
        coinsCollected++;
        UpdateCoinUI();
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = "Monedas: " + coinsCollected + "/" + totalCoinsInLevel;
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            timerText.text = string.Format("Tiempo: {0:00}:{1:00}", minutes, seconds);
        }
    }

    public void TriggerVictory()
    {
        gameEnded = true;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            
            if (victoryText != null)
            {
                victoryText.text = "¡Ganaste!\nMonedas recolectadas: " + coinsCollected +
                                  "\nTiempo: " + FormatTime(elapsedTime);
            }
        }

        // Mostrar y desbloquear cursor para poder hacer clic en botones
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Time.timeScale = 0f;
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void RestartGame()
    {
        Debug.Log("RestartGame llamado!");
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public int GetCoinsCollected()
    {
        return coinsCollected;
    }

    public int GetTotalCoins()
    {
        return totalCoinsInLevel;
    }

    public void TriggerGameOver()
    {
        gameEnded = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Mostrar y desbloquear cursor para poder hacer clic en botones
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // No pausamos el juego para que los botones funcionen
    }

    public void QuitGame()
    {
        Debug.Log("QuitGame llamado!");
        Time.timeScale = 1f;
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}