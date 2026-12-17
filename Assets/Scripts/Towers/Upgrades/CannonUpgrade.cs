using System;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class CannonUpgrade : Upgrade
{
    [Header("Cannon Stats")]
    [SerializeField]
    float damage = 0f;
    [SerializeField]
    float attackSpeed = 0f;
    [SerializeField]
    float bulletSpeed = 0f;
    [SerializeField]
    int bulletPierce = 0;
    [SerializeField]
    float bulletLifetime = 0f;
    [SerializeField]
    float towerRange = 0f;

    [Header("Explosive Stats")]
    [SerializeField]
    float explosionDamage = 0f;
    [SerializeField]
    float explosionRange = 0f;
    [SerializeField]
    bool isExplosive = false;
    public override void ApplyUpgrade()
    {
        CannonWeapon cannonWeapon = weapon as CannonWeapon;
        cannonWeapon.AddStats(
            bulletSpeed: bulletSpeed, // Bullet Speed
            bulletDamage: damage, // Bullet Damage
            bulletPierce: bulletPierce, // Bullet Pierce
            bulletLifetime: bulletLifetime, // Bullet Lifetime
            attackSpeed: attackSpeed, // Attack Speed
            towerRange: towerRange, // Tower Range

            explosionDamage: explosionDamage,
            explosionRange: explosionRange,
            isExplosive: isExplosive
        );
    }
}
