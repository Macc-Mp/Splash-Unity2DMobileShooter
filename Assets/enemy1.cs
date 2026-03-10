using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class enemy1 : MonoBehaviour
{
    private float moveSpeed = 0.3f; // Speed at which the object moves downward
    private Rigidbody2D rb;

    public  static int enemyCount = 0, enemy1damage = 1; // Counter for the number of enemies spawned
    public Player player;

    public bool setExplosion1 = false;
    public bool v1Bosshit = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic; // Ensure Rigidbody is Kinematic
        rb.linearVelocity = Vector2.down * moveSpeed; // Set downward velocity
    }

    void Update()
    {
        // Destroy the object if it goes out of bounds
        if (transform.position.y < -2f)
        {
            float randomX = Random.Range(2.5f, -2.5f);
            rb.transform.position = new Vector2(randomX, 3f);
       
        }
}


    public GameObject enemy1explo;

    private void OnTriggerEnter2D(UnityEngine.Collider2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            setExplosion1 = true;  
            Vector2 deathPos = transform.position;
            if(other != null)
            {
                GameObject explo = Instantiate(enemy1explo, deathPos, Quaternion.identity);
                Destroy(explo, 1f); // Destroy the explosion effect after 1 seconds

            }

            Player.playerHealth -= enemy1damage;
           
            Destroy(gameObject);
            
        }
    }

}
