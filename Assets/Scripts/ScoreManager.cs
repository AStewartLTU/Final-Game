
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("Score Settings")]
    public int enemyKillPoints = 100;
    public int healthPickupPoints = 50;
    public int upgradePickupPoints = 150;

    [Header("UI References")]
    public TMP_Text currentScoreText;
    public TMP_Text finalScoreText;

    private int currentScore;

    public int CurrentScore => currentScore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        currentScore = 0;
    }

    private void Start()
    {
        UpdateScoreDisplay();

        if (finalScoreText != null)
        {
            finalScoreText.gameObject.SetActive(false);
        }
    }

    public void AddScore(int points)
    {
        if (points <= 0)
        {
            return;
        }

        currentScore += points;

        Debug.Log("Score increased! Current Score: " + currentScore);

        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (currentScoreText != null)
        {
            currentScoreText.text = "SCORE: " + currentScore;
        }
    }

    public void DisplayFinalScore()
    {
        if (finalScoreText != null)
        {
            finalScoreText.text = "FINAL SCORE: " + currentScore;
            finalScoreText.gameObject.SetActive(true);
        }
    }

    public void HideCurrentScore()
    {
        if (currentScoreText != null)
        {
            currentScoreText.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
