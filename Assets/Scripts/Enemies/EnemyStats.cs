using System.Collections;
using UnityEngine;

public abstract class EnemyStats : MonoBehaviour
{
    public float maxHealth = 10.0f;
    private float currentHealth;

    public float speed = 2.0f;
    public int moneyValue = 5;
    public bool reachedEnd = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        currentHealth = maxHealth;
        PathFollower pathFollower = GetComponent<PathFollower>();
        if (pathFollower != null)        {
            pathFollower.SetSpeed(speed);
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if(currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        StartCoroutine(SpriteChange());
    }

    private IEnumerator SpriteChange()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = originalColor;
    }

    public virtual int GetHealth()
    {
        return Mathf.FloorToInt(currentHealth);
    }

    public virtual void ReachedEnd()
    {
        reachedEnd = true;
    }

    protected virtual void OnDestroy()
    {
        EnemySpawner spawner = FindAnyObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.EnemyDefeated();
        }
        
        PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();
        if (playerStats != null && reachedEnd == false)
        {
            playerStats.AddMoney(moneyValue);
        }
    }
}
