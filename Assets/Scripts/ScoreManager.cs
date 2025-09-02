using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    
    [Header("Score Settings")]
    public TMP_Text scoreText; // UI element to display score
    public int scorePerBee = 10; // Points per bee destroyed by swatter
    
    private int score = 0;
    
    void Awake()
    {
        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Validate scoreText
        if (scoreText == null)
        {
            Debug.LogWarning($"[{gameObject.name}] Score Text is not assigned! Please assign a TMP_Text component in the Inspector.");
        }
        
        // Hide score UI initially
        HideScoreUI();
    }
    
    public void AddScore(int points)
    {
        score += points;
        Debug.Log($"[ScoreManager] Score increased by {points}. New score: {score}");
        UpdateScoreUI();
    }
    
    public int GetScore()
    {
        return score;
    }
    
    public void ShowScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.gameObject.SetActive(true);
            UpdateScoreUI();
            Debug.Log($"[ScoreManager] Score UI shown.");
        }
    }
    
    public void HideScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.gameObject.SetActive(false);
            Debug.Log($"[ScoreManager] Score UI hidden.");
        }
    }
    
    private void UpdateScoreUI()
    {
        if (scoreText != null && scoreText.gameObject.activeSelf)
        {
            scoreText.text = $"Score: {score}";
        }
    }
}