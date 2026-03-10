using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Player : MonoBehaviour
{
    private Animator animator;
    private float moveSpeed = 15f, jumpSpeed = 80f, moveSpeedTimer = 0.1f, manualInput = 0f;// Adjust the speed as needed

    private Rigidbody2D rb;
    public bool isMoving = false, isGrounded = false, goJump = false, goLeft = false, goRight = false, isHurt = false, isJumping = false; // To prevent multiple coroutines

    public static int playerHealth = 3;
  

    public GameManager gamemanager;

    heatMeter meter;

    void Start()
    {
        gamemanager = FindFirstObjectByType<GameManager>();
        meter = FindFirstObjectByType<heatMeter>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        // Prevent the player from rotating due to physics collisions
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

    private void Update()
    {
    

        // Use manual input instead of Input.GetAxisRaw
        animator.SetFloat("HorizontalInput", manualInput);

        if (playerHealth <= 0)
        {
            meter.LevelHold = 0;
            enemy1.enemyCount = 0;
            SceneManager.LoadScene("splash");
        }

        if (gamemanager != null) {
            if (playerHealth < 3)
                gamemanager.ThirdLife.SetActive(false);
            if (playerHealth < 2)
                gamemanager.SecondLife.SetActive(false);
            if (playerHealth < 1)
                gamemanager.FirstLife.SetActive(false);
        }
        else
        {
           //error
        }
    }

    IEnumerator WaitAndMove(Vector2 direction, float inputValue)
    {
        isMoving = true;
        manualInput = inputValue; // Update manual input for animation

        rb.linearVelocity = direction * moveSpeed; // Use velocity for direct manipulation
        yield return new WaitForFixedUpdate(); // Wait for the physics to update
        rb.linearVelocity = Vector2.zero; // Stop moving after one physics update

        yield return new WaitForSeconds(moveSpeedTimer);


        isMoving = false;
        manualInput = 0f; // Reset input to idle
    }

    IEnumerator JumpAndWait(Vector2 direction, float inputValue)
    {
        
        isJumping = true;

        if (isJumping)
        {

            manualInput = inputValue; // Update manual input for animation
            rb.linearVelocity = direction * jumpSpeed; // Use velocity for direct manipulation
            yield return new WaitForFixedUpdate();
            rb.linearVelocity = Vector2.zero; // Stop moving after one physics update

            // Wait until the player lands before resetting isGrounded
            yield return new WaitUntil(() => isGrounded);
        }
        else
        {
            isJumping = false;
        }

            manualInput = 0f; // Reset input to idle
    }

    public void OnJumpButtonPressed()
    {

        goJump = true;
        if (isGrounded)
        {
            StartCoroutine(JumpAndWait(Vector2.up, 2f));
            isGrounded = false; // Set to false immediately after jumping
        }

    }
    public void OnLeftButtonPressed()
    {

        goLeft = true;
        if (!isMoving)
        {
            StartCoroutine(WaitAndMove(Vector2.left, -1f));
        }

    }

    public void OnRightButtonPressed()
    {

        goRight = true;
        if (!isMoving)
        {
            StartCoroutine(WaitAndMove(Vector2.right, 1f));
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {


        if (other.CompareTag("platform"))
        {

            isGrounded = true;
            isJumping = false;

            // Ensure player stays upright when landing
            rb.angularVelocity = 0f;
            rb.rotation = 0f;
            transform.rotation = Quaternion.identity;
        }

        if (other.CompareTag("v1flame")){
            isHurt = true;

        }

        if(other.CompareTag("floating_platform"))
        {
            isGrounded = true;
            isJumping = false;
        }




    }
}