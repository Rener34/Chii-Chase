using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Elements")]
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("Food Tracking")]
    private int totalFoodCount;
    private int currentFoodCollected = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        totalFoodCount = FindObjectsByType<FoodItem>(FindObjectsSortMode.None).Length;
    }

    public void CollectFood()
    {
        currentFoodCollected++;
        if (currentFoodCollected >= totalFoodCount)
        {
            TriggerWin();
        }
    }

    private void TriggerWin()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void TriggerGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }

    // Add this method to load the Main Menu scene by name
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Reset time scale so the menu isn't frozen!
        SceneManager.LoadScene("MainMenu");
    }

    // Add this method to start the game from the Main Menu
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("chii-chase_project"); // Replace with your actual game scene name if different
    }
}