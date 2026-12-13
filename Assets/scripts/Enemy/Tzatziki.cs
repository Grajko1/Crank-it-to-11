using UnityEngine;

public class Tzatziki : MonoBehaviour 
{
    public GameObject jumpPad;

    private EnemyHealth health;

    void Start()
    {
        health = GetComponent<EnemyHealth>();
    }

    void Update()
    {
        if(health.IsDead == true)
        {
            SpawnPad();
        }
    } 

    private void SpawnPad()
    {
        Instantiate(jumpPad, this.transform.position, Quaternion.identity);
        
        Destroy(this.gameObject);
    }
}