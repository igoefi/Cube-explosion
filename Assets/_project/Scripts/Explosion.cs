using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private CubeChecker _checker;
    [SerializeField] private float ExplosiveForce = 200;
    [SerializeField] private float ExplosiveRadius = 5;

    private void Start()
    {
        _checker.ClickOnCubeEvent.AddListener(CreateExplosion);
    }

    private void CreateExplosion(ExplosibleCube cube) =>
        cube.GetComponent<Rigidbody>().AddExplosionForce(ExplosiveForce, transform.position, ExplosiveRadius);
}
