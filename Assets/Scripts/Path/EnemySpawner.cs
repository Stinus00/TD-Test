using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject nextWaveButton;
    public bool startNextWave = true;

    public int enemyCounter = 0;
    public List<Waves> waves = new List<Waves>();

    private int currentWave = 0;

    public void StartNextWave()
    {
        if(currentWave >= waves.Count)
        {
            Debug.Log("All waves completed!");
            return;
        }
        if(startNextWave == false)
        {
            Debug.Log("Cannot start next wave yet. Current wave is still in progress.");
            return;
        }

        startNextWave = false;
        nextWaveButton.SetActive(false);

        Debug.Log("Starting wave: " + waves[currentWave].waveName);

        enemyCounter = waves[currentWave].enemies.Count;
        Debug.Log("Enemies in current wave: " + enemyCounter);

        GenerateEnergy();

        StartCoroutine(SpawnEnemies());
    }

    void GenerateEnergy()
    {
        int number = 0;
        EnergyGenerator[] myItems = FindObjectsByType(typeof(EnergyGenerator)) as EnergyGenerator[];
        foreach(var item in myItems)
        {
            number++;
            print(number);
            item.GenerateEnergy();         
        }
    }

    IEnumerator SpawnEnemies()
    {
        foreach(EnemySpawn enemy in waves[currentWave].enemies)
        {
            yield return new WaitForSeconds(enemy.spawnDelay);
            Instantiate(enemy.enemyPrefab, transform.position, Quaternion.identity);
        }
    }

    public void EnemyDefeated()
    {
        enemyCounter--;

        if(enemyCounter <= 0)
        {
            Debug.Log("Wave " + waves[currentWave].waveName + " completed!");

            currentWave++;

            if(currentWave >= waves.Count)
            {
                Debug.Log("All waves completed!");
                nextWaveButton.SetActive(false);
            }
            else
            {
                startNextWave = true;
                nextWaveButton.SetActive(true);
            }
        }
    }
}
