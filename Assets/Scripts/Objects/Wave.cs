using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

[System.Serializable]
public class Wave
{
    public string waveName = "Wave x";
    public List<EnemySpawn> enemies = new List<EnemySpawn>();
    public int wavePayout = 20;
}
