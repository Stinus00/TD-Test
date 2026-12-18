using UnityEngine;
using System.Collections.Generic;

public abstract class Spawning : MonoBehaviour
{
    public GameObject spawnPrefab;
    public float spawnRate = 1f;
    protected float spawnTimer;

    public float spawnHealth = 100f;
    public float spawnSpeed = 1f;

    public List<GameObject> waypointObjects = new List<GameObject>();
    protected Waypoints waypoints;

    protected virtual void Start()
    {
        spawnTimer = spawnRate;
        waypoints = FindAnyObjectByType<Waypoints>();
        if (waypoints != null)
        {
            List<GameObject> tempWaypoints = new List<GameObject>(waypoints.GetWaypoints());
            waypointObjects = ReverseList(tempWaypoints);
        }

        Spawn();
    }

    // Reverses the order of the waypoints so that spawns will follow the path in the correct direction
    protected virtual List<GameObject> ReverseList(List<GameObject> list)
    {
        list.Reverse();
        return list;
    }

    protected virtual void Update()
    {
        if(spawnRate == 0) return; 
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            Spawn();
            spawnTimer = spawnRate;
        }
    }

    public virtual void AddStats(
        GameObject spawnPrefab,
        float spawnRate,
        float spawnSpeed,
        float spawnHealth
    )
    {
        if(spawnPrefab != null) this.spawnPrefab = spawnPrefab;
        this.spawnHealth += spawnHealth;
        this.spawnRate -= spawnRate;
        this.spawnTimer -= spawnRate;
        this.spawnSpeed += spawnSpeed;
    }

    protected virtual void Spawn()
    {
        if(spawnPrefab == null) return;

        GameObject lastWaypoint = waypointObjects[0];

        GameObject spawnedObject = Instantiate(spawnPrefab, lastWaypoint.transform.position, transform.rotation);
        spawnedObject.GetComponent<PathFollower>().SetWaypoints(waypointObjects);
        spawnedObject.GetComponent<SpawnStats>().SetHealth(spawnHealth);
        spawnedObject.GetComponent<PathFollower>().SetSpeed(spawnSpeed);
    }
}
