
using UnityEngine;

public class LightBlast : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float fireCooldown = 1f;
    public float spawnDistance = 0.6f;

    [Header("Upgrade Settings")]
    public float level2Cooldown = 0.4f;
    public float level3Cooldown = 0.3f;
    public float level4Cooldown = 0.2f;

    private float nextFireTime;
    private int upgradeLevel = 1;
    public int UpgradeLevel => upgradeLevel;

    private PlayerController playerController;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) &&
            Time.time >= nextFireTime)
        {
            Fire();
        }
    }
    void Fire()
    {
        if (playerController == null || projectilePrefab == null)
        {
            return;
        }

        Vector2 direction = playerController.FacingDirection;

        if (direction == Vector2.zero)
        {
            direction = Vector2.down;
        }

        Vector2 spawnPosition =
            (Vector2)transform.position + direction * spawnDistance;

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.Launch(direction);
        }

        nextFireTime = Time.time + fireCooldown;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound(
                AudioManager.Instance.lightBlastSound
            );
        }
    }

    public bool UpgradeFireRate()
    {
        if (upgradeLevel >= 4)
        {
            Debug.Log("Light Blast is already at max level!");
            return false;
        }

        upgradeLevel++;

        switch (upgradeLevel)
        {
            case 2:
                fireCooldown = level2Cooldown;
                break;

            case 3:
                fireCooldown = level3Cooldown;
                break;

            case 4:
                fireCooldown = level4Cooldown;
                break;
        }

        Debug.Log("Light Blast upgraded to Level " + upgradeLevel);
        Debug.Log("Current Fire Cooldown: " + fireCooldown);

        return true;
    }
}
