using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public GameObject bossPrefab;
    public float bossSpawnTime = 30f;

    public float spawnRate = 2f;

    private bool bossSpawned = false;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    void Update()
    {
        if (!bossSpawned && Time.time >= bossSpawnTime)
        {
            SpawnBoss();
            bossSpawned = true;
        }
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(1f);

        while (!bossSpawned)
        {
            Debug.Log("SPAWN ENEMY");

            if (enemyPrefab != null)
            {
                Instantiate(enemyPrefab, Vector3.zero, Quaternion.identity);
            }
            else
            {
                Debug.LogError("enemyPrefab NULL");
            }

            yield return new WaitForSeconds(spawnRate);
        }
    }

    void SpawnBoss()
    {
        if (bossPrefab == null)
        {
            Debug.LogError("bossPrefab NULL");
            return;
        }

        Vector3 pos = new Vector3(0f, 4f, 0f);

        Instantiate(
            bossPrefab,
            pos,
            Quaternion.Euler(0f, 0f, 180f)
        );

        Debug.Log("BOSS SPAWNED");
    }
}