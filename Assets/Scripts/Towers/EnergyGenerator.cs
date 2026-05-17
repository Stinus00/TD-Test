using UnityEngine;

public class EnergyGenerator : MonoBehaviour
{
    private float energyGeneration;
    private float currentEnergy;

    public void SetVariables(float newEnergyGeneration)
    {
        energyGeneration = newEnergyGeneration;
    }
}
