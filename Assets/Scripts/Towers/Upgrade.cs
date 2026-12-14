using System;
using NUnit.Framework.Internal;
using Unity.GraphToolkit.Editor;
using UnityEngine;

[Serializable]
public class Upgrade
{
    public string name = "Test";
    [SerializeField]
    private string description = "Test Description";
    [SerializeField]    
    private Sprite sprite;
    [SerializeField]
    private int cost = 20;
    [SerializeField]
    private StatChanges statChanges;

    public StatChanges GetStatChanges()
    {
        return statChanges;
    }
}

[Serializable]
public class StatChanges
{
    public float attackSpeedBoost = 0.0f;
    [SerializeField]
    public float damageBoost = 0.0f;
    [SerializeField]
    public float rangeBoost = 0.0f;
    [SerializeField]
    public int pierceBoost = 0;
    [SerializeField]
    public MonoBehaviour uniqueEffect;
}
