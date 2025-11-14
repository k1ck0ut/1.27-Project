using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    public PlayerController playerController;
    public TextMeshProUGUI healthText;
    public Slider healthSlider;

    private void Awake()
    {
        if (playerController == null)
            playerController = Object.FindFirstObjectByType<PlayerController>();
    }

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        int current = playerController.GetCurrentHealth();
        int max = playerController.GetMaxHealth();

        if (healthText != null)
            healthText.text = $"{current}/{max}";

        if (healthSlider != null)
        {
            healthSlider.maxValue = max;
            healthSlider.value = current;
        }
    }
}
