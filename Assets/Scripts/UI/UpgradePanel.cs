using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour
{
    [SerializeField]
    private Button upgradePath1Button;
    [SerializeField]
    private TextMeshProUGUI upgradePath1Text;
    [SerializeField]
    private Button upgradePath2Button;
    [SerializeField]
    private TextMeshProUGUI upgradePath2Text;
    [SerializeField]
    private Button sellButton;
    [SerializeField]
    private Image upgradePathSprite;
    private TowerSelection towerSelection;

    private void Awake()
    {
        towerSelection = FindAnyObjectByType<TowerSelection>();
    }

    public void SetPanelDecoration(
        GameObject tower,
        Upgrade upgradePath1,
        Upgrade upgradePath2,
        Sprite towerSprite
    )
    {
        upgradePath1Button.onClick.RemoveAllListeners();
        upgradePath2Button.onClick.RemoveAllListeners();
        sellButton.onClick.RemoveAllListeners();

        if(upgradePath1 != null) 
        {
            upgradePath1Button.GetComponent<Image>().color = Color.white;
            upgradePath1Button.enabled = true;
            upgradePath1Text.text = upgradePath1.name + " - " + upgradePath1.GetCost();
        }
        if(upgradePath1 == null)
        {
            upgradePath1Button.GetComponent<Image>().color = Color.gray;
            upgradePath1Button.enabled = false;
            upgradePath1Text.text = "Maxxed";
        }

        if(upgradePath2 != null) 
        {
            upgradePath2Button.GetComponent<Image>().color = Color.white;
            upgradePath2Button.enabled = true;
            upgradePath2Text.text = upgradePath2.name + " - " + upgradePath2.GetCost();
        }
        if(upgradePath2 == null)
        {
            upgradePath2Button.GetComponent<Image>().color = Color.gray;
            upgradePath2Button.enabled = false;
            upgradePath2Text.text = "Maxxed";
        }
        upgradePathSprite.sprite = towerSprite;

        upgradePath1Button.onClick.AddListener(delegate {UpgradePath1(tower);});
        upgradePath2Button.onClick.AddListener(delegate {UpgradePath2(tower);});
        sellButton.onClick.AddListener(delegate {SellTower(tower);});
    }

    private void UpgradePath1(
        GameObject tower
    )
    {
        tower.GetComponent<UpgradePaths>().UpgradePath1();
        towerSelection.SelectTower(tower);
    }

    private void UpgradePath2(
        GameObject tower
    )
    {
        tower.GetComponent<UpgradePaths>().UpgradePath2();
        towerSelection.SelectTower(tower);
    }

    private void SellTower(
        GameObject tower
    )
    {
        int sellBackValue = tower.GetComponent<Placement>().GetSellBackValue();
        FindAnyObjectByType<PlayerStats>().AddMoney(sellBackValue);
        towerSelection.SellTower(tower);
        print(tower);
        Destroy(tower);
    }
}
