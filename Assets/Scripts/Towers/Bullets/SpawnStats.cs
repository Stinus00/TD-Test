using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public abstract class SpawnStats : MonoBehaviour
{
    protected float maxHealth;
    [SerializeField]
    protected float currentHealth;

    public virtual void SetHealth(float health)
    {
        maxHealth = health;
        currentHealth = health;
    }

    protected virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Debug.Log("Enemy destroyed");
            Destroy(gameObject);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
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
