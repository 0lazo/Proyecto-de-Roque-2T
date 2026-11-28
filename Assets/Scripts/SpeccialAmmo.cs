
using UnityEngine;

public class SpeccialAmmo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerMove player = collision.GetComponentInParent<playerMove>();

            if (player != null)
            {
                player.hasSpecialWeapon = true;

                Destroy(gameObject);
            }
        }
    }
}
