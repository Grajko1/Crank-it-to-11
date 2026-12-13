using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class LikAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public float range;

    public Transform[] points;
    private Transform centrePoint;

    [SerializeField] private string[] options = { "tomato", "onion", "tzatziki" };
    public int arraySize = 3;
    public string[] result;
    
    public event System.Action OrderChanged;

    void Awake()
    {
        GenerateOrder();
        points = FindAnyObjectByType<SpawnPoints>().points;
        centrePoint = GetCenterPoint();
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void GenerateOrder()
    {
        result = new string[arraySize];

        for (int i = 0; i < result.Length; i++)
            result[i] = options[Random.Range(0, options.Length)];

        Debug.Log("Generated array: " + string.Join(", ", result));
        OrderChanged?.Invoke();
    }

    
    void Update()
    {
        if(agent.remainingDistance <= agent.stoppingDistance)
        {
            Vector3 point;
            if (RandomPoint(centrePoint.position, range, out point))
            {
                Debug.DrawRay(point, Vector3.up, Color.blue, 1.0f);
                agent.SetDestination(point);
            }
        }
    }

    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
        { 
            result = hit.position;
            return true;
        }

        result = Vector3.zero;
        return false;
    }

    public bool ArraysMatch(string[] array1, string[] array2)
    {
        if (array1.Length != array2.Length)
            return false;

        string[] sorted1 = array1.OrderBy(x => x).ToArray();
        string[] sorted2 = array2.OrderBy(x => x).ToArray();

        for (int i = 0; i < sorted1.Length; i++)
        {
            if (sorted1[i] != sorted2[i])
                return false;
        }

        return true;
    }

    Transform GetCenterPoint()
    {
        return points[Random.Range(0, points.Length)];
    }
}