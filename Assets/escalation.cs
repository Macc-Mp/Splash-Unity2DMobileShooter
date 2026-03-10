using System.Collections.Generic;
using UnityEngine;

public class Escalation : MonoBehaviour
{
    GameManager gameManager;
    int lastPlayerHealth;
    float healthCheckTimer = 0f;
    float healthCheckInterval = 5f; // Check every 5 seconds
    int healthLostInInterval = 0;

    public enum GameDifficulty
    {
        Easy,
        Medium,
        Hard,
        Extreme,
        Impossible
    }

    Dictionary<GameDifficulty, float> changeSpawnRates;

    // Expose current difficulty so other scripts can read it
    public GameDifficulty CurrentDifficulty { get; private set; }

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager == null)
        {
            enabled = false;
            return;
        }

        changeSpawnRates = new Dictionary<GameDifficulty, float>()
        {
            { GameDifficulty.Easy, gameManager.enemy1SpawnRate },
            { GameDifficulty.Medium, 1.6f },
            { GameDifficulty.Hard, 1.4f },
            { GameDifficulty.Extreme, 1f },
            { GameDifficulty.Impossible, 0.7f }
        };

        lastPlayerHealth = Player.playerHealth;

        // initialize CurrentDifficulty
        CurrentDifficulty = GetCurrentDifficulty();
    }

    void Update()
    {
        if (changeSpawnRates == null)
        {
            return;
        }

        // Track health loss rate
        healthCheckTimer += Time.deltaTime;
        if (healthCheckTimer >= healthCheckInterval)
        {
            int currentHealth = Player.playerHealth;
            healthLostInInterval = lastPlayerHealth - currentHealth;
            lastPlayerHealth = currentHealth;
            healthCheckTimer = 0f;
        }

        GameDifficulty currentDifficulty = GetCurrentDifficulty();
        CurrentDifficulty = currentDifficulty; // update public property
        float currentSpawnRate = changeSpawnRates[currentDifficulty];

        // If player is losing health quickly, make it easier
        if (healthLostInInterval > 1)
        {
            currentSpawnRate = Mathf.Min(currentSpawnRate + 1f, 5f); // Slow down spawns
        }

        gameManager.enemy1SpawnRate = currentSpawnRate;
    }

    // made public so other scripts can call it if they prefer method access
    public GameDifficulty GetCurrentDifficulty()
    {
        if (gameManager.score > 250_000)
            return GameDifficulty.Impossible;
        if (gameManager.score > 100_000)
            return GameDifficulty.Extreme;
        if (gameManager.score > 50000)
            return GameDifficulty.Hard;
        if (gameManager.score > 25000)
            return GameDifficulty.Medium;

        return GameDifficulty.Easy;
    }
}