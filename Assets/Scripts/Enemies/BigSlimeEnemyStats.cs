using System;
using UnityEngine;

public class BigSlimeEnemyStats : EnemyStats
{
    [SerializeField]
    private GameObject child;
    private PathFollower pathFollower;

    private void Awake()
    {
        pathFollower = GetComponent<PathFollower>();
    }

    protected override void OnDestroy()
    {
        EnemySpawner spawner = FindAnyObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.EnemyCreated();
            int radius = 1;

            Vector3 spawnPos = transform.position + UnityEngine.Random.insideUnitSphere * radius;
            GameObject newChild = Instantiate(child, spawnPos, transform.rotation);
            newChild.GetComponent<PathFollower>().SetWaypoints(pathFollower.GetWaypoints());
            
            spawnPos = transform.position + UnityEngine.Random.insideUnitSphere * radius;
            GameObject newChild2 = Instantiate(child, spawnPos, transform.rotation);
            newChild2.GetComponent<PathFollower>().SetWaypoints(pathFollower.GetWaypoints());
        }
        
        PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();
        if (playerStats != null && reachedEnd == false)
        {
            playerStats.AddMoney(moneyValue);
        }
    }
}
