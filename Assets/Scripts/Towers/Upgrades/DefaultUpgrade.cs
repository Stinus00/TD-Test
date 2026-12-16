using System;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class DefaultUpgrade : Upgrade
{
    [Header("Default Stats")]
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
    public override void ApplyUpgrade()
    {

        weapon.AddStats(
            bulletSpeed: bulletSpeed, // Bullet Speed
            bulletDamage: damage, // Bullet Damage
            bulletPierce: bulletPierce, // Bullet Pierce
            bulletLifetime: bulletLifetime, // Bullet Lifetime
            attackSpeed: attackSpeed, // Attack Speed
            towerRange: towerRange
        );
    }
}
