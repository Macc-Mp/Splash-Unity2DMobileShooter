using System;
using System.Collections;
using UnityEngine;

public class footingMechanics : MonoBehaviour
{
    public bool touch = true; // Indicates if the power-up can be collected
    Player player;

    private void Start()
    {
        player = FindFirstObjectByType<Player>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("powerup") && touch)
        {
            powerup pupscript = collision.GetComponent<powerup>();
            if (pupscript != null)
            {
                StartCoroutine(pupscript.FiringRate(0.5f));
              
                touch = false;
                pupscript.stopper = false;
            }
            else
            {
                //error
            }
        }
        if (collision.CompareTag("floating_platform"))
        {
            player.isGrounded = true;
            player.isJumping = false;
        
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("floating_platform"))
        {
            if (player != null)
            {
                player.isGrounded = false;
              
            }
        }
    }
}
