
using UnityEngine;

public class HealthItem : MonoBehaviour
{
    public int healingAmount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth playerHealth =
            other.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            int previousHealth = playerHealth.GetHealth();

            playerHealth.Heal(healingAmount);

            int newHealth = playerHealth.GetHealth();

            if (newHealth > previousHealth)
            {
                Debug.Log("Health Item collected!");

                Destroy(gameObject);
            }
        }
    }
}
