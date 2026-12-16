using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject nextWaveButton;
    public GameObject restartWaveButton;
    public bool startNextWave = true;

    public int enemyCounter = 0;
    public List<Wave> waves = new List<Wave>();
    public int previousMoney = 0;
    public int previousLives = 0;

    private PlayerStats playerStats;

    private int currentWave = 0;

    private void Awake()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
        previousMoney = playerStats.GetMoney();
        previousLives = playerStats.GetLives();
    }

    public void StartNextWave()
    {
        previousMoney = playerStats.GetMoney();
        previousLives = playerStats.GetLives();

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
        restartWaveButton.SetActive(false);

        Debug.Log("Starting wave: " + waves[currentWave].waveName);

        enemyCounter = waves[currentWave].enemies.Count;
        Debug.Log("Enemies in current wave: " + enemyCounter);

        GenerateEnergy();

        StartCoroutine(SpawnEnemies());
    }

    public void RestartWave()
    {
        currentWave--;

        playerStats.SetStats(
            money: previousMoney,
            lives: previousLives
        );

        if(startNextWave == false)
        {
            Debug.Log("Cannot start next wave yet. Current wave is still in progress.");
            return;
        }

        startNextWave = false;
        nextWaveButton.SetActive(false);
        restartWaveButton.SetActive(false);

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

    public void EnemyCreated()
    {
        enemyCounter++;
    }

    public void EnemyDefeated()
    {
        enemyCounter--;

        if(enemyCounter <= 0)
        {
            Debug.Log("Wave " + waves[currentWave].waveName + " completed!");
            
            playerStats.AddMoney(waves[currentWave].wavePayout);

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
                restartWaveButton.SetActive(true);
            }
        }
    }
}
