using UnityEngine;

public class JustInCase : MonoBehaviour 
{
    public Transform relocatePoint;
    void OnTriggerEnter(Collider other)
    {
        Relocate(other);
    }

    public void Relocate(Collider other)
    {
        other.transform.position = relocatePoint.position;
    }
}