using UnityEngine;

public class ZombieSpawner :MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;
    public int zombieCount = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnZombies();
    }

    public void SpawnZombies()
    {
        if (zombiePrefab == null || spawnPoints.Length == 0)
        {
            return;
        }

        for (int i = 0; i < zombieCount; i++)
        {
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(zombiePrefab, point.position, Quaternion.identity);
        }
    }
}
