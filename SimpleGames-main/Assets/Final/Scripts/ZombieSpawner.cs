using UnityEngine;
using System.Collections;

public class ZombieSpawner :MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;
    public int zombieCount = 10;
    public float spawnTime = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnZombies());
    }

    IEnumerator SpawnZombies()
    {
        for (int i = 0; i < zombieCount; i++)
        {
            if (zombiePrefab == null || spawnPoints.Length == 0)
            {
                yield break;
            }
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

            Instantiate(zombiePrefab, point.position, Quaternion.identity);

            yield return new WaitForSeconds(spawnTime);
        }
    }
}
