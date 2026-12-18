using System;
using System.Data.SqlTypes;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class GoldMineSpawnerUpgrade : Upgrade
{
    [Header("Spawning Stats")]
    [SerializeField]
    bool startSpawning = false;
    [SerializeField]
    GameObject spawnPrefab;
    [SerializeField]
    float spawnRate = 0f;
    [SerializeField]
    float spawnHealth = 0;
    [SerializeField]
    float spawnSpeed = 0f;
    [SerializeField]
    int spawnEarning = 0;
    public override void ApplyUpgrade()
    {
        MinerSpawning minerSpawning = spawning as MinerSpawning;
        minerSpawning.AddStats(
            startSpawning: startSpawning,
            spawnHealth: spawnHealth,
            spawnRate: spawnRate,
            spawnSpeed: spawnSpeed,
            spawnPrefab: spawnPrefab,
            money: spawnEarning
        );
    }
}
