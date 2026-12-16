using UnityEngine;

public class TowerSelection : MonoBehaviour
{
    public GameObject buyingTower;
    public GameObject buyingTowerPreview;
    public GameObject selectedTower;
    public GameObject upgradePanel;

    public void BuyTower(GameObject tower)
    {
        GameObject towerPrefab = tower;
        GameObject towerPreviewPrefab = Resources.Load<GameObject>("Towers/Previews/" + tower.name + " Preview");

        if (towerPrefab != null)
        {
            if(selectedTower != null)
            {
                selectedTower.GetComponent<SelectTower>().Unselect();
                selectedTower = null;
            }

            buyingTower = towerPrefab;
            buyingTowerPreview = towerPreviewPrefab;

            upgradePanel.SetActive(false);
        }
        else
        {
            Debug.LogError("Tower prefab not found: " + tower.name);
        }
    }

    public void StopBuyingTower()
    {
        buyingTower = null;
        buyingTowerPreview = null;
    }

    public void SelectTower(GameObject tower)
    {
        if(selectedTower != null)
        {
            selectedTower.GetComponent<SelectTower>().Unselect();
            selectedTower = null;
        }

        if(tower == null)
        {
            selectedTower = null;
            upgradePanel.SetActive(false);
            return;
        }
        GameObject towerPrefab = tower;

        if (towerPrefab != null)
        {
            buyingTower = null;
            buyingTowerPreview = null;
            selectedTower = towerPrefab;
            selectedTower.GetComponent<SelectTower>().Select();
            SetUpgradePanel(tower);
        }
        else
        {
            Debug.LogError("Tower prefab not found: " + tower.name);
        }
    }

    public void SellTower(GameObject tower)
    {
        tower.GetComponent<SelectTower>().Unselect();
        selectedTower = null;
        upgradePanel.SetActive(false);
    }

    private void SetUpgradePanel(GameObject tower)
    {
        upgradePanel.SetActive(true);
        upgradePanel.GetComponent<UpgradePanel>().SetPanelDecoration(
            tower,
            tower.GetComponent<UpgradePaths>().GetCurrentUpgrade1(),
            tower.GetComponent<UpgradePaths>().GetCurrentUpgrade2(),
            tower.GetComponent<SpriteRenderer>().sprite
        );
    }
}
