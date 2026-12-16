using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class SniperUpgrade : Upgrade
{
    [Header("Default Stats")]
    [SerializeField]
    float damage = 0f;
    [SerializeField]
    float attackSpeed = 0f;
    [SerializeField]
    float towerRange = 0f;
    [SerializeField]
    bool ricochet = false;
    [SerializeField]
    int ricochetTargets = 0;

    public override void ApplyUpgrade()
    {
        SniperWeapon sniperWeapon = weapon as SniperWeapon;
        sniperWeapon.AddStats(
            bulletSpeed: 0, // Bullet Speed
            bulletDamage: damage, // Bullet Damage
            bulletPierce: 0, // Bullet Pierce
            bulletLifetime: 0, // Bullet Lifetime
            attackSpeed: attackSpeed, // Attack Speed
            towerRange: towerRange
        );
        if(ricochet == true)
        {
            sniperWeapon.SetRicochet(
                isRicochet: true,
                ricochetAmount: ricochetTargets
            );
        }
    }
}
