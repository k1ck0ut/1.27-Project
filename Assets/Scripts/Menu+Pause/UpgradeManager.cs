using UnityEngine;
using TMPro;

public class StatUpgradeShop : MonoBehaviour
{
    public TextMeshProUGUI damagePriceText;
    public TextMeshProUGUI healthPriceText;

    public int damagePriceStage1 = 1000;
    public int damagePriceStage2 = 10000;
    public int healthStartPrice = 10;

    const string DamageLevelKey = "DamageLevel";
    const string HealthLevelKey = "HealthLevel";
    const string HealthPriceKey = "HealthPrice";

    int damageLevel;
    int healthLevel;
    int healthPrice;

    void Start()
    {
        damageLevel = PlayerPrefs.GetInt(DamageLevelKey, 0);
        healthLevel = PlayerPrefs.GetInt(HealthLevelKey, 0);
        healthPrice = PlayerPrefs.GetInt(HealthPriceKey, healthStartPrice);

        UpdateUI();
        ApplyToPlayerIfExists();
    }

    void UpdateUI()
    {
        if (damagePriceText != null)
        {
            if (damageLevel == 0)
                damagePriceText.text = damagePriceStage1.ToString();
            else if (damageLevel == 1)
                damagePriceText.text = damagePriceStage2.ToString();
            else
                damagePriceText.text = "-";
        }

        if (healthPriceText != null)
        {
            healthPriceText.text = healthPrice.ToString();
        }
    }

    void ApplyToPlayerIfExists()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) return;

        var controller = playerObj.GetComponent<PlayerController>();
        if (controller == null) return;

        controller.ApplyPersistentUpgrades();
    }

    public void UpgradeDamage()
    {
        if (CoinManager.instance == null)
            return;

        if (damageLevel == 0)
        {
            if (CoinManager.instance.SpendCoins(damagePriceStage1))
            {
                damageLevel = 1;
                PlayerPrefs.SetInt(DamageLevelKey, damageLevel);
                PlayerPrefs.Save();
                ApplyToPlayerIfExists();
                UpdateUI();
            }
        }
        else if (damageLevel == 1)
        {
            if (CoinManager.instance.SpendCoins(damagePriceStage2))
            {
                damageLevel = 2;
                PlayerPrefs.SetInt(DamageLevelKey, damageLevel);
                PlayerPrefs.Save();
                ApplyToPlayerIfExists();
                UpdateUI();
            }
        }
    }

    public void UpgradeHealth()
    {
        if (CoinManager.instance == null)
            return;

        if (!CoinManager.instance.SpendCoins(healthPrice))
            return;

        healthLevel = PlayerPrefs.GetInt(HealthLevelKey, 0) + 1;
        PlayerPrefs.SetInt(HealthLevelKey, healthLevel);

        if (healthPrice < 100)
            healthPrice += 10;
        else
            healthPrice += 50;

        PlayerPrefs.SetInt(HealthPriceKey, healthPrice);
        PlayerPrefs.Save();

        ApplyToPlayerIfExists();
        UpdateUI();
    }
}
