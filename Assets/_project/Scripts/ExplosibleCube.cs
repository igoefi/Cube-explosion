using UnityEngine;

public class ExplosibleCube : MonoBehaviour
{
    public float ExplodeChanse { get; private set; } = 1;

    public void SetParametrs()
    {
        if (transform.parent != null)
        {
            transform.localScale = transform.parent.localScale / 2;
            transform.localPosition = Vector3.zero;
            ExplodeChanse = transform.parent.GetComponent<ExplosibleCube>().ExplodeChanse / 2;
            transform.parent = transform.parent.parent;
        }

        GetComponent<MeshRenderer>().material.color = new Color(Random.value, Random.value, Random.value);
    }
}
