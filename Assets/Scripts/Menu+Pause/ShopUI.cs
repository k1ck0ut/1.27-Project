using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [System.Serializable]
    public class ColourOption
    {
        public string name;
        public Color colour;
        public int price;
        public Button button;
        [Tooltip("Optional icon to display instead of a plain colour block")] public Sprite icon;
    }

    public ColourOption[] options;

    public GameObject shopPanel;
    public TextMeshProUGUI coinDisplay;

    const string PLAYER_COLOR_KEY = "PlayerColor";
    const string PONCHO_OWNED_PREFIX = "PonchoOwned_";

    void Start()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        if (options != null && options.Length > 0)
        {
            string key = PONCHO_OWNED_PREFIX + options[0].name;
            if (!PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.SetInt(key, 1);
            }
        }

        SetupButtons();
        UpdateCoinDisplay();
    }

    void SetupButtons()
    {
        if (options == null) return;

        for (int i = 0; i < options.Length; i++)
        {
            int index = i;
            var option = options[i];
            if (option.button == null) continue;

            Image img = option.button.GetComponent<Image>();
            if (img != null)
            {
                if (option.icon != null)
                {
                    img.sprite = option.icon;
                    img.color = Color.white;
                }
                else
                {
                    img.sprite = null;
                    Color c = option.colour;
                    if (c.a <= 0f) c.a = 1f;
                    img.color = c;
                }
            }

            TextMeshProUGUI txt = option.button.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null)
            {
                bool owned = IsColourOwned(option);
                if (owned)
                {
                    txt.text = option.name + "\nOwned";
                }
                else
                {
                    txt.text = option.name + "\n" + option.price + "c";
                }
            }

            option.button.onClick.RemoveAllListeners();
            option.button.onClick.AddListener(() => PurchaseColour(index));
        }
    }

    bool IsColourOwned(ColourOption option)
    {
        string key = PONCHO_OWNED_PREFIX + option.name;
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    void SetColourOwned(ColourOption option)
    {
        string key = PONCHO_OWNED_PREFIX + option.name;
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
    }

    public void OpenShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
        }
        SetupButtons();
        UpdateCoinDisplay();
    }

    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    void SaveSelectedColour(Color colour)
    {
        string colourString = ColorUtility.ToHtmlStringRGBA(colour);
        PlayerPrefs.SetString(PLAYER_COLOR_KEY, colourString);
        PlayerPrefs.Save();
    }

    void PurchaseColour(int index)
    {
        if (options == null || index < 0 || index >= options.Length) return;
        var opt = options[index];

        bool owned = IsColourOwned(opt);

        if (!owned)
        {
            if (CoinManager.instance == null)
            {
                Debug.LogWarning("CoinManager.instance == null, no target to get coins");
                UpdateCoinDisplay();
                return;
            }

            if (!CoinManager.instance.SpendCoins(opt.price))
            {
                UpdateCoinDisplay();
                return;
            }

            SetColourOwned(opt);
        }

        SaveSelectedColour(opt.colour);

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var controller = player.GetComponent<PlayerController>();
            if (controller != null)
                controller.SetPlayerColour(opt.colour);
        }

        SetupButtons();
        UpdateCoinDisplay();
    }

    void UpdateCoinDisplay()
    {
        if (coinDisplay != null && CoinManager.instance != null)
        {
            coinDisplay.text = CoinManager.instance.coinCount.ToString();
        }
    }
}