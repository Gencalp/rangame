using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Health UI")]
    public Text player1HealthText;
    public Text player2HealthText;

    [Header("Core Counter")]
    public Text coreCountText;

    [Header("Message")]
    public Text messageText;
    private float messageTimer = 0f;

    [Header("Game Over Panels")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Buttons")]
    public Button restartButton;
    public Button menuButton;
    public Button restartButtonLose;
    public Button menuButtonLose;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (messageText != null) messageText.text = "";

        // Set initial UI
        UpdateCoreCount(0, 3);
        UpdateHealth(0, 5, 5);
        UpdateHealth(1, 5, 5);

        // Wire buttons
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestart);
        if (menuButton != null)
            menuButton.onClick.AddListener(OnMenu);
        if (restartButtonLose != null)
            restartButtonLose.onClick.AddListener(OnRestart);
        if (menuButtonLose != null)
            menuButtonLose.onClick.AddListener(OnMenu);
    }

    void Update()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f && messageText != null)
                messageText.text = "";
        }
    }

    public void UpdateHealth(int playerIndex, int current, int max)
    {
        string text = "Can: " + current + "/" + max;
        if (playerIndex == 0 && player1HealthText != null)
            player1HealthText.text = "Mühendis " + text;
        else if (playerIndex == 1 && player2HealthText != null)
            player2HealthText.text = "Koşucu " + text;
    }

    public void UpdateCoreCount(int collected, int total)
    {
        if (coreCountText != null)
            coreCountText.text = "Çekirdek: " + collected + "/" + total;
    }

    public void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;
            messageTimer = 3f;
        }
    }

    public void ShowWinScreen()
    {
        if (winPanel != null)
            winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowLoseScreen()
    {
        if (losePanel != null)
            losePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void OnRestart()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
            GameManager.Instance.RestartGame();
    }

    void OnMenu()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null)
            GameManager.Instance.LoadMenu();
    }
}
