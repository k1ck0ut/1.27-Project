using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public static Timer instance;
    public TextMeshProUGUI timerText;
    public float startTime = 87f;

    float currentTime;
    bool isRunning = false;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        currentTime = startTime;
        isRunning = false;
        UpdateText();
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.StartNewSession();
        }
    }

    void Update()
    {
        if (!isRunning)
            return;

        currentTime -= Time.deltaTime;
        if (currentTime < 0f)
            currentTime = 0f;

        UpdateText();

        if (currentTime <= 0f)
        {
            isRunning = false;
            if (GameOverUI.instance != null)
                GameOverUI.instance.Show();
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.SaveHighScoreIfNeeded();
            }
        }
    }

    void UpdateText()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        int milliseconds = Mathf.FloorToInt((currentTime - (minutes * 60f + seconds)) * 1000f);
        if (milliseconds < 0) milliseconds = 0;
        timerText.text = string.Format("{0:00}:{1:00}:{2:000}", minutes, seconds, milliseconds);
    }

    public void AddTime(float amount)
    {
        currentTime += amount;
        if (currentTime < 0f)
            currentTime = 0f;
        UpdateText();
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void StartTimer()
    {
        if (currentTime > 0f)
        {
            isRunning = true;
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.BeginScoring();
            }
        }
    }

    public void ResetTimer()
    {
        currentTime = startTime;
        isRunning = false;
        UpdateText();
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.StartNewSession();
        }
    }
}