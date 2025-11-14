using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;

    public int coinCount = 0;
    public TextMeshProUGUI coinText;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            LoadCoins();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        FindCoinTextIfMissing();
        UpdateUI();
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        FindCoinTextIfMissing();
        UpdateUI();
    }

    private void FindCoinTextIfMissing()
    {
        if (coinText == null)
        {
            coinText = Object.FindFirstObjectByType<TextMeshProUGUI>();
        }
    }

    public void AddCoin(int amount)
    {
        coinCount += amount;
        UpdateUI();
        SaveCoins();
    }

    public bool SpendCoins(int amount)
    {
        if (coinCount >= amount)
        {
            coinCount -= amount;
            UpdateUI();
            SaveCoins();
            return true;
        }
        return false;
    }

    private void UpdateUI()
    {
        if (coinText != null)
            coinText.text = coinCount.ToString();
    }

    private void SaveCoins()
    {
        PlayerPrefs.SetInt("Coins", coinCount);
        PlayerPrefs.Save();
    }

    private void LoadCoins()
    {
        coinCount = PlayerPrefs.GetInt("Coins", 0);
    }
}
