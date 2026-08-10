using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private CubeClickHandler _checker;
    [SerializeField] private int MinSpawnCount = 2;
    [SerializeField] private int MaxSpawnCount = 6;

    public void Spawn(ExplosibleCube cube)
    {
        int count = Random.Range(MinSpawnCount, MaxSpawnCount);

        for (int i = 0; i < count; i++)
        {
            ExplosibleCube child = Instantiate(cube, cube.transform);
            child.SetParametrsFromParent();
        }

        Destroy(cube.gameObject);
        Physics.SyncTransforms();
    }

    public void DestroyCube(ExplosibleCube cube) =>
        Destroy(cube.gameObject);
}
