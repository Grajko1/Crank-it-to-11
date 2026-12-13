using System.Collections;
using UnityEngine;

public enum Type {tomato, tzatziki, onion};
public class EnemyType : MonoBehaviour 
{
    public Type currentType;
    EnemyHealth health;
    
    void Start()
    {
        health = GetComponent<EnemyHealth>();
    }
    void Update()
    {
        switch (currentType)
        {
            case Type.tomato:
                if(health.IsDead == true)
                {
                    EnemyManager.Instance.tomatoKilled++;
                }
                break; 
            case Type.onion:
                if(health.IsDead == true)
                {
                    EnemyManager.Instance.tomatoKilled++;
                }
                break; 
            case Type.tzatziki:
                if(health.IsDead == true)
                {
                    EnemyManager.Instance.tomatoKilled++;
                }
                break; 
        }
    }
}