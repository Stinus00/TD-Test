using UnityEngine;

public class TowerSelection : MonoBehaviour
{
    public GameObject selectedTower;
    public GameObject selectedTowerPreview;
    public GameObject upgradePanel;

    public void BuyTower(GameObject tower)
    {
        GameObject towerPrefab = tower;
        GameObject towerPreviewPrefab = Resources.Load<GameObject>("Towers/Previews/" + tower.name + " Preview");

        if (towerPrefab != null)
        {
            selectedTower = towerPrefab;
            selectedTowerPreview = towerPreviewPrefab;
        }
        else
        {
            Debug.LogError("Tower prefab not found: " + tower.name);
        }
    }

    public void SelectTower(GameObject tower)
    {
        if(tower == null)
        {
            selectedTower = null;
            upgradePanel.SetActive(false);
            return;
        }
        GameObject towerPrefab = tower;

        if (towerPrefab != null)
        {
            selectedTower = towerPrefab;
            SetUpgradePanel(tower);
        }
        else
        {
            Debug.LogError("Tower prefab not found: " + tower.name);
        }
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
