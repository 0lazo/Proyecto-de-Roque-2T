
using UnityEngine;

public class SpecialBullet : MonoBehaviour
{
    public float speed = 10f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, 3f);
    }

    public void SetDirection(int direction)
    {
        rb.linearVelocity = new Vector2(direction * speed, 0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("SpecialWall"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}

