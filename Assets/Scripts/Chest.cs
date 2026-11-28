
using UnityEngine;

public class Chest : MonoBehaviour
{
    public int health = 1;

    public GameObject keyPrefab;

    public void TakeDamage()
    {
        health--;

        if (health <= 0)
        {
            Instantiate(keyPrefab, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}

