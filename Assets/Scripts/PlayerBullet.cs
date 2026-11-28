
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public float speed = 10f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Destroy(gameObject, 3f);
    }

    public void SetDirection(int direction)
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            return;
        }

        rb.linearVelocity = new Vector2(direction * speed, 0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }

        if (collision.CompareTag("Breakable"))
        {
            Chest box = collision.GetComponent<Chest>();

            if (box != null)
            {
                box.TakeDamage();
            }

            Destroy(gameObject);
        }
        if (collision.CompareTag("WeakWall"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
