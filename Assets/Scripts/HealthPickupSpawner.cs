
using UnityEngine;

public class HealthPickupSpawner : MonoBehaviour
{
    public GameObject healthPickupPrefab;
    public Transform player;

    public float spawnInterval = 15f;
    public float minimumSpawnDistance = 4.5f;

    public float arenaSizeX = 8f;
    public float arenaSizeY = 5f;

    public int maxActivePickups = 2;

    public float spawnCheckRadius = 0.6f;
    public float spawnInset = 0.75f;

    private float nextSpawnTime;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        nextSpawnTime = Time.time + 5f;
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            if (CanSpawnPickup())
            {
                SpawnHealthPickup();
            }

            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    bool CanSpawnPickup()
    {
        HealthItem[] activePickups =
            FindObjectsByType<HealthItem>(
                FindObjectsSortMode.None
            );

        return activePickups.Length < maxActivePickups;
    }

    void SpawnHealthPickup()
    {
        if (player == null || healthPickupPrefab == null)
        {
            Debug.LogWarning("Health Pickup Spawner is missing a reference.");
            return;
        }

        Rect spawnArea = ArenaSpawnUtility.GetPlayableRect(Vector2.zero, arenaSizeX, arenaSizeY, spawnInset + spawnCheckRadius);

        for (int i = 0; i < 60; i++)
        {
            Vector2 spawnPosition = ArenaSpawnUtility.RandomPoint(spawnArea);

            // Keep the pickup away from the player
            if (Vector2.Distance(spawnPosition, player.position)
                < minimumSpawnDistance)
            {
                continue;
            }

            // Prevent spawning inside walls or other objects
            if (Physics2D.OverlapCircle(
                spawnPosition,
                spawnCheckRadius
            ) != null)
            {
                continue;
            }

            Instantiate(
                healthPickupPrefab,
                spawnPosition,
                Quaternion.identity
            );

            Debug.Log("Health pickup spawned!");

            return;
        }

        Debug.Log("Could not find a suitable pickup spawn position.");
    }
}
