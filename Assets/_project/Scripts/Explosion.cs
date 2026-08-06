using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private Spawner _spawner;
    [SerializeField] private float _explosiveForce = 200;
    [SerializeField] private float _explosiveRadius = 5;

    private void Start() =>
        _spawner.OnlyDestroyCubeEvent.AddListener(CreateExplosion);

    private void CreateExplosion(ExplosibleCube cube)
    {
        var position = cube.transform.position;
        var casts = Physics.SphereCastAll(position, _explosiveRadius, Vector3.one);
        var forseCoef = 1 - cube.transform.localScale.x;

        foreach (var cast in casts)
        {
            var distance = Vector3.Distance(cast.transform.position, position);
            var force = (1 - distance / _explosiveRadius) * _explosiveForce * forseCoef;
            var direction = (cast.transform.position - position).normalized * force;

            if (cast.rigidbody != null)
                cast.rigidbody.AddForce(direction, ForceMode.Impulse);
        }
    }
}
