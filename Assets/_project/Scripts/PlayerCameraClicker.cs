using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraClicker : MonoBehaviour
{
    public delegate void ClickOnObject(GameObject gameObject);
    public event ClickOnObject ClickEvent;
    private InputSystem_Actions _inputs;

    private void Awake()
    {
        _inputs = new InputSystem_Actions();
        _inputs.Enable();
    }

    private void OnEnable()
    {
        _inputs.UI.Click.performed += Click;
    }

    private void Click(InputAction.CallbackContext _)
    {
        if (_inputs.UI.Click.IsPressed() == false)
            return;

        Ray ray = Camera.main.ScreenPointToRay(_inputs.UI.Point.ReadValue<Vector2>());

        if (Physics.Raycast(ray, out RaycastHit hit))
            ClickEvent.Invoke(hit.collider.gameObject);
    }

    private void OnDisable()
    {
        _inputs.UI.Click.performed -= Click;
    }
}
