using UnityEngine;

public class CubeChecker : MonoBehaviour
{
    public delegate void ClickOnCube(ExplosibleCube cube);
    public event ClickOnCube ClickOnCubeEvent;

    [SerializeField] private PlayerCameraClicker _clicker;

    private void Start()
    {
        _clicker.ClickEvent += CheckCubeOnClick;
    }

    private void CheckCubeOnClick(GameObject obj)
    {
        if (obj.TryGetComponent(out ExplosibleCube cube))
            ClickOnCubeEvent.Invoke(cube);
    }
}
