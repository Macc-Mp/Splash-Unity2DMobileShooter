using UnityEngine;




public class platformMovement : MonoBehaviour
{
    Rigidbody2D rb;
    int random;
    private float speed = 0.5f, leftBound = -1.5f, rightBound = 1.5f;
    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        transform.position = new Vector2(0.1f, -1.5f);
        random = Random.Range(0, 2);

     
       
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 pos = transform.position;

        //Decide platform movement
        if (random == 0)
        {
            pos += Vector2.left * speed * Time.deltaTime;

        }
        else
        {
            pos += Vector2.right * speed * Time.deltaTime;
        }

        transform.position = pos;

        if (transform.position.x < leftBound)
        {
            random = 1;
        }
        else if (transform.position.x > rightBound)
        {
            random = 0;
        }
    }
}
