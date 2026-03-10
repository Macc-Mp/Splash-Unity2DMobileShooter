using System.Collections;
using UnityEngine;

public class powerup : MonoBehaviour
{
    Vector2 position;
    GameObject waterup;
    public GameObject water;
    footingMechanics fm;
    public bool stopper = true; // Start moving by default
    int spawnSide; // 1 = left, 2 = right

    Animator animator;

    public IEnumerator FiringRate(float waterGap)
    {
        // Guard: ensure 'water' is assigned before trying to Instantiate
        if (water == null)
        {
            // Try a Resources fallback (optional) — ensure you have Resources/WaterPrefab if you use this
            water = Resources.Load<GameObject>("WaterPrefab");
            if (water == null)
            {
                //Debug.LogError($"powerup: 'water' is null on '{name}'. Assign the water prefab in the Inspector or add Resources/WaterPrefab.");
                yield break;
            }
        }

        for (int i = 0; i < 3; i++)
        {
            if (animator != null)
            {
                animator.SetFloat("ShootAnim", 0f);
            }
            waterup = Instantiate(water, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(waterGap);
        }
        Destroy(gameObject);
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        Run();
        // Make the last spawned waterup follow the powerup
        if(stopper == true && animator != null)
        {
            animator.SetFloat("ShootAnim", 1f);
        }

        if (waterup != null)
            waterup.transform.position = transform.position;
    }

    private void Start()
    {
        animator = GetComponent<Animator>();

        fm = FindFirstObjectByType<footingMechanics>();
        if (fm != null)
            fm.touch = true;

        spawnSide = Random.Range(1, 3); // 1 or 2

        if (spawnSide == 1)
        {
            // Spawn on left, move right
            position = new Vector2(-3f, -2f);
            transform.position = position;
        }
        else
        {
            // Spawn on right, move left
            position = new Vector2(3f, -2f);
            transform.position = position;
        }
    }

    [SerializeField]
    private float moveSpeed = 0.18f;

    public void Run()
    {
        float delta = moveSpeed * Time.deltaTime;
        if (spawnSide == 1)
        {
            // Move right
            position.x += delta;
            transform.position = position;
            if (position.x >= 3f)
            {
                Destroy(gameObject);

            }
        }
        else
        {
            // Move left
            position.x -= delta;
            transform.position = position;
            if (position.x <= -3f)
            {
                Destroy(gameObject);

            }
        }
    }
}
