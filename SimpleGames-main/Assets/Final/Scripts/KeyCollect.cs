using UnityEngine;

public class KeyCollect : MonoBehaviour
{
    public string KeyName;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPrefs.SetInt(KeyName, 1);
            PlayerPrefs.Save();

            Debug.Log(KeyName + " collected!");

            Destroy(gameObject);
        }
    }
}
