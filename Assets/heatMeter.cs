using System.Collections;
using UnityEngine;

public class heatMeter : MonoBehaviour
{
    Animator animator;
    public float LevelHold;
    Player player;
    int damageOvertime = 1;
    private Coroutine damageCoroutine;
    public bool isDamaging = false;

    void Start()
    {
        player = FindFirstObjectByType<Player>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        CalculateHeatLevel();
        animator.SetFloat("levelAnim", LevelHold);

        if (LevelHold == 4f)
        {
            if (!isDamaging) // Start damage only if it's not running
            {
                isDamaging = true;
                damageCoroutine = StartCoroutine(DamagePause());
            }
        }
        else
        {
            StopDamageOverTime();
        }
    }

    void StopDamageOverTime()
    {
        isDamaging = false;

        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
          
        }
    }

    IEnumerator DamagePause()
    {
        while (LevelHold == 4f)
        {
            yield return new WaitForSeconds(5f);
            Player.playerHealth -= damageOvertime;
         
        }

        isDamaging = false; // Reset when coroutine stops
        damageCoroutine = null;
    }

    private void CalculateHeatLevel()
    {
        if (enemy1.enemyCount > 25)
        {
            LevelHold = 4f;
        }
        else if (enemy1.enemyCount > 20)
        {
            LevelHold = 3f;
        }
        else if (enemy1.enemyCount > 15)
        {
            LevelHold = 2f;
        }
        else if (enemy1.enemyCount > 10)
        {
            LevelHold = 1f;
        }
        else
        {
            LevelHold = 0f;
        }
    }
}