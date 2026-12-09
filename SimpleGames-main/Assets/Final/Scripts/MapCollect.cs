using UnityEngine;

public class MapCollect : MonoBehaviour
{
    public static bool HasMap = false;
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HasMap = true;
            Destroy(gameObject);
        }
    }
}
