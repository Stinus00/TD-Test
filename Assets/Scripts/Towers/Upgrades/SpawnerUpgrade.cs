using System;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class SpawnerUpgrade : Upgrade
{
    [Header("Spawning Stats")]
    [SerializeField]
    GameObject spawnPrefab;
    [SerializeField]
    float spawnRate = 0f;
    [SerializeField]
    float spawnHealth = 0;
    [SerializeField]
    float spawnSpeed = 0f;
    public override void ApplyUpgrade()
    {
        spawning.AddStats(
            spawnHealth: spawnHealth,
            spawnRate: spawnRate,
            spawnSpeed: spawnSpeed,
            spawnPrefab: spawnPrefab
        );
    }
}
