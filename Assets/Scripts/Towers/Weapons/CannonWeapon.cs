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
    private int explosionDamage;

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
}