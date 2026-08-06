using UnityEngine;
using UnityEngine.Events;

public class CubeChecker : MonoBehaviour
{
    public UnityEvent<ExplosibleCube> ClickOnCubeEvent = new();
    [SerializeField] private PlayerCameraClicker _clicker;

    private void Start()
    {
        _clicker.ClickEvent.AddListener(CheckCubeOnClick);
    }

    private void CheckCubeOnClick(GameObject obj)
    {
        if (obj.TryGetComponent(out ExplosibleCube cube))
            ClickOnCubeEvent.Invoke(cube);
    }
}
