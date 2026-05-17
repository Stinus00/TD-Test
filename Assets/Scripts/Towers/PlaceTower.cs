using UnityEngine;

public class PlaceTower : MonoBehaviour
{
    public GameObject towerPrefab;
    public GameObject towerPreview;

    private GameObject playerActionsObj;
    private TowerSelection towerSelection;

    private GameObject instantiatedPreview;
    private PlayerStats playerStats;
    [SerializeField] private bool placeable = true;

    private void Start()
    {
        playerActionsObj = GameObject.Find("Player Actions");
        towerSelection = playerActionsObj.GetComponent<TowerSelection>();

        playerStats = playerActionsObj.GetComponent<PlayerStats>();

        towerPrefab = towerSelection.selectedTower;
        towerPreview = towerSelection.selectedTowerPreview;
    }

    public void OnMouseEnter()
    {

        towerPrefab = towerSelection.selectedTower;
        towerPreview = towerSelection.selectedTowerPreview;

        if (towerPreview != null && instantiatedPreview == null && placeable)
        {
            Vector3 towerPosition = transform.position;
            towerPosition.z = -1; // Ensure the preview is rendered above the ground
            instantiatedPreview = Instantiate(towerPreview, towerPosition, Quaternion.identity);
            // Add code here to make the preview look different (e.g., semi-transparent)
        }
    }

    public void OnMouseExit()
    {
        RemovePreview();
    }

    public void OnMouseUp()
    {
        if (towerPrefab != null && placeable)
        {
            Vector3 towerPosition = transform.position;
            towerPosition.z = -1; // Ensure the preview is rendered above the ground

            if (playerStats == null)
            {
                Debug.LogError("PlayerStats component not found on Player Actions object.");
                return;
            }

            if (!playerStats.CanAfford(towerPrefab.GetComponent<Placement>().cost))
            {
                Debug.Log("Not enough money to place the tower.");
            }
            else
            {
                Instantiate(towerPrefab, towerPosition, Quaternion.identity);
            }

            Debug.Log("Check");

            RemovePreview(); // Clear the preview reference after placing the tower

            StopTowerPlacement(); // Prevent further tower placement until the player selects a new tower
        }
    }

    void RemovePreview()
    {
        if (instantiatedPreview != null)
        {
            Destroy(instantiatedPreview);
            instantiatedPreview = null;
        }
    }

    void StopTowerPlacement()
    {
        placeable = false;
        towerSelection.selectedTower = null;
        towerSelection.selectedTowerPreview = null;

        towerPrefab = null;
        towerPreview = null;
    }
}
