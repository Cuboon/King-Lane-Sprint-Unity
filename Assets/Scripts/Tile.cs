using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] GameObject fence;
    [SerializeField] GameObject apple;
    [SerializeField] GameObject coin;

    [SerializeField] float appleSpawnChance = 0.5f;
    [SerializeField] float coinSpawnChance = 0.5f;
    [SerializeField] float fenceSpawnChance = 0.7f;
    [SerializeField] float coinSpacing = 2f;

    [SerializeField] float[] lanes = {-2.5f, 0f, 2.5f};
    [SerializeField] float[] coinLanes = { -2.5f, 0f, 2.5f };

    ChunkGeneration levelGen;
    ScoreSystem scoreSystem;

    List<int> usedLanes = new List<int>() { 0, 1, 2 };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnFence();
        spawnApple();
        spawnCoins();
    }

    // Update is called once per frame
   public void init(ChunkGeneration levelGen, ScoreSystem scoreSystem)
    {
        this.levelGen = levelGen;
        this.scoreSystem = scoreSystem;
    }

    void spawnFence()
    {
        int fencesSpawned = Random.Range(0, lanes.Length);

        if (Random.value > fenceSpawnChance) return;

        for ( int i = 0; i < fencesSpawned; i++)
        {
            if (usedLanes.Count <= 0)
            {
                break;
            }
            int randLane = ChooseLane();

            Vector3 spawnPos = new Vector3(lanes[randLane], transform.position.y, transform.position.z);
            Instantiate(fence, spawnPos, Quaternion.identity, transform);
        }

    }
    void spawnApple()
    {
        if (Random.value > appleSpawnChance || usedLanes.Count <= 0)
        {
            return;
        }

        int randLane = ChooseLane();

        // Check if a fence already exists in the chosen lane
        foreach (Transform child in transform)
        {
            if (child.CompareTag("Fence") && Mathf.Approximately(child.position.x, lanes[randLane]))
            {
                return; // Skip spawning apple if a fence is in the same lane
            }
        }

        Vector3 spawnPos = new Vector3(coinLanes[randLane], transform.position.y, transform.position.z);
        Apple newApple = Instantiate(apple, spawnPos, Quaternion.identity, transform).GetComponent<Apple>();
        newApple.init(levelGen);
    }

    void spawnCoins()
    {
        if (Random.value > coinSpawnChance || usedLanes.Count <= 0)
        {
            return;
        }

        int randLane = ChooseLane();

        // Check if a fence already exists in the chosen lane
        foreach (Transform child in transform)
        {
            if (child.CompareTag("Fence") && Mathf.Approximately(child.position.x, lanes[randLane]))
            {
                return; // Skip spawning coins if a fence is in the same lane
            }
        }

        int maxCoinSpawn = 6;
        int coinsSpawned = Random.Range(1, maxCoinSpawn);

        float topTileZPos = transform.position.z + (coinSpacing * 2f);

        for (int i = 0; i < coinsSpawned; i++)
        {
            float spawnPosZ = topTileZPos - (i * coinSpacing);
            Vector3 spawnPos = new Vector3(coinLanes[randLane], transform.position.y, spawnPosZ);
            Coin newCoin = Instantiate(coin, spawnPos, Quaternion.identity, transform).GetComponent<Coin>();
            newCoin.init(FindFirstObjectByType<ScoreSystem>()); // Ensure ScoreSystem is passed to the coin
        }
    }

    int ChooseLane()
    {
        int randLane = Random.Range(0, usedLanes.Count);
        int selectedLane = usedLanes[randLane];
        usedLanes.RemoveAt(randLane);
        return randLane;
    }


}
