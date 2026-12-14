using UnityEngine;

public class UpgradePaths : MonoBehaviour
{
    [SerializeField]
    private Upgrade[] upgradePath1;
    [SerializeField]
    private Upgrade[] upgradePath2;
    public int upgradePath1Number = 0;
    public int upgradePath2Number = 0;

    private Shooting shooting;
    private Targetting targetting;

    private void Awake()
    {
        shooting = this.gameObject.GetComponent<Shooting>();
        targetting = this.gameObject.GetComponent<Targetting>();
    }

    public Upgrade GetCurrentUpgrade1()
    {
        if(upgradePath1.Length <= upgradePath1Number)
        {
            return null;
        }
        return upgradePath1[upgradePath1Number];
    }

    public Upgrade GetCurrentUpgrade2()
    {
        if(upgradePath2.Length <= upgradePath2Number)
        {
            return null;
        }
        return upgradePath2[upgradePath2Number];
    }

    public void UpgradePath1() 
    {
        StatChanges statChanges = upgradePath1[upgradePath1Number].GetStatChanges();
        if(shooting != null)
        {
            shooting.bulletDamage += statChanges.damageBoost;
            shooting.bulletPierce += statChanges.pierceBoost;
            shooting.shootInterval -= statChanges.attackSpeedBoost;
        }
        if(targetting != null)
        {
            targetting.range += statChanges.rangeBoost;
        }
        upgradePath1Number++;
    }
    public void UpgradePath2()
    {
        StatChanges statChanges = upgradePath2[upgradePath2Number].GetStatChanges();
        if(shooting != null)
        {
            shooting.bulletDamage += statChanges.damageBoost;
            shooting.bulletPierce += statChanges.pierceBoost;
            shooting.shootInterval -= statChanges.attackSpeedBoost;
        }
        if(targetting != null)
        {
            targetting.range += statChanges.rangeBoost;
        }
        upgradePath2Number++;
    }
}
