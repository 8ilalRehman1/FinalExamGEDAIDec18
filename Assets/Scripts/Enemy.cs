using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float enemySpeed;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocityX = -8;
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.linearVelocityX >= 10){
            rb.linearVelocityX -= 1;
        }
        if (rb.linearVelocityX <= 0)
        {
            rb.linearVelocityX += 1;
        }
        rb.linearVelocityY -= (0.1f * Time.deltaTime);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("enemy has collided with something");
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Debug.Log("enemy has collided with a bullet");
            Destroy(gameObject);
        }
    }
}
