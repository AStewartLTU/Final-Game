
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Health and Contact Damage")]
    public int health = 3;
    public int contactDamage = 1;
    public float attackCooldown = 1f;

    [Header("Ranged Attack")]
    public GameObject enemyProjectilePrefab;
    public int rangedAttackUnlockPowerLevel = 5;
    public float rangedAttackCooldown = 2.5f;
    public float projectileSpeed = 4f;
    public float projectileSpawnDistance = 0.6f;
    public int projectileDamage = 1;

    [Header("Visual Effects")]
    public GameObject enemyDefeatEffectPrefab;

    private Rigidbody2D rb;
    private Transform player;
    private LightBlast playerLightBlast;
    private OnyxBarrier playerOnyxBarrier;


    private float nextAttackTime;
    private float nextRangedAttackTime;

    private SpriteRenderer[] enemySprites;

    [Header("Enemy Damage Colors")]
    public Color fullHealthColor = new Color32(113, 57, 181, 255);
    public Color damagedColor = new Color32(160, 68, 184, 255);
    public Color criticalColor = new Color32(213, 47, 114, 255);
    public static int TotalKills { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetKillCounter()
    {
        TotalKills = 0;
    }

    void UpdateEnemyColor()
    {
       
        
            Color targetColor;

            if (health >= 3)
            {
                targetColor = fullHealthColor;
            }
            else if (health == 2)
            {
                targetColor = damagedColor;
            }
            else
            {
                targetColor = criticalColor;
            }

            foreach (SpriteRenderer sprite in enemySprites)
            {
                sprite.color = targetColor;
            }
        }


        void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        enemySprites = GetComponentsInChildren<SpriteRenderer>();

        UpdateEnemyColor();
    }

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;

            playerLightBlast =
                playerObject.GetComponent<LightBlast>();

            playerOnyxBarrier =
                playerObject.GetComponent<OnyxBarrier>();
        }
    }
    void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }


        PlayerHealth playerHealth =
            player.GetComponent<PlayerHealth>();

        if (playerHealth == null || playerHealth.GetHealth() <= 0)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction =
            ((Vector2)player.position - rb.position).normalized;

       
        rb.linearVelocity = direction * moveSpeed;

        
        int totalPowerUpLevel = 0;

        if (playerLightBlast != null)
        {
            totalPowerUpLevel += playerLightBlast.UpgradeLevel;
        }

        if (playerOnyxBarrier != null)
        {
            totalPowerUpLevel += playerOnyxBarrier.UpgradeLevel;
        }

        
        if (totalPowerUpLevel >= rangedAttackUnlockPowerLevel)
        {
            TryShootAtPlayer(direction);
        }



    }

    void TryShootAtPlayer(Vector2 direction)
    {
        if (enemyProjectilePrefab == null)
        {
            return;
        }

        if (Time.time < nextRangedAttackTime)
        {
            return;
        }

        ShootAtPlayer(direction);

        nextRangedAttackTime =
            Time.time + rangedAttackCooldown;
    }

    void ShootAtPlayer(Vector2 direction)
    {
        Vector2 spawnPosition =
            rb.position + direction * projectileSpawnDistance;

        GameObject projectile = Instantiate(
            enemyProjectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        EnemyProjectile projectileScript =
            projectile.GetComponent<EnemyProjectile>();

        if (projectileScript != null)
        {
            projectileScript.Launch(
                direction,
                projectileSpeed,
                projectileDamage
            );
        }
    }

    void SpawnDefeatEffect()
    {
        if (enemyDefeatEffectPrefab == null)
        {
            return;
        }

        GameObject effect = Instantiate(
            enemyDefeatEffectPrefab,
            transform.position,
            Quaternion.identity
        );

        ParticleSystem[] particles =
            effect.GetComponentsInChildren<ParticleSystem>(true);

        foreach (ParticleSystem particle in particles)
        {
            particle.Play(true);
        }

        Destroy(effect, 3f);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        if (Time.time < nextAttackTime)
        {
            return;
        }

        PlayerHealth playerHealth =
            collision.collider.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(contactDamage);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || health <= 0)
        {
            return;
        }

        health -= damage;

        Debug.Log("Enemy health: " + health);

        if (health > 0)
        {
            UpdateEnemyColor();
        }

        if (health <= 0)
        {
            TotalKills++;
            SpawnDefeatEffect();

            if (ScoreManager.Instance != null)
{
    ScoreManager.Instance.AddScore(100);
}

            Debug.Log("Enemy destroyed! Total kills: " + TotalKills);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound(
                    AudioManager.Instance.enemyDeathSound
                );
            }

            Destroy(gameObject);
        }
        else
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound(
                    AudioManager.Instance.enemyHitSound
                );
            }
        }
    }
}
