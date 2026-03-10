using System.Collections;
using UnityEngine;

public class shootWater : MonoBehaviour
{
    public GameObject water; // Prefab of the water object
    public Transform mc;

    public bool shootButtonSound = false;
    private bool shootTimer = false;
    public bool movingSound = false;
    
    bool isReloading;

    IEnumerator WaitAndShoot(float waitTime, GameObject waterClone)
    {
        
        waterClone = Instantiate(water, mc.position, Quaternion.identity);
        shootTimer = true;
      
        movingSound = true;
        yield return new WaitForSeconds(waitTime);
        movingSound = false;
        shootTimer = false;
    }

    IEnumerator DisableShootForSeconds(float seconds)
    {
        shootTimer = true;
        yield return new WaitForSeconds(seconds);
        shootTimer = false;
     
    }

  

    public void shoot()
    { 
        if(water != null && mc != null && !shootTimer)
        {
            movingSound = true;
            shootButtonSound = true;
            StartCoroutine(WaitAndShoot(0.5f, water));
        }

        if ( !isReloading && !shootTimer) {
            StartCoroutine(DisableShootForSeconds(3f));
        }
    }
}
