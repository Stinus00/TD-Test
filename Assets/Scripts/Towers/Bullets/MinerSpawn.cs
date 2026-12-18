using UnityEngine;

public class MinerSpawn : SpawnStats
{
    [SerializeField]
    int extraMoney = 0;
    PlayerStats playerStats;

    private void Awake()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
    }

    public void SetStats(int money)
    {
        this.extraMoney = money;
    }

    private void OnDestroy()
    {
        playerStats.AddMoney(extraMoney);
    }
}
