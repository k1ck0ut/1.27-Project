using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject escapeMenu;
    public Button resumeButton;
    public Button restartButton;
    public Button mainMenuButton;

    private InputSystem_Actions inputActions;
    private bool isMenuOpen = false;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Pause.performed += OnPausePressed;
    }

    void OnDisable()
    {
        inputActions.Player.Pause.performed -= OnPausePressed;
        inputActions.Disable();
    }

    void Start()
    {
        escapeMenu.SetActive(false);

        resumeButton.onClick.AddListener(ResumeGame);
        restartButton.onClick.AddListener(RestartLevel);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        if (isMenuOpen)
            ResumeGame();
        else
            OpenMenu();
    }

    void OpenMenu()
    {
        isMenuOpen = true;
        escapeMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isMenuOpen = false;
        escapeMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
