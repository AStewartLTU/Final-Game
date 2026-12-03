using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public GameObject gameOverPanel;

    private int currentHealth;
    private bool isGameOver;
    private bool isBarrierActive = false;
    public int hitFlashCount = 3;
    public float hitFlashInterval = 0.07f;
    private Coroutine hitFlashCoroutine;

    void Start()
    {
        Time.timeScale = 1f;

        currentHealth = Mathf.Max(1, maxHealth);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        Debug.Log("Player Health: " + currentHealth);
    }
    public bool IsBarrierActive => isBarrierActive;

    public void SetBarrierActive(bool active)
    {
        isBarrierActive = active;

        if (active)
            Debug.Log("Onyx Barrier activated!");
        else
            Debug.Log("Onyx Barrier deactivated!");
    }

    public void Heal(int amount)
    {
        if (isGameOver || amount <= 0)
        {
            return;
        }

        int previousHealth = currentHealth;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        if (currentHealth > previousHealth)
        {
            Debug.Log("Health restored! Current Health: " + currentHealth);
        }
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    public void TakeDamage(int damage)
    {
       if (isGameOver || currentHealth <= 0 ||
            damage <= 0 || isBarrierActive)
        {
            return;
        }
        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log("Player Health: " + currentHealth);

        PlayHitFlash();
        if (currentHealth == 0)
        {
            Die();
        }
    }

    void PlayHitFlash()
    {
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }

        hitFlashCoroutine = StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        SpriteRenderer[] sprites = GetComponentsInChildren<SpriteRenderer>(true);
        bool[] originalEnabled = new bool[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originalEnabled[i] = sprites[i] != null && sprites[i].enabled;
        }

        float interval = Mathf.Max(0.01f, hitFlashInterval);

        for (int flash = 0; flash < hitFlashCount; flash++)
        {
            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null)
                {
                    sprites[i].enabled = false;
                }
            }

            yield return new WaitForSeconds(interval);

            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null)
                {
                    sprites[i].enabled = originalEnabled[i];
                }
            }

            yield return new WaitForSeconds(interval);
        }

        hitFlashCoroutine = null;
    }

    void Die()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        OnyxBarrier onyxBarrier = GetComponent<OnyxBarrier>();
        if (onyxBarrier != null)
        {
            onyxBarrier.HideCooldownDisplay();
        }
        Debug.Log("Game Over!");

        foreach (Renderer playerRenderer in GetComponentsInChildren<Renderer>())
        {
            playerRenderer.enabled = false;
        }

        foreach (Collider2D playerCollider in GetComponentsInChildren<Collider2D>())
        {
            playerCollider.enabled = false;
        }

        foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>())
        {
            if (behaviour != this)
            {
                behaviour.enabled = false;
            }
        }

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
        }

        Time.timeScale = 0f;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.HideCurrentScore();
            ScoreManager.Instance.DisplayFinalScore();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Error with GameoverPanel");
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}