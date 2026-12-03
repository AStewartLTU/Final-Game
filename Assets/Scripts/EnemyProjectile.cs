
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    public float lifetime = 4f;

    private Rigidbody2D rb;
    private int damage;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, float speed, int projectileDamage)
    {
        damage = projectileDamage;

        rb.gravityScale = 0f;
        rb.linearVelocity = direction.normalized * speed;

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            Debug.Log("Enemy projectile hit the player!");

            playerHealth.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        
        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
