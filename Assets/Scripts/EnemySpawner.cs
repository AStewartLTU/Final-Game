using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public float spawnInterval = 3f;
    public float minSpawnDistance = 6f;
    public float maxSpawnDistance = 10f;
    public float arenaPadding = 0.5f;
    public float spawnCheckRadius = 0.75f;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        InvokeRepeating(nameof(SpawnEnemy), spawnInterval, spawnInterval);
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || player == null)
        {
            return;
        }

        float clearance = GetEnemyClearance();
        Rect spawnArea = ArenaSpawnUtility.GetPlayableRect(
            Vector2.zero,
            12f,
            7f,
            arenaPadding + clearance
        );

        float minimumDistance = Mathf.Max(0f, minSpawnDistance);
        float maximumDistance = Mathf.Max(minimumDistance, maxSpawnDistance);

        for (int attempt = 0; attempt < 100; attempt++)
        {
            Vector2 direction = Random.insideUnitCircle;
            if (direction.sqrMagnitude < 0.001f)
            {
                continue;
            }

            float distance = Random.Range(minimumDistance, maximumDistance);
            Vector2 spawnPosition = (Vector2)player.position + direction.normalized * distance;

            if (!spawnArea.Contains(spawnPosition))
            {
                continue;
            }

            if (Physics2D.OverlapCircle(spawnPosition, clearance) != null)
            {
                continue;
            }

            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            Debug.Log("Enemy spawned inside arena at a safe distance!");
            return;
        }

        Debug.LogWarning("No clear in-bounds enemy spawn position was available");
    }

    float GetEnemyClearance()
    {
        float clearance = Mathf.Max(0.1f, spawnCheckRadius);
        Collider2D[] colliders = enemyPrefab.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D enemyCollider in colliders)
        {
            if (enemyCollider != null && enemyCollider.enabled)
            {
                clearance = Mathf.Max(clearance, enemyCollider.bounds.extents.magnitude);
            }
        }

        return clearance;
    }
}