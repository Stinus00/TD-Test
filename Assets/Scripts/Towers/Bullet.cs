using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 5.0f;
    public float lifetime = 2.0f;
    public int pierce = 1;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<EnemyStats>().TakeDamage(damage);
            pierce--;
            if (pierce <= 0)
            {
                Destroy(this.gameObject);
            }
        }
    }

    void Update()
    {
        lifetime -= Time.deltaTime;
        if (lifetime <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void SetBulletStats(float newDamage, float newLifetime, int newPierce)
    {
        damage = newDamage;
        lifetime = newLifetime;
        pierce = newPierce;
    }
}
