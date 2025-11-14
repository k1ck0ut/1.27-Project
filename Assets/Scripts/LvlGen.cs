using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    private const float PLAYER_DISTANCE_SPAWN_LEVEL_PART = 200f;

    [SerializeField] private Transform levelPartStart;
    [SerializeField] private Transform[] levelPartPrefabs;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject chestPrefab;

    [Header("Time station spawning")]
    [SerializeField] private GameObject timeStationPrefab;
    [SerializeField, Range(0f, 1f)] private float timeStationSpawnChance = 0.2f;

    private Vector3 lastEndPosition;

    private void Awake()
    {
        lastEndPosition = levelPartStart.Find("EndPosition").position;

        int initialParts = 7;
        for (int i = 0; i < initialParts; i++)
        {
            SpawnLevelPart();
        }
    }

    private void Update()
    {
        if (Vector3.Distance(player.position, lastEndPosition) < PLAYER_DISTANCE_SPAWN_LEVEL_PART)
        {
            SpawnLevelPart();
        }
    }

    private void SpawnLevelPart()
    {
        Transform randomPart = levelPartPrefabs[Random.Range(0, levelPartPrefabs.Length)];
        Transform newPart = Instantiate(randomPart, lastEndPosition, Quaternion.identity);
        lastEndPosition = newPart.Find("EndPosition").position;

        foreach (Transform child in newPart)
        {
            if (child.CompareTag("EnemySpawn"))
            {
                if (Random.value < 0.6f)
                {
                    Instantiate(enemyPrefab, child.position, Quaternion.identity);
                }
            }

            if (child.CompareTag("ChestSpawn"))
            {
                if (Random.value < 0.3f)
                {
                    Instantiate(chestPrefab, child.position, Quaternion.identity);
                }
            }

            if (child.CompareTag("TimeStationSpawn"))
            {
                if (timeStationPrefab == null)
                {
                    timeStationPrefab = Resources.Load<GameObject>("TimeStation");
                }

                if (timeStationPrefab != null && Random.value < timeStationSpawnChance)
                {
                    Instantiate(timeStationPrefab, child.position, Quaternion.identity);
                }
            }
        }
    }
}
