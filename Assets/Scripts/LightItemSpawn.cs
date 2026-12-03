using UnityEngine;

public class LightBlastItemSpawner : MonoBehaviour
{
    public GameObject lightBlastItemPrefab;
    public Transform player;

    public float spawnInterval = 20f;
    public float minimumSpawnDistance = 4.5f;

    public float arenaSizeX = 8f;
    public float arenaSizeY = 5f;

    public int maxActiveItems = 1;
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

        nextSpawnTime = Time.time + 10f;
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            if (CanSpawnItem())
            {
                TrySpawnPickup(
                    lightBlastItemPrefab,
                    "Light Blast Upgrade",
                    "Light Blast Item Spawner is missing a prefab reference.");
            }

            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    bool CanSpawnItem()
    {
        LightBlastItem[] activeItems =
            FindObjectsByType<LightBlastItem>(FindObjectsSortMode.None);

        return activeItems.Length < maxActiveItems;
    }

    void TrySpawnPickup(GameObject prefab, string itemName, string missingReferenceMessage)
    {
        if (player == null || prefab == null)
        {
            Debug.LogWarning(missingReferenceMessage);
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

            Instantiate(prefab, spawnPosition, Quaternion.identity);
            Debug.Log(itemName + " spawned at a safe distance!");
            return;
        }

        Debug.Log("No suitable " + itemName + " spawn position found.");
    }
}
