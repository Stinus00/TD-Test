using UnityEngine;

public class Shooting : MonoBehaviour
{
    Targetting targetting;
    public GameObject bulletPrefab;

    public float shootInterval = 1.0f;
    private float shootTimer = 0.0f;

    public float bulletSpeed = 20.0f;
    public float bulletDamage = 5.0f;
    public int bulletPierce = 1;
    public float bulletLifetime = 2.0f;

    void Start()
    {
        targetting = GetComponent<Targetting>();
    }

    // Update is called once per frame
    void Update()
    {
        if (targetting.targettingEnemy != null && shootTimer <= 0.0f)
        {
            Shoot();
        }
        shootTimer -= Time.deltaTime;
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Vector2 direction = (targetting.targettingEnemy.transform.position - transform.position).normalized;

        bullet.GetComponent<Bullet>().SetBulletStats(bulletDamage, bulletLifetime, bulletPierce);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed; // Set bullet speed here
        bullet.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction); // Rotate bullet to face the target

        shootTimer = shootInterval;
    }
        
}
