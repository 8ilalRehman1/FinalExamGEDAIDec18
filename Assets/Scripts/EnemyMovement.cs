using UnityEngine;

public class EnemyMovement : MonoBehaviour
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
    }
    private void OnCollision2DEnter(Collision2D collision)
    {
        Debug.Log("Enemy has collided with something");
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Destroy(gameObject);
        }

    }
}
