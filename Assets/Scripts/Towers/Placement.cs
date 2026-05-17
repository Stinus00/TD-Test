using UnityEngine;

public class Placement : MonoBehaviour
{
    public int cost = 5;
    PlayerStats playerStats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStats = Object.FindFirstObjectByType<PlayerStats>();

        playerStats.SpendMoney(cost);
    }
}
