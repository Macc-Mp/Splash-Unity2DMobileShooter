using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject v1flame, v1Boss;
    public GameObject powerup;
    public float maxX;
    public Transform spawnPoint, spawnPointPup;
    public float enemy1SpawnRate = 4f; // Time interval between spawns
    public float gravityScale = 0.1f;
    public bool gameStarted = false, playBgMusic = false;
    public GameObject tapText;
    Escalation escalation;
    heatMeter meter;
    public footingMechanics fm;
    public TextMeshProUGUI countEnemy1Text; // Added high score text
    public Text scoreText, highScoreText;
    public int score = 0, bossScore = 0;


    //Lives
    public GameObject FirstLife, SecondLife, ThirdLife;

    // Boss spawn control
    public bool bossSpawned = false;
    public float bossRespawnDelay = 3f; // seconds

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = ( $"P: {score.ToString()}");
       
        // Save high score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
            highScoreText.text = "High Score: " + score;
        }
    }

    private void Start()
    {
        escalation = FindFirstObjectByType<Escalation>();

        //Lives
        FirstLife = GameObject.FindGameObjectWithTag("1stLife");
        SecondLife = GameObject.FindGameObjectWithTag("2ndLife");
        ThirdLife = GameObject.FindGameObjectWithTag("3rdLife");

        fm = FindFirstObjectByType<footingMechanics>();
        meter = FindFirstObjectByType<heatMeter>();

        score = 0;
        scoreText.text = ($"P: {score.ToString()}");
        scoreText.gameObject.SetActive(false);

        enemy1.enemyCount = 0;
        Player.playerHealth = 3;

        countEnemy1Text.text = enemy1.enemyCount.ToString();

        //Lives
        FirstLife.SetActive(false);
        SecondLife.SetActive(false);
        ThirdLife.SetActive(false);

        // Load and display high score before the game starts
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "HiScore: " + highScore;
        highScoreText.gameObject.SetActive(true); // Ensure high score is visible before gameplay
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !gameStarted)
        {
            gameStarted = true;
            playBgMusic = true;
            scoreText.gameObject.SetActive(true);
            //show gui lives
            FirstLife.SetActive(true);
            SecondLife.SetActive(true);
            ThirdLife.SetActive(true);

            StartCoroutine(Spawnv1flameCoroutine());
            StartCoroutine(powerupTimer());

            if (tapText != null)
            {
                tapText.SetActive(false);
            }

            highScoreText.gameObject.SetActive(false); // Hide high score when the game starts
        }

        if (Input.GetKeyDown(KeyCode.Escape)) // Detect Android's back button press
        {
            Application.Quit(); // Close the app
        }

        // Boss spawn logic
        if (!bossSpawned && escalation != null && bossScore >= 20_000)
        {
            SpawnBossAtPosition(new Vector2(0f, 3f));
            bossSpawned = true;
            bossScore = 0; // Reset boss score after spawning
        }
    }

    public void OnBossDestroyed()
    {
        bossSpawned = false;
       
    }


    private void SpawnBossAtPosition(Vector2 pos)
    {
        if (v1Boss != null)
        {
            Instantiate(v1Boss, pos, Quaternion.identity);
        }
    }

    private IEnumerator Spawnv1flameCoroutine()
    {
        while (true) // Infinite loop to keep spawning
        {
            Spawnv1flame();
            yield return new WaitForSeconds(enemy1SpawnRate); // Wait for the specified spawn rate
        }
    }

    private void Spawnv1flame()
    {
        Vector3 spawnPos = spawnPoint.position;
        spawnPos.x = Random.Range(-maxX, maxX);

        // Instantiate the object
        GameObject spawnedObject = Instantiate(v1flame, spawnPos, Quaternion.identity);

        // Increment the enemy count
        enemy1.enemyCount++;
        countEnemy1Text.text = enemy1.enemyCount.ToString();
    }

    private IEnumerator powerupTimer()
    {
        while (true)
        {
            spawnPowerup();
            yield return new WaitForSeconds(25);
        }
    }

    private void spawnPowerup()
    {
        Vector2 SpawnPosPup = spawnPointPup.position;
        GameObject spawnPowerup = Instantiate(powerup, SpawnPosPup, Quaternion.identity);
    }

    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey("HighScore");
        PlayerPrefs.Save();
        highScoreText.text = "High Score: 0"; // Update UI
        highScoreText.gameObject.SetActive(true); // Show high score before gameplay again
    }
}