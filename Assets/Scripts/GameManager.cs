using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Needed for TextMeshPro UI

public class GameManager : MonoBehaviour
{
    // // ENCAPSULATION: Singleton access with private setter prevents external overwrite
    public static GameManager Instance { get; private set; }

    [Header("Starting Values")]
    [SerializeField] private int startingLives = 5;

    // // ENCAPSULATION: Backing fields protect Lives and Score from invalid external edits
    private int lives;
    private int score;

    public int Lives
    {
        get => lives;
        private set => lives = Mathf.Max(0, value);
    }

    public int Score
    {
        get => score;
        private set => score = Mathf.Max(0, value);
    }

    public bool IsGameOver { get; private set; }

    [Header("UI References (Assign these in the Inspector)")]
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverText; // UI Text or Panel for Game Over
    [SerializeField] private GameObject restartButton; // Restart Button GameObject

    [Header("Gameplay References")]
    [SerializeField] private SpawnManager spawnManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        Lives = startingLives;
        Score = 0;
        IsGameOver = false;

        SetGameOverUI(false);
        UpdateUI();
    }

    public void AddLives(int value)
    {
        if (IsGameOver) return;

        Lives += value;

        if (Lives <= 0)
        {
            TriggerGameOver();
        }

        UpdateUI();
    }

    public void AddScore(int value)
    {
        if (IsGameOver) return;

        Score += value;
        UpdateUI();
    }

    // Hook this up to the Restart Button's OnClick() event in the Inspector
    public void RestartGame()
    {
        Time.timeScale = 1f;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }

   // // ABSTRACTION: Centralizes Game Over transition, cleanup, UI visibility, and spawning shutdown
private void TriggerGameOver()
{
    IsGameOver = true;
    ClearAnimalsInScene();
    SetGameOverUI(true);

    if (spawnManager != null)
    {
        spawnManager.StopSpawning();
    }

    Debug.Log("Game Over");
}

private void ClearAnimalsInScene()
{
    GameObject[] animals = GameObject.FindGameObjectsWithTag("Animal");
    foreach (GameObject animal in animals)
    {
        if (animal != null)
        {
            Destroy(animal);
        }
    }
}

     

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
        if (livesText != null) livesText.text = "Lives: " + Lives;
        if (scoreText != null) scoreText.text = "Score: " + Score;
    }
}
