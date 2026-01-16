using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] obstaclePrefab;
    [SerializeField] float spawnInterval = 2f;
    [SerializeField] float minObstacleTimeSpawn = 0.2f;
    [SerializeField] Transform parent;
    [SerializeField] float spawnWidth = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void lowerSpawnTime(float amount)
    {
        spawnInterval -= amount;

        if (spawnInterval <= minObstacleTimeSpawn)
        {
            spawnInterval = minObstacleTimeSpawn;
        }
    }
    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            GameObject prefab = obstaclePrefab[Random.Range(0, obstaclePrefab.Length)];
            Vector3 spawnPosition = new Vector3(Random.Range(-spawnWidth, spawnWidth), transform.position.y, transform.position.z);
            yield return new WaitForSeconds(spawnInterval);
            Instantiate(prefab, transform.position, Random.rotation);
        }
    }
}
