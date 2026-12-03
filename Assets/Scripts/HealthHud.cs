using UnityEngine;

public class HealthHUD : MonoBehaviour
{
    public GameObject[] hearts;

    private PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth was not found!");
            return;
        }

        UpdateHealthDisplay();
    }

    void Update()
    {
        UpdateHealthDisplay();
    }

    void UpdateHealthDisplay()
    {
        if (playerHealth == null)
        {
            return;
        }

        int currentHealth = playerHealth.GetHealth();

        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].SetActive(i < currentHealth);
        }
    }
}









