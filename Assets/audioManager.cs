using UnityEngine;
using System.Collections;

public class audioManager : MonoBehaviour
{
    [Header("=================Audio")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("=================Audio Clips")]
    public AudioClip Background;
    public AudioClip shootSound;
    public AudioClip waterMovementSound;
    public AudioClip explosion1;
    public AudioClip playerHurt;
    public AudioClip playerJump, playerleftright;

    GameManager gameManager;
    shootWater shootWaterScript;
    heatMeter heatMeter;
    Player player;
    CloudDir cd;


    private void Start()
    {   //needed once at start
        gameManager = FindFirstObjectByType<GameManager>();
        shootWaterScript = FindFirstObjectByType<shootWater>();
        heatMeter = FindFirstObjectByType<heatMeter>();
        player = FindFirstObjectByType<Player>();
          cd = FindFirstObjectByType<CloudDir>();

    }

    private void Update()
    {
        if (gameManager != null && gameManager.playBgMusic)
        {
            gameManager.playBgMusic = false;
            if (musicSource != null && Background != null)
            {
                musicSource.clip = Background;
                musicSource.loop = true; 
                musicSource.Play();
            }
        }

        if (shootWaterScript != null && shootWaterScript.shootButtonSound)
        {
            shootWaterScript.shootButtonSound = false;
            StartCoroutine(PlayShootAndMovementSounds());
            
        }

        if (player != null && player.goJump)
        {
            player.goJump = false;
            if (SFXSource != null && playerJump != null)
                SFXSource.PlayOneShot(playerJump);
        }

        if (player.goLeft == true || player.goRight == true)
        {
            player.goLeft = false;
            player.goRight = false;

            SFXSource.PlayOneShot(playerleftright);
        }

        //Health sound effects
        if (player.isHurt == true)
        {
            player.isHurt = false;

            SFXSource.PlayOneShot(playerHurt);
        }

    
    }
    public IEnumerator PlayShootAndMovementSounds()
    {
        // Play the shoot sound
        SFXSource.clip = shootSound;
        SFXSource.Play();

        // Check if the movement sound should play
        if (shootWaterScript.movingSound == true)
        {
            // Wait for the shoot sound to finish
            yield return new WaitForSeconds(0.5f);
           
            shootWaterScript.movingSound = false;
            SFXSource.clip = waterMovementSound;
            SFXSource.Play();
        }
    }

    public IEnumerator DamageShip()
    {
        if (SFXSource != null && explosion1 != null)
        {
            SFXSource.clip = explosion1;
            SFXSource.Play();
            SFXSource.PlayOneShot(explosion1);

            yield return new WaitForSeconds(0.5f);
        }
        // Get the latest CloudDir reference
        CloudDir currentCloudDir = FindFirstObjectByType<CloudDir>();
        if (currentCloudDir != null)
        {
            currentCloudDir.damageship = false;
        }
    }

}
