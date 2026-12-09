using UnityEngine;
using System.Collections;

public class ZombieSpawner :MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;
    public int zombieCount = 15;
    public float spawnTime = 2f;

    public ZombieGameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager.zombiesLeft = zombieCount;

        gameManager.zombieText.text = "Zombies Left: " + zombieCount;

        StartCoroutine(SpawnZombies());
    }

    IEnumerator SpawnZombies()
    {
        for (int i = 0; i < zombieCount; i++)
        {
            if (zombiePrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            {
                yield break;
            }
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

            GameObject zombie = Instantiate(zombiePrefab, point.position, Quaternion.identity);

            ZombieHealth health = zombie.GetComponent<ZombieHealth>();

            health.gameManager = gameManager;

            yield return new WaitForSeconds(spawnTime);
        }
    }
}
