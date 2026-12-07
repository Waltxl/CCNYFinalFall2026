using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed = 10f;
    public int Damage = 2;
    public Rigidbody2D RB;

    void Start()
    {
        RB = GetComponent<Rigidbody2D>();
    }

    public void Shoot(Vector2 Direction)
    {
        RB.linearVelocity = Direction * Speed;

        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            ZombieHealth Zombie =
                collision.GetComponent<ZombieHealth>();

            if (Zombie != null)
            {
                Zombie.TakeDamage(Damage);
            }

            Destroy(gameObject);
        }
    }
}
