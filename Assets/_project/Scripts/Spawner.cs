using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private CubeChecker _checker;
    [SerializeField] private int MinSpawnCount = 2;
    [SerializeField] private int MaxSpawnCount = 6;

    public delegate void OnlyDestroyCube(ExplosibleCube cube);
    public event OnlyDestroyCube OnlyDestroyCubeEvent;

    private void OnEnable()
    {
        _checker.ClickOnCubeEvent += Spawn;
    }

    private void OnDisable()
    {
        _checker.ClickOnCubeEvent -= Spawn;
    }

    public void Spawn(ExplosibleCube cube)
    {
        if (Random.value <= cube.ExplodeChanse)
        {
            int count = Random.Range(MinSpawnCount, MaxSpawnCount);

            for (int i = 0; i < count; i++)
            {
                ExplosibleCube child = Instantiate(cube, cube.transform);
                child.SetParametrsFromParent();
            }
        }
        else
        {
            OnlyDestroyCubeEvent.Invoke(cube);
        }

        Destroy(cube.gameObject);
        Physics.SyncTransforms();
    }
}
