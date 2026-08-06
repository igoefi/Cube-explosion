using UnityEngine;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{
    [SerializeField] private CubeChecker _checker;
    [SerializeField] private int MinSpawnCount = 2;
    [SerializeField] private int MaxSpawnCount = 6;

    public UnityEvent<ExplosibleCube> OnlyDestroyCubeEvent = new();

    private void Start()
    {
        _checker.ClickOnCubeEvent.AddListener(Spawn);
    }

    public void Spawn(ExplosibleCube cube)
    {
        if (Random.value <= cube.ExplodeChanse)
        {
            var count = Random.Range(MinSpawnCount, MaxSpawnCount);

            for (int i = 0; i < count; i++)
            {
                var child = Instantiate(cube, cube.transform);
                child.SetParametrs();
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
