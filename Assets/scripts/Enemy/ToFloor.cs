using UnityEngine;

public class ToFloor : MonoBehaviour
{
    public float snapDistance = 500f;
    public LayerMask groundMask;

    void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Physics.SyncTransforms();
        Bounds b = col.bounds;

        if (!Physics.Raycast(b.center, Vector3.down, out RaycastHit hit, snapDistance, groundMask, QueryTriggerInteraction.Ignore))
            return;

        Vector3 bottom = new Vector3(b.center.x, b.min.y, b.center.z);
        Vector3 localBottom = transform.InverseTransformPoint(bottom);

        transform.position += hit.point - transform.TransformPoint(localBottom);
    }
}