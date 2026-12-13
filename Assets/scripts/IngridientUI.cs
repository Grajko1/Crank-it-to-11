using UnityEngine;

public class IngridientUI : MonoBehaviour
{
    public GyroIngridient ingridient;
    public Transform container;
    public GameObject tomato;
    public GameObject onion;
    public GameObject tzatziki;

    private void OnEnable()
    {
        ingridient.ingridientChanged += Refresh;
        Refresh(ingridient.currentIngridientAmount);
    }

    private void OnDisable()
    {
        ingridient.ingridientChanged -= Refresh;
    }

    private void Refresh(int amount)
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);

        for (int i = 0; i < amount; i++)
        {
            GameObject prefab = GetPrefab(ingridient.gyroIngridients[i]);
            if (prefab != null)
                Instantiate(prefab, container);
        }
    }

    private GameObject GetPrefab(string ingridientName)
    {
        switch (ingridientName)
        {
            case "tomato": return tomato;
            case "onion": return onion;
            case "tzatziki": return tzatziki;
            default: return null;
        }
    }
}