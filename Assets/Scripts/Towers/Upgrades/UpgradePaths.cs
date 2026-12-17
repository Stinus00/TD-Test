using System.Collections.Generic;
using UnityEngine;

public class UpgradePaths : MonoBehaviour
{
    [SerializeField]
    private TowerType towerType = TowerType.Basic;
    [SerializeReference]
    public List<Upgrade> upgradePath1 = new();
    [SerializeReference]
    public List<Upgrade> upgradePath2 = new();
    private int upgradePath1Number = 0;
    private int upgradePath2Number = 0;

    private Weapon weapon;
    private EnergyGenerator energyGenerator;
    private Spawning spawning;
    private PlayerStats playerStats;

    private void Awake()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
        switch (towerType)
        {
            case TowerType.Basic:
                weapon = this.gameObject.GetComponent<Weapon>();
                foreach(Upgrade upgrade in upgradePath1)
                {
                    upgrade.Initialize(weapon);
                }
                foreach(Upgrade upgrade in upgradePath2)
                {
                    upgrade.Initialize(weapon);
                }
                break;
            case TowerType.Energy:
                energyGenerator = this.gameObject.GetComponent<EnergyGenerator>();
                foreach(Upgrade upgrade in upgradePath1)
                {
                    upgrade.Initialize(energyGenerator);
                }
                foreach(Upgrade upgrade in upgradePath2)
                {
                    upgrade.Initialize(energyGenerator);
                }
                break;
            case TowerType.Spawner:
                spawning = this.gameObject.GetComponent<Spawning>();
                foreach(Upgrade upgrade in upgradePath1)
                {
                    upgrade.Initialize(spawning);
                }
                foreach(Upgrade upgrade in upgradePath2)
                {
                    upgrade.Initialize(spawning);
                }
                break;
        }
    }

    public Upgrade GetCurrentUpgrade1()
    {
        if(upgradePath1.Count <= upgradePath1Number)
        {
            return null;
        }
        return upgradePath1[upgradePath1Number];
    }

    public void SetTowerType(TowerType towerType)
    {
        this.towerType = towerType;
    }

    public Upgrade GetCurrentUpgrade2()
    {
        if(upgradePath2.Count <= upgradePath2Number)
        {
            return null;
        }
        return upgradePath2[upgradePath2Number];
    }

    public void UpgradePath1() 
    {
        Upgrade upgrade = upgradePath1[upgradePath1Number];
        if(Upgrade(upgrade) == true)
        {
            upgradePath1Number++; 
        }
    }
    public void UpgradePath2()
    {
        Upgrade upgrade = upgradePath2[upgradePath2Number];
        if(Upgrade(upgrade) == true)
        {
            upgradePath2Number++; 
        }
    }

    private bool Upgrade(Upgrade upgrade)
    {
        int cost = upgrade.GetCost();
        if(playerStats.CanAfford(cost))
        {
            GetComponent<Placement>().AddSellBackValue(cost/2);
            playerStats.SpendMoney(cost);
            upgrade.ApplyUpgrade();
            return true;
        }
        return false;
    }
}
