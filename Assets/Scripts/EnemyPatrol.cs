using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;

    private int direction = 1;

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            direction *= -1;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            playerMove player = collision.gameObject.GetComponent<playerMove>();

            if (player != null)
            {
                player.Die();
            }
        }
    }
}