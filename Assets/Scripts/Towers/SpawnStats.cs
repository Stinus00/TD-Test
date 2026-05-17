using UnityEngine;

public class SpawnStats : MonoBehaviour
{
    private float maxHealth;
    [SerializeField]
    private float currentHealth;

    public void SetHealth(float health)
    {
        maxHealth = health;
        currentHealth = health;
    }

    void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("Current health: " + currentHealth);
        if (currentHealth <= 0)
        {
            Debug.Log("Enemy destroyed");
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyStats enemy = collision.gameObject.GetComponent<EnemyStats>();
            float damage = enemy.GetHealth();
            float damageDealt = currentHealth;
            TakeDamage(damage);
            enemy.TakeDamage(damageDealt);
        }
    }
}
