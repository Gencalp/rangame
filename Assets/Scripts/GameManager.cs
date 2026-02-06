using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public PlayerController player1;
    public PlayerController player2;
    public GameObject bossPrefab;
    public Transform bossSpawnPoint;
    public GameObject exitDoor;
    public Transform exitZone;

    [Header("Core Settings")]
    public int totalCores = 3;
    private int collectedCores = 0;
    private bool bossSpawned = false;
    private bool bossDefeated = false;
    private bool gameOver = false;

    public int CollectedCores => collectedCores;
    public int TotalCores => totalCores;
    public bool BossDefeated => bossDefeated;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        if (gameOver) return;
        CheckWinCondition();
        CheckLoseCondition();
    }

    public void CollectCore()
    {
        collectedCores++;
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateCoreCount(collectedCores, totalCores);

        if (collectedCores >= totalCores && !bossSpawned)
        {
            SpawnBoss();
        }
    }

    void SpawnBoss()
    {
        bossSpawned = true;
        if (bossPrefab != null && bossSpawnPoint != null)
        {
            Instantiate(bossPrefab, bossSpawnPoint.position, Quaternion.identity);
        }
        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage("Boss geldi!");
    }

    public void OnBossDefeated()
    {
        bossDefeated = true;
        if (exitDoor != null)
            exitDoor.SetActive(false); // Open exit door

        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage("Kapı açıldı! Çıkışa koşun!");
    }

    void CheckWinCondition()
    {
        if (!bossDefeated) return;
        if (exitZone == null) return;

        bool p1AtExit = Vector2.Distance(player1.transform.position, exitZone.position) < 2f;
        bool p2AtExit = Vector2.Distance(player2.transform.position, exitZone.position) < 2f;

        if (p1AtExit && p2AtExit && !player1.IsDowned && !player2.IsDowned)
        {
            gameOver = true;
            if (UIManager.Instance != null)
                UIManager.Instance.ShowWinScreen();
        }
    }

    void CheckLoseCondition()
    {
        if (player1.IsDowned && player2.IsDowned)
        {
            gameOver = true;
            if (UIManager.Instance != null)
                UIManager.Instance.ShowLoseScreen();
        }
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
    }
}
