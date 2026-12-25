using UnityEngine;
using UnityEngine.SceneManagement;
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
    public GameObject restartButton; // Restart Button GameObject

    public bool IsGameOver { get; private set; }

    void Start()
    {
        Time.timeScale = 1f;
        IsGameOver = false;

        SetGameOverUI(false);
        UpdateUI();
    }

    public void AddLives(int value)
    {
        if (IsGameOver) return;

        lives += value;

        if (lives <= 0)
        {
            lives = 0;
            IsGameOver = true;
            SetGameOverUI(true);
            Debug.Log("Game Over");
        }

        UpdateUI();
    }

    public void AddScore(int value)
    {
        if (IsGameOver) return;

        score += value;
        UpdateUI();
    }

    // Hook this up to the Restart Button's OnClick() event in the Inspector
    public void RestartGame()
    {
        Time.timeScale = 1f;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }

    // // ABSTRACTION: Centralizes Game Over UI visibility changes
    private void SetGameOverUI(bool isVisible)
    {
        if (gameOverText != null)
        {
            gameOverText.SetActive(isVisible);
        }

        if (restartButton != null)
        {
            restartButton.SetActive(isVisible);
        }
    }

    // Helper method to refresh text on screen
    private void UpdateUI()
    {
        if (livesText != null) livesText.text = "Lives: " + lives;
        if (scoreText != null) scoreText.text = "Score: " + score;
    }
}
