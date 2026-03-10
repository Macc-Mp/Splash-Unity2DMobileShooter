using UnityEngine;

public class waterMovement : MonoBehaviour
{
    private float moveSpeed = 3.5f, maxHeight = 5f;

    private int enemy1ScoreValue = 1500;

    private GameManager gameManager;
    void Start()
    {
        // Find the GameManager in the scene
        gameManager = FindFirstObjectByType<GameManager>();

    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < maxHeight)
        {

            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
        }    

        if (transform.position.y >= maxHeight)
        {
           
            Destroy(gameObject);
        }

       
    }

    public GameObject enemy1explo;

    private void OnTriggerEnter2D(UnityEngine.Collider2D other)
    {
        if (other.CompareTag("v1flame"))
        {
            Vector2 deathPos = transform.position;
            if (gameManager != null)
            {
               
                GameObject explo = Instantiate(enemy1explo, deathPos, Quaternion.identity);
                Destroy(explo, 1f); // Destroy the explosion effect after 1 seconds
                gameManager.AddScore(enemy1ScoreValue);
                gameManager.bossScore += enemy1ScoreValue;
            }
            enemy1.enemyCount--;
            gameManager.countEnemy1Text.text = enemy1.enemyCount.ToString();
          
            Destroy(gameObject);
            Destroy(other.gameObject);
        }

        if(other.CompareTag("spaceship"))
        {
           
            Destroy(gameObject);
        }
    }


}
