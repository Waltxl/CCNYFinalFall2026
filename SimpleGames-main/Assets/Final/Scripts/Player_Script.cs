using UnityEngine;
using UnityEngine.SceneManagement;

public class Player_Script : MonoBehaviour
{
    public float speed = 5f;
    public int Health = 5;

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector2.down * speed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Zombie"))
        {
            TakeDamage(1);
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

    void Die()
    {
        Debug.Log("Player Died!");

        Destroy(gameObject);
    }
}
