
using UnityEngine;
using TMPro;

public class OnyxBarrier : MonoBehaviour
{
    [Header("Base Barrier Settings")]
    public float barrierDuration = 3f;
    public float cooldown = 10f;

    public GameObject barrierVisual;
    public TMP_Text cooldownText;

    [Header("Upgrade Settings")]
    public float level2Duration = 4f;
    public float level2Cooldown = 9f;

    public float level3Duration = 5f;
    public float level3Cooldown = 8f;

    public float level4Duration = 6f;
    public float level4Cooldown = 7f;

    private PlayerHealth playerHealth;

    private bool isActive;
    private float barrierEndTime;
    private float nextActivationTime;

    private int upgradeLevel = 1;
    public int UpgradeLevel => upgradeLevel;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        if (barrierVisual != null)
        {
            barrierVisual.SetActive(false);
        }
    }

    private void Update()
    {
        UpdateCooldownText();

        if (Input.GetMouseButtonDown(1) &&
            !isActive &&
            Time.time >= nextActivationTime)
        {
            ActivateBarrier();
        }

        if (isActive && Time.time >= barrierEndTime)
        {
            DeactivateBarrier();
        }
    }

    void UpdateCooldownText()
    {
        if (cooldownText == null)
        {
            return;
        }

        if (isActive)
        {
            cooldownText.text =
                "Onyx Barrier LV." + upgradeLevel + ": ACTIVE";
        }
        else if (Time.time >= nextActivationTime)
        {
            cooldownText.text =
                "Onyx Barrier LV." + upgradeLevel + ": READY";
        }
        else
        {
            float remainingTime =
                nextActivationTime - Time.time;

            cooldownText.text =
                "Onyx Barrier LV." + upgradeLevel + ": " +
                Mathf.CeilToInt(remainingTime) + "s";
        }
    }

    void ActivateBarrier()
    {
        if (playerHealth == null)
        {
            Debug.LogError("Onyx Barrier requires PlayerHealth!");
            return;
        }

        isActive = true;

        barrierEndTime = Time.time + barrierDuration;
        nextActivationTime = Time.time + cooldown;

        playerHealth.SetBarrierActive(true);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound(
                AudioManager.Instance.barrierSound
            );
        }

        if (barrierVisual != null)
        {
            barrierVisual.SetActive(true);
        }

        Debug.Log("Onyx Barrier activated! Level: " + upgradeLevel);
    }

    void DeactivateBarrier()
    {
        isActive = false;

        playerHealth.SetBarrierActive(false);

        if (barrierVisual != null)
        {
            barrierVisual.SetActive(false);
        }

        Debug.Log("Onyx Barrier expired!");
    }


    public void HideCooldownDisplay()
    {
        if (cooldownText != null)
        {
            cooldownText.gameObject.SetActive(false);
        }
    }


    public bool UpgradeBarrier()
    {
        if (upgradeLevel >= 4)
        {
            Debug.Log("Onyx Barrier is already at max level!");
            return false;
        }

        upgradeLevel++;

        switch (upgradeLevel)
        {
            case 2:
                barrierDuration = level2Duration;
                cooldown = level2Cooldown;
                break;

            case 3:
                barrierDuration = level3Duration;
                cooldown = level3Cooldown;
                break;

            case 4:
                barrierDuration = level4Duration;
                cooldown = level4Cooldown;
                break;
        }

        Debug.Log("Onyx Barrier upgraded to Level " + upgradeLevel);
        Debug.Log("Duration: " + barrierDuration +
                  " | Cooldown: " + cooldown);

        return true;
    }
}
