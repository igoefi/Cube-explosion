using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ExplosibleCube : MonoBehaviour
{
    [SerializeField] private float _scaleCoef = 1.2f;
    [SerializeField] private float _explodeChanceCoef = 1.2f;

    public float ExplodeChanse { get; private set; } = 1;

    public void SetParametrsFromParent()
    {
        if (transform.parent != null)
        {
            transform.localScale = transform.parent.localScale / _scaleCoef;
            transform.localPosition = Vector3.zero;

            if (transform.parent.TryGetComponent(out ExplosibleCube cube) == true)
                ExplodeChanse = cube.ExplodeChanse / _explodeChanceCoef;

            transform.parent = transform.parent.parent;
        }

        GetComponent<MeshRenderer>().material.color = new Color(Random.value, Random.value, Random.value);
    }
}
