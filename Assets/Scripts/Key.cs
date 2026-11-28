
using UnityEngine;

public class Key : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerMove player = collision.GetComponent<playerMove>();

            if (player != null)
            {
                player.hasKey = true;
                Destroy(gameObject);

            }
        }
    }
}


