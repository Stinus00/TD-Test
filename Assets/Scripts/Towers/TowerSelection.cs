using UnityEngine;

public class TowerSelection : MonoBehaviour
{
    public GameObject selectedTower;
    public GameObject selectedTowerPreview;

    public void SelectTower(GameObject tower)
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
}
