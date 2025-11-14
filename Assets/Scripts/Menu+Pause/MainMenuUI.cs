using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    public ShopUI shopUI;
    public TextMeshProUGUI coinDisplay;
    public GameObject buttonsGroup;

    public void PlayGame()
    {
        SceneManager.LoadScene("Game2");
    }

    public void QuitGame()
    {
        Debug.Log("Okay... Bye then..");
        Application.Quit();
    }

    void Start()
    {
        if (coinDisplay != null && CoinManager.instance != null)
        {
            coinDisplay.text = CoinManager.instance.coinCount.ToString();
        }
    }

    public void OpenShop()
    {
        if (buttonsGroup != null)
        {
            buttonsGroup.SetActive(false);
        }

        if (shopUI != null)
        {
            shopUI.OpenShop();
        }
    }

    public void CloseShop()
    {
        if (shopUI != null)
        {
            shopUI.CloseShop();
        }

        if (buttonsGroup != null)
        {
            buttonsGroup.SetActive(true);
        }

        if (coinDisplay != null && CoinManager.instance != null)
        {
            coinDisplay.text = CoinManager.instance.coinCount.ToString();
        }
    }
}
