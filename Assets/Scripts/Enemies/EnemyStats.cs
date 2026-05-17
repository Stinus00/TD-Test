using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public float maxHealth = 10.0f;
    private float currentHealth;

    public float speed = 2.0f;
    public int moneyValue = 5;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        PathFollower pathFollower = GetComponent<PathFollower>();
        if (pathFollower != null)        {
            pathFollower.SetSpeed(speed);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
    }

    public int GetHealth()
    {
        return Mathf.FloorToInt(currentHealth);
    }

    void OnDestroy()
    {
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.EnemyDefeated();
        }
        
        PlayerStats playerStats = Object.FindFirstObjectByType<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.AddMoney(moneyValue);
        }
    }
}
