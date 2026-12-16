using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    protected Targetting targetting;
    [SerializeField] protected GameObject bulletPrefab;

    [SerializeField] protected float shootInterval = 1.0f;
    protected float shootTimer = 0.0f;

    [SerializeField] protected float bulletSpeed = 20.0f;
    [SerializeField] protected float bulletDamage = 5.0f;
    [SerializeField] protected int bulletPierce = 1;
    [SerializeField] protected float bulletLifetime = 2.0f;
    [SerializeField] protected float range = 5.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Awake()
    {
        targetting = GetComponent<Targetting>();
        targetting.SetRange(range);
    }

    protected virtual void Update()
    {
        if (targetting.targettingEnemy != null && shootTimer <= 0.0f)
        {
            Shoot();
        }
        shootTimer -= Time.deltaTime;
    }

    public virtual void SetPrefab(
        GameObject bulletPrefab
    )
    {
        this.bulletPrefab = bulletPrefab;
    }

    public virtual void SetStats(
        float bulletSpeed,
        float bulletDamage,
        int bulletPierce,
        float bulletLifetime,
        float attackSpeed,
        float towerRange
    )
    {
        this.bulletSpeed = bulletSpeed;
        this.bulletDamage = bulletDamage;
        this.bulletPierce = bulletPierce;
        this.bulletLifetime = bulletLifetime;
        this.shootInterval = attackSpeed;
        this.range = towerRange;
        targetting.SetRange(towerRange);
    }

    public virtual void AddStats(
        float bulletSpeed,
        float bulletDamage,
        int bulletPierce,
        float bulletLifetime,
        float attackSpeed,
        float towerRange
    )
    {
        this.bulletSpeed += bulletSpeed;
        this.bulletDamage += bulletDamage;
        this.bulletPierce += bulletPierce;
        this.bulletLifetime += bulletLifetime;
        this.shootInterval -= attackSpeed;
        this.range += towerRange;
        targetting.SetRange(this.range);
    }

    public virtual float GetRange()
    {
        return range;
    }

    protected virtual void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Vector2 direction = (targetting.targettingEnemy.transform.position - transform.position).normalized;

        bullet.GetComponent<Bullet>().SetBulletStats(bulletDamage, bulletLifetime, bulletPierce);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed; // Set bullet speed here
        bullet.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction); // Rotate bullet to face the target

        shootTimer = shootInterval;
    }

    protected virtual void AddUniqueEffect()
    {}
}
