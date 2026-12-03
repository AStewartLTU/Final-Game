using UnityEngine;

public class OnyxBarrierItemSpawner : MonoBehaviour
{
    public GameObject onyxBarrierUpgradePrefab;
    public Transform player;

    public float initialSpawnDelay = 2f;
    public float spawnInterval = 25f;
    public float minimumSpawnDistance = 4.5f;
    public float arenaSizeX = 8f;
    public float arenaSizeY = 5f;
    public float spawnCheckRadius = 0.6f;
    public float spawnInset = 0.75f;

    private float nextSpawnTime;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        nextSpawnTime = Time.time + initialSpawnDelay;
    }

    void Update()
    {
        if (Time.time < nextSpawnTime)
        {
            return;
        }

        if (FindObjectsByType<OnyxBarrierItem>(FindObjectsSortMode.None).Length == 0)
        {
            TrySpawnPickup();
        }

        nextSpawnTime = Time.time + spawnInterval;
    }

    void TrySpawnPickup()
    {
        if (player == null || onyxBarrierUpgradePrefab == null)
        {
            Debug.LogWarning("Onyx Barrier Upgrade Spawner is missing a player or prefab reference.");
            return;
        }

        Rect spawnArea = ArenaSpawnUtility.GetPlayableRect(Vector2.zero, arenaSizeX, arenaSizeY, spawnInset + spawnCheckRadius);

        for (int i = 0; i < 60; i++)
        {
            Vector2 spawnPosition = ArenaSpawnUtility.RandomPoint(spawnArea);

            if (Vector2.Distance(spawnPosition, player.position) < minimumSpawnDistance)
            {
                continue;
            }

            if (Physics2D.OverlapCircle(spawnPosition, spawnCheckRadius) != null)
            {
                continue;
            }

            Instantiate(onyxBarrierUpgradePrefab, spawnPosition, Quaternion.identity);
            Debug.Log("Onyx Barrier Upgrade spawned at a safe distance!");
            return;
        }

        Debug.Log("No suitable Onyx Barrier Upgrade spawn position found.");
    }
}
