using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    public int health = 10;

    public ZombieGameManager gameManager;
    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            gameManager.ZombieKilled();

            Destroy(gameObject);
        }
    }
}
