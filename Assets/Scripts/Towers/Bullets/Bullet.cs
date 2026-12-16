using Microsoft.Extensions.DependencyInjection;
using UnityEngine;

public abstract class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] protected int pierce = 1;
    [SerializeField] protected float damage = 5.0f;
    [SerializeField] protected float lifetime = 2.0f;

    protected virtual void Update()
    {
        lifetime -= Time.deltaTime;
        if (lifetime <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<EnemyStats>().TakeDamage(damage);
            pierce--;
            OnHit();
            if (pierce <= 0)
            {
                OnDestroyBullet();
                Destroy(this.gameObject);
            }
        }
    }

    public virtual void SetBulletStats(float damage, float lifetime, int pierce)
    {
        this.damage = damage;
        this.lifetime = lifetime;
        this.pierce = pierce;
    }
    protected abstract void OnHit();
    protected abstract void OnDestroyBullet();
}
