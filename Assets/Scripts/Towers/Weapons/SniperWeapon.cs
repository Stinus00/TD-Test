using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SniperWeapon : Weapon
{
    [Header("Sniper Weapon")]
    [SerializeField]
    private bool isRicochet;
    [SerializeField]
    private int ricochetRange = 1;
    [SerializeField]
    private int ricochetAmount = 0;
    private GameObject lastRicochetTarget;
    List<GameObject> enemiesTargetted;
    [SerializeField]
    ParticleSystem particle;

    protected override void Shoot()
    {
        targetting.targettingEnemy.GetComponent<EnemyStats>().TakeDamage(bulletDamage);
        Transform transformEnemy = targetting.targettingEnemy.transform;
        Vector3 enemyPosition = new Vector3(transformEnemy.position.x, transformEnemy.position.y, -10);
        Quaternion rotation = Quaternion.Euler(-90, 0, 0);
        Instantiate(particle, enemyPosition, rotation);
        if(isRicochet)
        {
            enemiesTargetted = new()
            {
                targetting.targettingEnemy
            };
            lastRicochetTarget = targetting.targettingEnemy;
            StartCoroutine(StartRicochet());
        }
        shootTimer = shootInterval;
    }

    public void SetRicochet(
        bool isRicochet,
        int ricochetAmount
    )
    {
        this.isRicochet = isRicochet;
        this.ricochetAmount = ricochetAmount;
    }

    private IEnumerator StartRicochet()
    {
        for(int i = 0; i < ricochetAmount; i++)
        {
            GameObject enemy = FindNextEnemy();
            lastRicochetTarget = enemy;
            yield return new WaitForSeconds(0.1f);
            if(enemy == null) break;
            enemy.GetComponent<EnemyStats>().TakeDamage(bulletDamage);
            enemiesTargetted.Add(enemy);
            Transform enemyTransform = enemy.transform;
            Vector3 enemyPosition = new Vector3(enemyTransform.position.x, enemyTransform.position.y, -10);
            Quaternion rotation = Quaternion.Euler(-90, 0, 0);
            Instantiate(particle, enemyPosition, rotation);
        }
    }

    private GameObject FindNextEnemy()
    {
        GameObject[] enemies = GetEnemiesInRange();
        GameObject furthest = null;
        int furthestWaypointsLeftCount = int.MaxValue;
        float furthestDistanceToNextWaypoint = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            var match = enemiesTargetted
                .Contains(enemy);
            if (match) continue;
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

    private GameObject[] GetEnemiesInRange()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(lastRicochetTarget.transform.position, ricochetRange);

        GameObject[] enemiesInRange = new GameObject[hitColliders.Length];
        foreach (Collider2D hitCollider in hitColliders)        {
            if (hitCollider.CompareTag("Enemy"))
            {
                enemiesInRange[System.Array.IndexOf(hitColliders, hitCollider)] = hitCollider.gameObject;
            }
        }

        return enemiesInRange;
    }
    
}
