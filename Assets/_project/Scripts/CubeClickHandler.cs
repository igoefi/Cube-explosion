using UnityEngine;

public class CubeClickHandler : MonoBehaviour
{
    [SerializeField] private Explosion _explosion;
    [SerializeField] private Spawner _spawner;
    [SerializeField] private PlayerCameraClicker _clicker;

    private void OnEnable() =>
        _clicker.ClickEvent += CheckCubeOnClick;

    private void OnDisable() =>
        _clicker.ClickEvent -= CheckCubeOnClick;

    private void CheckCubeOnClick(RaycastHit hit)
    {
        if (hit.collider.TryGetComponent(out ExplosibleCube cube) == false)
            return;

        if (Random.value <= cube.ExplodeChanse)
            _spawner.Spawn(cube);
        else
            _explosion.CreateExplosion(cube);

        _spawner.DestroyCube(cube);
    }
}
