using System.Collections.Generic;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
    public GameObject pathParent;
    public List<GameObject> waypointsLeft = new List<GameObject>();
    public GameObject nextWaypoint;

    private Vector2 target;
    private Vector2 currentPosition;

    private float speed = 5.0f;

    private PlayerStats playerStats;
    private EnemyStats enemyStats;

    private void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
        enemyStats = GetComponent<EnemyStats>();

        if(waypointsLeft.Count == 0)
        {
            if(pathParent == null)
            {
                waypointsLeft = new List<GameObject>(FindAnyObjectByType<Waypoints>().GetWaypoints());
            }
            else
            {
                waypointsLeft = new List<GameObject>(pathParent.GetComponent<Waypoints>().GetWaypoints());
            }
        }

        nextWaypoint = waypointsLeft[0];
        target = nextWaypoint.transform.position;
    }

    // Update is called once per frame
    private void Update()
    {
        if(waypointsLeft.Count == 0)
        {
            if(this.gameObject.CompareTag("Enemy"))
            {
                int loseLifeAmount = enemyStats.GetHealth();
                playerStats.LoseLives(loseLifeAmount);
                this.gameObject.GetComponent<EnemyStats>().ReachedEnd();
            }

            Destroy(gameObject);
            return;
        }

        float step = speed * Time.deltaTime;

        transform.position = Vector2.MoveTowards(transform.position, target, step);

        if (Vector2.Distance(transform.position, target) < 0.001f)
        {
            waypointsLeft.RemoveAt(0);
            if (waypointsLeft.Count > 0)
            {
                nextWaypoint = waypointsLeft[0];
                target = nextWaypoint.transform.position;
            }
        }
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void SetWaypoints(List<GameObject> newWaypoints)
    {
        waypointsLeft = new List<GameObject>(newWaypoints);
        if (waypointsLeft.Count > 0)
        {
            nextWaypoint = waypointsLeft[0];
            target = nextWaypoint.transform.position;
        }
    }

    public List<GameObject> GetWaypoints()
    {
        return waypointsLeft;
    }
}
