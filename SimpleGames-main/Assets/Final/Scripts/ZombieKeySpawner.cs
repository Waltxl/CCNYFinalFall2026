using UnityEngine;

public class ZombieKeySpawner : MonoBehaviour
{
    public GameObject KeyPrefab;
    public Transform KeySpawnPoint;
    private bool KeySpawned = false;
    void Update()
    {
        if (!KeySpawned)
        {
            GameObject[] Zombies = GameObject.FindGameObjectsWithTag("Zombie");

            if (Zombies.Length == 0)
            {
                Instantiate(KeyPrefab, KeySpawnPoint.position, Quaternion.identity);
                KeySpawned = true;
            }
        }
    }
}
