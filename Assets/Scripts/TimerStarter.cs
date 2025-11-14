using UnityEngine;
using UnityEngine.InputSystem;

public class TimerStarter : MonoBehaviour
{
    private InputSystem_Actions inputActions;
    private bool started = false;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Player.Move.performed += OnMovePerformed;
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMovePerformed;
        inputActions.Disable();
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        if (started) return;
        Vector2 value = ctx.ReadValue<Vector2>();
        if (value.sqrMagnitude > 0.01f)
        {
            started = true;
            if (Timer.instance != null)
            {
                Timer.instance.StartTimer();
            }
            inputActions.Disable();
        }
    }
}