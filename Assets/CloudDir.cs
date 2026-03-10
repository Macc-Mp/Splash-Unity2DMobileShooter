using UnityEngine;
using System.Collections;

public class CloudDir : MonoBehaviour
{
    public GameObject explosion;
    float speed = 0.4f; 
    float leftBoundary = -0.8f, rightBoundary = 0.8f; 
    SpriteRenderer spriteRenderer;
    Color originalColor;
    public bool damageship = false; 
    public int hits = 0;
    Escalation escalate;
    audioManager audioMan;
    GameManager gm;
    Player player;
    enemy1 e1;
    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        escalate = FindFirstObjectByType<Escalation>();
        audioMan = FindFirstObjectByType<audioManager>();
        player = FindFirstObjectByType<Player>();
        e1 = FindFirstObjectByType<enemy1>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

    }

    void Update()
    {
        // If cloud goes below vertical boundary, reset to center
        if (transform.position.y < -2.5f)
        {
            transform.position = new Vector2(0f, 3f); // Center at (0,0)
            // Optionally, reset speed to positive to always start moving right
            speed = Mathf.Abs(speed);
            return; // Skip rest of update for this frame
        }

        // Move horizontally
        transform.position += Vector3.right * speed * Time.deltaTime;

        // Check horizontal boundaries
        if (transform.position.x < leftBoundary || transform.position.x > rightBoundary )
        {
            // Reverse horizontal direction
            speed = -speed;

            // Move down by a fixed amount (e.g., 0.2 units)
            transform.position = new Vector3(
                transform.position.x,
                transform.position.y - 0.8f,
                transform.position.z
            );
        }


        if (hits >= 15)
        {
            if (gm != null)
            {
                gm.AddScore(2500); // Add score when the cloud is destroyed
                Vector2 deathPos = transform.position;
                gm.OnBossDestroyed();
                GameObject explo = Instantiate(explosion, deathPos, Quaternion.identity);
                Destroy(explo, 1f); // Destroy the explosion effect after 1 seconds
            }
            Destroy(gameObject);
            hits = 0;
        }
     
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("water")) // Make sure your water prefab has the "water" tag
        {
            StartCoroutine(FlashRed());
            gm.AddScore(100); // Add score when the cloud hits the water
            damageship = true;
            hits++;
            
        }
        if (other.CompareTag("Player"))
        {
            int enemy1damage = 1;
            player.isHurt = true;
            player.goJump = true;
            e1.setExplosion1 = true;
            Player.playerHealth -= enemy1damage;
            transform.position = new Vector3(0f, 3f, transform.position.z); 
            // Optionally, reset speed to positive to always start moving right
            speed = Mathf.Abs(speed);
            return; // Skip rest of update for this frame
        }
    }

    IEnumerator FlashRed()
    {
        if (spriteRenderer != null)
        {
            StartCoroutine(audioMan.DamageShip());
            spriteRenderer.color = Color.gray;
            yield return new WaitForSeconds(0.2f); // Duration of red flash
            spriteRenderer.color = originalColor;
        }
    }
}
