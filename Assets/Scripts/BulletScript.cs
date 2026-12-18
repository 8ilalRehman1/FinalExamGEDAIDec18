using UnityEngine;

public class BulletScript : MonoBehaviour
{
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityY += 0.5f;

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Bullet has collided with something");
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
        }

    }
}
