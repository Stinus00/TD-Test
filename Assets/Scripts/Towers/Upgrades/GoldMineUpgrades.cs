using System;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class GoldMineUpgrade : Upgrade
{
    [Header("Earning Stats")]
    [SerializeField]
    int energyGeneration = 0;
    public override void ApplyUpgrade()
    {
        energyGenerator.AddStats(energyGeneration);
    }
}
