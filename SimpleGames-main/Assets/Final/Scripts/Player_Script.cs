using UnityEngine;
using UnityEngine.SceneManagement;

public class Player_Script : MonoBehaviour
{
    public float speed = 5f;
    public int Health = 5;
    public Rigidbody2D RB;
    public Vector2 Movement;
    void Start()
    {
        RB = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        Movement = Vector2.zero;

        if (Input.GetKey(KeyCode.W))
        {
            Movement.y = 1;
        }

        if (Input.GetKey(KeyCode.S))
        {
            Movement.y = -1;
        }

        if (Input.GetKey(KeyCode.A))
        {
            Movement.x = -1;
        }

        if (Input.GetKey(KeyCode.D))
        {
            Movement.x = 1;
        }

        Movement = Movement.normalized;
    }
    void FixedUpdate()
    {
        RB.linearVelocity = Movement * speed;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Zombie"))
        {
            TakeDamage(1);
        }
        if (other.gameObject.CompareTag("Hazard"))
        {
            Die();
        }
        else if (other.gameObject.CompareTag("UpExit"))
        {
            SceneManager.LoadScene("UpSide");
        }
        else if (other.gameObject.CompareTag("LeftExit"))
        {
            SceneManager.LoadScene("LeftSide");
        }
        else if (other.gameObject.CompareTag("RightExit"))
        {
            SceneManager.LoadScene("RightSide");
        }
        else if (other.gameObject.CompareTag("DownExit"))
        {
            SceneManager.LoadScene("DownSide");
        }
    }
    public void TakeDamage(int Damage)
    {
        Health -= Damage;

        Debug.Log("Player Health: " + Health);

        if (Health <= 0)
        {
            Die();
        }
    }
    public void Die()
    {
        SceneManager.LoadScene("Game Over");
    }
}
