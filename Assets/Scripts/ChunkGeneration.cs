using System.Collections.Generic;
using UnityEngine;

public class ChunkGeneration : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Cinemachine cameraController; // Ensure this is assigned in the Inspector
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] GameObject CheckchunkPrefab;
    [SerializeField] Transform chunkParent;
    [SerializeField] ScoreSystem scoreSystem;

    [Header("Settings")]
    [SerializeField] int startChunkNumber = 12;
    [SerializeField] int CheckChunkNumber = 8;
    [Tooltip("Length of each chunk along the Z-axis. Do not change unless prefab size reflects.")]
    [SerializeField] float chunkLength = 10f;
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float minMoveSpeed = 2f;
    [SerializeField] float maxMoveSpeed = 20f;
    [SerializeField] float minGravityz = -10f;
    [SerializeField] float maxGravityz = -2f;

    List<GameObject> chunks = new List<GameObject>();
    int spawnedChunkNumber = 0;

    void Start()
    {
        SpawnStartTiles();
    }

    void Update()
    {
        MoveChunks();
    }

    public void changeMoveSpeed(float speedAmount)
    {
        float newMoveSpeed = moveSpeed + speedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);

        if (newMoveSpeed != moveSpeed)
        {
            moveSpeed = newMoveSpeed;

            float newGravityz = Physics.gravity.z - speedAmount;
            newGravityz = Mathf.Clamp(newGravityz, minGravityz, maxGravityz);

            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, Physics.gravity.z - speedAmount);
            cameraController.ChangeCameraFOV(speedAmount);
        }

    }

    private void SpawnStartTiles()
    {
        for (int i = 0; i < startChunkNumber; i++)
        {
            SpawnTile();
        }
    }

    private void SpawnTile()
    {
        float spawnZPos = CaclSpawnPos();

        Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnZPos);
        GameObject chunkSpawned = ChooseChunk();

        GameObject newChunkGO = Instantiate(chunkSpawned, chunkSpawnPos, Quaternion.identity, chunkParent);

        chunks.Add(newChunkGO);
        Tile newChunk = newChunkGO.GetComponent<Tile>();
        newChunk.init(this, scoreSystem);

        spawnedChunkNumber++;
    }

    private GameObject ChooseChunk()
    {
        GameObject chunkSpawned;

        if (spawnedChunkNumber % CheckChunkNumber == 0)
        {
            chunkSpawned = CheckchunkPrefab;
        }
        else
        {
            chunkSpawned = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
        }

        return chunkSpawned;
    }

    private float CaclSpawnPos()
    {
        float spawnZPos;

        if (chunks.Count == 0)
        {
            spawnZPos = transform.position.z;
        }
        else
        {
            spawnZPos = chunks[chunks.Count - 1].transform.position.z + chunkLength;
        }

        return spawnZPos;
    }

    private void MoveChunks()
    {
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            chunks[i].transform.Translate(-transform.forward * moveSpeed * Time.deltaTime);

            if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                chunks.Remove(chunk);
                Destroy(chunk);
                SpawnTile();
            }
        }
    }
}
