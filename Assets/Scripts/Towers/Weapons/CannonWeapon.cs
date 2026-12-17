using UnityEngine;

public class CannonWeapon : Weapon
{
    [Header("Cannon")]
    [SerializeField]
    private bool isExplosive;
    [SerializeField]
    private GameObject explosiveBulletPrefab;
    [SerializeField]
    private float explosionRange;
    [SerializeField]
    private float explosionDamage;

    protected override void Shoot()
    {
        if(isExplosive)
        {
            GameObject bullet = Instantiate(explosiveBulletPrefab, transform.position, Quaternion.identity);
            Vector2 direction = (targetting.targettingEnemy.transform.position - transform.position).normalized;

            bullet.GetComponent<ExplosiveCannonBullet>().SetBulletStats(bulletDamage, bulletLifetime, bulletPierce, explosionRange, explosionDamage);
            bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed; // Set bullet speed here
            bullet.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction); // Rotate bullet to face the target

            shootTimer = shootInterval;
        } else
        {
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Vector2 direction = (targetting.targettingEnemy.transform.position - transform.position).normalized;

            bullet.GetComponent<Bullet>().SetBulletStats(bulletDamage, bulletLifetime, bulletPierce);
            bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed; // Set bullet speed here
            bullet.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction); // Rotate bullet to face the target

            shootTimer = shootInterval;
        }
    }

    public void AddStats(
        float bulletSpeed, 
        float bulletDamage, 
        int bulletPierce, 
        float bulletLifetime, 
        float attackSpeed, 
        float towerRange,
        bool isExplosive,
        float explosionRange,
        float explosionDamage
    )
    {
        base.AddStats(
            bulletDamage: bulletDamage,
            bulletLifetime: bulletLifetime,
            bulletPierce: bulletPierce,
            bulletSpeed: bulletSpeed,
            attackSpeed: attackSpeed,
            towerRange: towerRange
        );

        this.isExplosive = isExplosive;
        this.explosionDamage += explosionDamage;
        this.explosionRange += explosionRange;
    }
}