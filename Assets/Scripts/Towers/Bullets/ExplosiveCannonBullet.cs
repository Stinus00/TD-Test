using UnityEngine;

public class ExplosiveCannonBullet : Bullet
{
    [SerializeField]
    private float explosionRange = 2f;
    [SerializeField]
    private float explosionDamage = 3f;
    [SerializeField]
    private GameObject explosionShow;
    protected override void OnHit()
    {
        return;
    }

    protected override void OnDestroyBullet()
    {
        GameObject explosion = Instantiate(explosionShow, transform.position, transform.rotation);
        explosion.GetComponent<ShowExplosionRadius>().UpdateRadius(explosionRange);
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, explosionRange);
        foreach (Collider2D hitCollider in hitColliders)        {
            if (hitCollider.CompareTag("Enemy"))
            {
                hitCollider.gameObject.GetComponent<EnemyStats>().TakeDamage(explosionDamage);
            }
        }
        return;
    }

    public void SetBulletStats(
        float damage, float lifetime, int pierce,
        float explosionRange, float explosionDamage
    )
    {
        this.damage = damage;
        this.lifetime = lifetime;
        this.pierce = pierce;
        this.explosionRange = explosionRange;
        this.explosionDamage = explosionDamage;
    }
}
