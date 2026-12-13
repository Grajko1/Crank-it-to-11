using System;
using UnityEngine;

public class GyroIngridient : MonoBehaviour
{
    public string[] gyroIngridients;
    public string lastIngridient;
    private int arraySize = 3;
    public int currentIngridientAmount = 0;

    public event Action<int> ingridientChanged;

    void Start()
    {
        gyroIngridients = new string[arraySize];
        EnemyManager.Instance.OnEnemyKilled += AddIngridient;
    }

    void OnDestroy()
    {
        if (EnemyManager.Instance != null)
            EnemyManager.Instance.OnEnemyKilled -= AddIngridient;
    }

    void AddIngridient(string ingridient)
    {
        if (currentIngridientAmount >= gyroIngridients.Length) return;

        gyroIngridients[currentIngridientAmount] = ingridient;
        lastIngridient = ingridient;
        currentIngridientAmount++;
        Debug.Log("Added: " + ingridient);

        ingridientChanged?.Invoke(currentIngridientAmount);
    }

    public void Clear()
    {
        System.Array.Clear(gyroIngridients, 0, gyroIngridients.Length);
        currentIngridientAmount = 0;
        ingridientChanged?.Invoke(currentIngridientAmount);
    }
}