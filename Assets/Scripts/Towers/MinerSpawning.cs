using UnityEngine;
using System.Collections.Generic;

public class MinerSpawning : Spawning
{
    [Header("Miner Spawning")]
    public int money;
    public bool startSpawning;
    public void AddStats(
        bool startSpawning,
        GameObject spawnPrefab,
        float spawnRate,
        float spawnSpeed,
        float spawnHealth,
        int money
    )
    {
        this.spawnHealth += spawnHealth;
        this.spawnRate -= spawnRate;
        this.spawnTimer -= spawnRate;
        this.spawnSpeed += spawnSpeed;
        this.money = money;

        if(spawnPrefab != null) {
            this.spawnPrefab = spawnPrefab;
            Spawn();
        }
    }

    protected override void Spawn()
    {
        if(spawnPrefab == null) return;

        GameObject lastWaypoint = waypointObjects[0];

        GameObject spawnedObject = Instantiate(spawnPrefab, lastWaypoint.transform.position, transform.rotation);
        spawnedObject.GetComponent<PathFollower>().SetWaypoints(waypointObjects);
        MinerSpawn minerSpawn = spawnedObject.GetComponent<MinerSpawn>();
        minerSpawn.SetHealth(health: spawnHealth);
        minerSpawn.SetStats(money: money);
        spawnedObject.GetComponent<PathFollower>().SetSpeed(spawnSpeed);
    }
}
