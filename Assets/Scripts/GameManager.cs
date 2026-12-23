using UnityEngine;
using TMPro; // Needed for TextMeshPro UI

public class GameManager : MonoBehaviour
{
    // Variables
    public int lives = 5;
    public int score = 0;

    // UI References (Assign these in the Inspector)
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverText; // UI Text or Panel for Game Over

    void Start()
    {
        // Hide Game Over text at the start
        if (gameOverText != null) 
        {
            gameOverText.SetActive(false);
        }

        UpdateUI();
    }

    public void AddLives(int value)
    {
        lives += value;

        if (lives <= 0)
        {
            lives = 0;
            if (gameOverText != null) 
            {
                gameOverText.SetActive(true);
            }
            Debug.Log("Game Over");
        }

        UpdateUI();
    }

    public void AddScore(int value)
    { 
        score += value;
        UpdateUI();
    }

    // Helper method to refresh text on screen
    private void UpdateUI()
    {
        if (livesText != null) livesText.text = "Lives: " + lives;
        if (scoreText != null) scoreText.text = "Score: " + score;
    }
}
