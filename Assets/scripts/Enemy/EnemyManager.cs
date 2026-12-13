using System;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;
    public int tomatoKilled;
    public int onionKilled;
    public int tzatzikiKilled;

    public event Action<string> OnEnemyKilled;

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterKill(string enemyType)
    {
        switch (enemyType)
        {
            case "tomato": tomatoKilled++; break;
            case "onion": onionKilled++; break;
            case "tzatziki": tzatzikiKilled++; break;
        }

        OnEnemyKilled?.Invoke(enemyType);
    }
}