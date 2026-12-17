using System;

[Serializable]
public abstract class Upgrade
{
    protected Weapon weapon;
    protected EnergyGenerator energyGenerator;
    protected Spawning spawning;
    public string name;
    public int cost = 20;

    public void Initialize(Weapon weapon)
    {
        this.weapon = weapon;
    }
    public void Initialize(EnergyGenerator energyGenerator)
    {
        this.energyGenerator = energyGenerator;
    }
    public void Initialize(Spawning spawning)
    {
        this.spawning = spawning;
    }

    public int GetCost()
    {
        return cost;
    }

    public abstract void ApplyUpgrade();
}
