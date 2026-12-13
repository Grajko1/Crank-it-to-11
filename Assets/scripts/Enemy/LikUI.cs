using UnityEngine;

public class LikUI : MonoBehaviour
{
    public LikAI lik;
    public Transform container;
    public GameObject tomato;
    public GameObject onion;
    public GameObject tzatziki;

    private void OnEnable()
    {
        lik.OrderChanged += Refresh;
        Refresh();
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDisable()
    {
        lik.OrderChanged -= Refresh;
    }

    private void Refresh()
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);

        if (lik.result == null) return;

        foreach (string ingredient in lik.result)
        {
            GameObject prefab = GetPrefab(ingredient);
            if (prefab != null)
                Instantiate(prefab, container);
        }
    }

    private GameObject GetPrefab(string ingredientName)
    {
        switch (ingredientName)
        {
            case "tomato": return tomato;
            case "onion": return onion;
            case "tzatziki": return tzatziki;
            default: return null;
        }
    }
}