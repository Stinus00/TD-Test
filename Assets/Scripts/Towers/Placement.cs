using UnityEngine;

public class Placement : MonoBehaviour
{
    public int cost = 5;
    private int sellBackValue = 0;
    PlayerStats playerStats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
        sellBackValue = cost / 2;

        playerStats.SpendMoney(cost);
    }

    public void AddSellBackValue(int addValue)
    {
        sellBackValue += addValue;
    }

    public int GetSellBackValue()
    {
        return sellBackValue;
    }
}
