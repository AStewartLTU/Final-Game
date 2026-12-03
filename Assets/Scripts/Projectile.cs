
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float projectileSpeed = 10f;
    public float lifetime = 2f;
    public int damage = 1;

    public GameObject impactEffectPrefab;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity = direction * projectileSpeed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            return;

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            Debug.Log("Projectile hit enemy!");

            if (impactEffectPrefab != null)
            {
                GameObject effect = Instantiate(
                    impactEffectPrefab,
                    transform.position,
                    Quaternion.identity
                );

                ParticleSystem[] particles =
                    effect.GetComponentsInChildren<ParticleSystem>(true);

                foreach (ParticleSystem particle in particles)
                {
                    particle.Play(true);
                }

                Debug.Log("Impact particle effect instantiated!");

                Destroy(effect, 3f);
            }
            else
            {
                Debug.LogError("Impact Effect Prefab is not assigned!");
            }

            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
            Destroy(gameObject);
    }
}
