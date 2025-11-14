using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [Header("Score settings")]
    [Tooltip("Points awarded per unit of distance travelled")] public float distanceMultiplier = 1f;
    [Tooltip("Points awarded per enemy kill")] public int killPoints = 100;
    [Tooltip("Points awarded per coin collected")] public int coinPoints = 10;

    private int currentScore = 0;
    private float distancePointsBuffer = 0f;
    private float lastPlayerX;
    private bool scoringActive = false;
    private Transform playerTransform;

    private TextMeshProUGUI currentScoreText;
    private TextMeshProUGUI highScoreText;

    private const string HighScoreKey = "HighScore";

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BuildUIForScene(scene.name);
    }

    public void StartNewSession()
    {
        currentScore = 0;
        distancePointsBuffer = 0f;
        scoringActive = false;
        playerTransform = null;
        UpdateScoreText();
    }

    public void BeginScoring()
    {
        if (scoringActive) return;
        scoringActive = true;
        if (playerTransform == null)
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }
        if (playerTransform != null)
        {
            lastPlayerX = playerTransform.position.x;
        }
    }

    public void AddKillPoints()
    {
        currentScore += killPoints;
        UpdateScoreText();
    }

    public void AddCoinPoints()
    {
        currentScore += coinPoints;
        UpdateScoreText();
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    public int GetHighScore()
    {
        return PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    public void SaveHighScoreIfNeeded()
    {
        int stored = GetHighScore();
        if (currentScore > stored)
        {
            PlayerPrefs.SetInt(HighScoreKey, currentScore);
            PlayerPrefs.Save();
        }
    }

    private void Update()
    {
        if (scoringActive && playerTransform != null)
        {
            float currentX = playerTransform.position.x;
            float deltaX = currentX - lastPlayerX;
            lastPlayerX = currentX;
            if (deltaX > 0f)
            {
                distancePointsBuffer += deltaX * distanceMultiplier;
                int wholePoints = Mathf.FloorToInt(distancePointsBuffer);
                if (wholePoints > 0)
                {
                    currentScore += wholePoints;
                    distancePointsBuffer -= wholePoints;
                    UpdateScoreText();
                }
            }
        }
    }

    private void BuildUIForScene(string sceneName)
    {
        currentScoreText = null;
        highScoreText = null;

        if (sceneName == "Game2")
        {
            GameObject scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null)
            {
                currentScoreText = scoreObj.GetComponent<TextMeshProUGUI>();
            }

            TimerStarter existingStarter = Object.FindFirstObjectByType<TimerStarter>();
            if (existingStarter == null)
            {
                GameObject starterObj = new GameObject("TimerStarter");
                starterObj.AddComponent<TimerStarter>();
            }
        }
        else if (sceneName == "MainMenu")
        {
            GameObject hsObj = GameObject.Find("HighScoreText");
            if (hsObj != null)
            {
                highScoreText = hsObj.GetComponent<TextMeshProUGUI>();
                int high = GetHighScore();
                highScoreText.text = "High Score: " + high;
            }

            TimerStarter existingStarter = Object.FindFirstObjectByType<TimerStarter>();
            if (existingStarter != null)
            {
                Destroy(existingStarter.gameObject);
            }
        }
    }

    private void UpdateScoreText()
    {
        if (currentScoreText != null)
        {
            currentScoreText.text = "Score: " + currentScore;
        }
    }
}