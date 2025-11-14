using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class TutorialPanelController : MonoBehaviour
{
    public CanvasGroup movePanel;
    public CanvasGroup jumpPanel;
    public CanvasGroup dashPanel;
    public CanvasGroup interactPanel;
    public CanvasGroup attackPanel;
    public float fadeDuration = 1f;
    public float delayBeforeFade = 2f;

    private InputSystem_Actions inputActions;

    private bool moved = false;
    private bool jumped = false;
    private bool dashed = false;
    private bool interacted = false;
    private bool attacked = false;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Enable();
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    void Start()
    {
        SetAlpha(movePanel, 1f);
        SetAlpha(jumpPanel, 1f);
        SetAlpha(dashPanel, 1f);
        SetAlpha(interactPanel, 1f);
        SetAlpha(attackPanel, 1f);
    }

    void Update()
    {
        Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();

        if (!moved && Mathf.Abs(moveInput.x) > 0.1f)
        {
            moved = true;
            StartCoroutine(FadeOutPanel(movePanel));
        }

        if (!jumped && inputActions.Player.Jump.triggered)
        {
            jumped = true;
            StartCoroutine(FadeOutPanel(jumpPanel));
        }

        if (!dashed && inputActions.Player.Dash.triggered)
        {
            dashed = true;
            StartCoroutine(FadeOutPanel(dashPanel));
        }

        if (!interacted && inputActions.Player.Interact.triggered)
        {
            interacted = true;
            StartCoroutine(FadeOutPanel(interactPanel));
        }

        if (!attacked && inputActions.Player.Attack.triggered)
        {
            attacked = true;
            StartCoroutine(FadeOutPanel(attackPanel));
        }
    }

    IEnumerator FadeOutPanel(CanvasGroup panel)
    {
        yield return new WaitForSeconds(delayBeforeFade);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            panel.alpha = alpha;
            yield return null;
        }

        panel.gameObject.SetActive(false);
    }

    void SetAlpha(CanvasGroup group, float value)
    {
        if (group != null)
        {
            group.alpha = value;
            group.gameObject.SetActive(true);
        }
    }
}
