using UnityEngine;

public class ZombieMovement : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player != null)
        {
            Vector3 direction = player.position - transform.position;

            direction.Normalize();

            transform.position += direction * speed * Time.deltaTime;
        }
    }
}
