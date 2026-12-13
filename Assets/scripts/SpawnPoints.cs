using System.Collections;
using UnityEngine;

public class SpawnPoints : MonoBehaviour
{
    public Transform[] points;
    public GameObject[] enemy;
    public GameObject lik;
    public float likSpawnInterval;

    public float firstSpawnDelay = 5f;
    public float startSpawnInterval = 40f;
    public float minSpawnInterval = 15f;
    public float timeToMaxDifficulty = 600f;

    public int minEnemies = 1;
    public int maxEnemies = 2;

    float Difficulty => Mathf.Clamp01(Time.timeSinceLevelLoad / timeToMaxDifficulty);

    void Start()
    {
        StartCoroutine(SpawnEnemy());
        StartCoroutine(SpawnLik());
    }

    IEnumerator SpawnEnemy()
    {
        yield return new WaitForSeconds(firstSpawnDelay);

        while (true)
        {
            SpawnWave();
            float interval = Mathf.Lerp(startSpawnInterval, minSpawnInterval, Difficulty);
            yield return new WaitForSeconds(interval);
        }
    }

    void SpawnWave()
    {
        int amount = Random.Range(minEnemies, maxEnemies + 1);

        for (int i = 0; i < amount; i++)
        {
            Instantiate(GetRandomEnemy(), GetRandomPosition(), Quaternion.identity);
        }
    }

    IEnumerator SpawnLik()
    {
        yield return new WaitForSeconds(likSpawnInterval);
        Instantiate(lik, GetRandomPosition(), Quaternion.identity);
    }

    GameObject GetRandomEnemy() => enemy[Random.Range(0, enemy.Length)];
    Vector3 GetRandomPosition() => points[Random.Range(0, points.Length)].position;
}