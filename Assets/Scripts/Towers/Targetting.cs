using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Targetting : MonoBehaviour
{
    private float range = 5.0f;

    public GameObject targettingEnemy = null;
    private EnemySpawner enemySpawner;

    private int furthestWaypointsLeftCount = 0;
    private float furthestDistanceToNextWaypoint = 0.0f;

    public void SetRange(
        float range
    )
    {
        this.range = range;
        this.transform.GetChild(0).GetComponent<ShowTargetRadius>().UpdateRadius(this.range);
    }

    // Update is called once per frame
    void Update()
    {
        targettingEnemy = FindFurthestEnemy();
        if (targettingEnemy != null)
        {
            Vector3 dir = targettingEnemy.transform.position - transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
        }
    }

    private GameObject[] GetEnemiesInRange()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, range);

        GameObject[] enemiesInRange = new GameObject[hitColliders.Length];
        foreach (Collider2D hitCollider in hitColliders)        {
            if (hitCollider.CompareTag("Enemy"))
            {
                enemiesInRange[System.Array.IndexOf(hitColliders, hitCollider)] = hitCollider.gameObject;
            }
        }

        return enemiesInRange;
    }

    private GameObject FindFurthestEnemy()
    {
        GameObject[] enemies = GetEnemiesInRange();
        GameObject furthest = null;
        furthestWaypointsLeftCount = int.MaxValue;
        furthestDistanceToNextWaypoint = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;
            PathFollower pathFollower = enemy.GetComponent<PathFollower>();
            if (pathFollower != null)
            {
                int waypointsLeftCount = pathFollower.waypointsLeft.Count;
                float distanceToNextWaypoint = Vector2.Distance(enemy.transform.position, pathFollower.nextWaypoint.transform.position);

                if (waypointsLeftCount < furthestWaypointsLeftCount ||
                    (waypointsLeftCount == furthestWaypointsLeftCount && distanceToNextWaypoint < furthestDistanceToNextWaypoint))
                {
                    furthest = enemy;
                    furthestWaypointsLeftCount = waypointsLeftCount;
                    furthestDistanceToNextWaypoint = distanceToNextWaypoint;
                }
            }
        }
        return furthest;
    }
}
