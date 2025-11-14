using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI instance;
    public GameObject gameOverPanel;

    void Awake()
    {
        instance = this;
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Show()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.SaveHighScoreIfNeeded();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
