using UnityEngine;

/// <summary>
/// Spawns enemy waves periodically until boss is spawned.
/// Attach to an empty GameObject in the scene.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject chasePrefab;
    public GameObject turretPrefab;

    [Header("Spawn Settings")]
    public Transform[] spawnPoints;
    public float timeBetweenWaves = 12f;
    public int enemiesPerWave = 2;
    public int maxEnemies = 6;

    private float waveTimer;
    private int currentEnemyCount = 0;

    void Start()
    {
        waveTimer = 3f; // First wave after 3 seconds
    }

    void Update()
    {
        // Stop spawning once boss is spawned
        if (GameManager.Instance != null && GameManager.Instance.BossDefeated) return;

        waveTimer -= Time.deltaTime;
        if (waveTimer <= 0f)
        {
            SpawnWave();
            waveTimer = timeBetweenWaves;
        }

        // Count current enemies
        currentEnemyCount = FindObjectsByType<EnemyChase>(FindObjectsSortMode.None).Length;
    }

    void SpawnWave()
    {
        if (currentEnemyCount >= maxEnemies) return;
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        for (int i = 0; i < enemiesPerWave; i++)
        {
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            bool spawnTurret = Random.value > 0.7f && turretPrefab != null;
            GameObject prefab = spawnTurret ? turretPrefab : chasePrefab;

            if (prefab != null)
                Instantiate(prefab, point.position, Quaternion.identity);
        }
    }
}
