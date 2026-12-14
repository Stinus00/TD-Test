using UnityEngine;

public class EnergyGenerator : MonoBehaviour
{
    public int energyGeneration;

    public void SetVariables(int newEnergyGeneration)
    {
        energyGeneration = newEnergyGeneration;
    }

    public void GenerateEnergy()
    {
        PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();
        if(playerStats != null)
        {
            playerStats.AddMoney(energyGeneration);
        }
    }
}
