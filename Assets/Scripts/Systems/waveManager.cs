using UnityEngine;
using System.Collections.Generic;

public class waveManager : MonoBehaviour
{

    public int enemiesAlive = 0;

    [Header("Wave Settings")]
    public int currentWave = 0;
    public float startingWaveTime = 120f;
    public float extraTimePerWave = 40f;
    public float breakDuration = 10f;

    private float waveTimer;
    private float breakTimer;
    private bool waveActive = false;
    private bool onBreak = false;
    private bool gameOver = false;

    [Header("Enemy Spawning")]
    public GameObject wandererPrefab;
    public GameObject sniperPrefab;
    public Transform enemySpawnPoints;

    public int startingEnemyCount = 5;

    [Header("Difficulty Scaling")]
    public int extraWanderersPerWave = 2;
    public int wavesPerSniper = 3;
    public float extraHealthPerWave = 0.2f;

    [Header("Wave Rewards")]
    public int waveCompletionReward = 50;
    public int timeBonus50Percent = 50;
    public int timeBonus75Percent = 100;
    public int noFallBonus = 25;

    private int fallsThisWave = 0;

    [Header("Run Statistics")]
    private int totalEnemiesKilled = 0;
    private int totalPlayerFalls = 0;

    private playerCurrency currency;
    private merchantManager merchant;

    private List<Transform> wandererSpawnPoints = new List<Transform>();
    private List<Transform> sniperSpawnPoints = new List<Transform>();

    void Start()
    {
        currency = FindFirstObjectByType<playerCurrency>();
        merchant = FindFirstObjectByType<merchantManager>();

        FindSpawnPoints();
        StartNextWave();
    }

    void Update()
    {
        if (gameOver)
            return;

        if (waveActive)
        {
            waveTimer -= Time.deltaTime;

            if (waveTimer <= 0f)
            {
                waveTimer = 0f;
                GameOver();
            }
        }

        if (onBreak)
        {
            breakTimer -= Time.deltaTime;

            if (breakTimer <= 0f)
            {
                onBreak = false;
                StartNextWave();
            }
        }
    }

    void StartNextWave()
    {
        currentWave++;
        fallsThisWave = 0;

        waveTimer = startingWaveTime + (currentWave - 1) * extraTimePerWave;

        waveActive = true;

        if (merchant != null)
        {
            merchant.BeginWave(waveTimer);
        }

        SpawnEnemies();

        Debug.Log("WAVE " + currentWave + " STARTED!");
        Debug.Log("Time available: " + waveTimer);
    }

    public void CompleteWave()
    {
        if (!waveActive || gameOver)
            return;

        // Stop the wave timer.
        waveActive = false;

        if (merchant != null)
        {
            merchant.EndWave();
        }

        int totalReward = waveCompletionReward;

        // Calculate how much of the original wave time remains.
        float totalWaveTime = startingWaveTime
            + (currentWave - 1) * extraTimePerWave;

        float remainingPercentage = waveTimer / totalWaveTime;

        // Time bonus.
        if (remainingPercentage >= 0.75f)
        {
            totalReward += timeBonus75Percent;

            Debug.Log("75% Time Bonus: +$" + timeBonus75Percent);
        }
        else if (remainingPercentage >= 0.50f)
        {
            totalReward += timeBonus50Percent;

            Debug.Log("50% Time Bonus: +$" + timeBonus50Percent);
        }

        // No-fall bonus.
        if (fallsThisWave == 0)
        {
            totalReward += noFallBonus;

            Debug.Log("No Fall Bonus: +$" + noFallBonus);
        }

        // Give the player their rewards.
        if (currency != null)
        {
            currency.AddCurrency(totalReward);
        }

        Debug.Log("Wave " + currentWave +
                " completion reward: $" + totalReward);

        // Start the intermission.
        onBreak = true;
        breakTimer = breakDuration;

        Debug.Log("WAVE " + currentWave + " COMPLETE!");
        Debug.Log("Next wave starts in " + breakDuration + " seconds!");
    }

    public void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        if (merchant != null)
        {
            merchant.EndWave();
        }
        
        waveActive = false;
        onBreak = false;

        playerHealth health = FindFirstObjectByType<playerHealth>();
        if (health != null)
        {
            health.DisableForGameOver();
        }

        gameOverUI ui = FindFirstObjectByType<gameOverUI>();
        if (ui != null)
        {
            ui.ShowGameOver();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        Debug.Log("GAME OVER! Run ended on Wave " + currentWave);
    }

    void FindSpawnPoints()
    {
        foreach (Transform point in enemySpawnPoints)
        {
            if (point.name.StartsWith("WandererSpawn_"))
            {
                wandererSpawnPoints.Add(point);
            }
            else if (point.name.StartsWith("SniperSpawn_"))
            {
                sniperSpawnPoints.Add(point);
            }
        }

        Debug.Log("Wanderer spawn points: " + wandererSpawnPoints.Count);
        Debug.Log("Sniper spawn points: " + sniperSpawnPoints.Count);
    }

    void SpawnEnemies()
    {
        enemiesAlive = 0;

        int wandererCount = startingEnemyCount + (currentWave - 1) * extraWanderersPerWave;

        int sniperCount = currentWave / Mathf.Max(1, wavesPerSniper);

        float healthMultiplier = 1f + (currentWave - 1) * extraHealthPerWave;

        for (int i = 0; i < wandererCount; i++)
        {
            SpawnEnemy(wandererPrefab, wandererSpawnPoints, healthMultiplier, 1.5f);
        }

        for (int i = 0; i < sniperCount; i++)
        {
            SpawnEnemy(sniperPrefab, sniperSpawnPoints, healthMultiplier, 1.5f);
        }

        Debug.Log("Enemies spawned: " + enemiesAlive);
    }

    void SpawnEnemy(GameObject prefab, List<Transform> spawnPoints, float healthMultiplier, float spawnOffset)
    {
        if (spawnPoints.Count == 0 || prefab == null)
            return;

        int randomIndex = Random.Range(0, spawnPoints.Count);

        Transform spawnPoint = spawnPoints[randomIndex];

        Vector3 offset = new Vector3(Random.Range(-spawnOffset, spawnOffset), 0f, Random.Range(-spawnOffset, spawnOffset));

        GameObject enemy = Instantiate(prefab, spawnPoint.position + offset, spawnPoint.rotation);

        enemyHealth health = enemy.GetComponent<enemyHealth>();

        if (health != null)
        {
            health.maxHealth *= healthMultiplier;
        }

        enemiesAlive++;
    }

    public void EnemyKilled()
    {
        if (!waveActive || gameOver)
            return;

        enemiesAlive--;
        totalEnemiesKilled++;

        Debug.Log("Enemies remaining: " + enemiesAlive);

        if (enemiesAlive <= 0)
        {
            CompleteWave();
        }
    }

    public void RegisterPlayerFall()
    {
        if (!waveActive || gameOver)
            return;

        fallsThisWave++;
        totalPlayerFalls++;

        Debug.Log("Player falls this wave: " + fallsThisWave);
    }

    public float GetWaveTimeRemaining()
    {
        return waveTimer;
    }

    public float GetBreakTimeRemaining()
    {
        return breakTimer;
    }

    public bool IsWaveActive()
    {
        return waveActive;
    }

    public bool IsOnBreak()
    {
        return onBreak;
    }

    public int GetTotalEnemiesKilled()
    {
        return totalEnemiesKilled;
    }

    public int GetTotalPlayerFalls()
    {
        return totalPlayerFalls;
    }

    public int GetCurrentWave()
    {
        return currentWave;
    }
}