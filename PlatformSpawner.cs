using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [Header("Platform Prefab")]
    public GameObject platformPrefab;

    [Header("Spawn Parameters")]
    public int initialCount = 10;
    public float minGap = 1.5f;
    public float maxGap = 3.5f;
    public float minY = -2f;
    public float maxY = 3f;
    public float platformWidth = 3f;

    [Header("Follow Player")]
    public Transform player;
    public float spawnAheadDistance = 20f;

    private float nextSpawnX;
    private Queue<GameObject> platformPool = new Queue<GameObject>();
    private float despawnX;

    void Start()
    {
        if (platformPrefab == null)
        {
            Debug.LogError("PlatformSpawner: Assign a platformPrefab!");
            return;
        }

        nextSpawnX = transform.position.x;
        despawnX = transform.position.x - 10f;

        // Pre-fill the pool
        for (int i = 0; i < initialCount; i++)
        {
            SpawnPlatform();
        }
    }

    void Update()
    {
        if (player == null) return;

        // Spawn ahead of player
        while (nextSpawnX < player.position.x + spawnAheadDistance)
        {
            SpawnPlatform();
        }

        // Despawn platforms that are far behind
        if (platformPool.Count > 0)
        {
            GameObject first = platformPool.Peek();
            if (first.transform.position.x < player.position.x - spawnAheadDistance)
            {
                platformPool.Dequeue();
                Destroy(first);
            }
        }
    }

    void SpawnPlatform()
    {
        float gap = Random.Range(minGap, maxGap);
        float y = Random.Range(minY, maxY);

        Vector3 pos = new Vector3(nextSpawnX + gap, y, 0);
        GameObject platform = Instantiate(platformPrefab, pos, Quaternion.identity);
        platform.name = "Platform_" + nextSpawnX.ToString("0.0");
        platformPool.Enqueue(platform);

        nextSpawnX = pos.x + platformWidth;
    }
}
