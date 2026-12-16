using UnityEngine;

public class PlaceTower : MonoBehaviour
{
    public GameObject towerPrefab;
    public GameObject towerPreview;

    private GameObject playerActionsObj;
    private TowerSelection towerSelection;
    private UIHoverListener uiHoverListener;

    private GameObject instantiatedPreview;
    private PlayerStats playerStats;
    [SerializeField] private bool placeable = true;

    private void Start()
    {
        playerActionsObj = GameObject.Find("Player Actions");
        towerSelection = playerActionsObj.GetComponent<TowerSelection>();
        uiHoverListener = FindAnyObjectByType<UIHoverListener>();

        playerStats = playerActionsObj.GetComponent<PlayerStats>();

        towerPrefab = towerSelection.buyingTower;
        towerPreview = towerSelection.buyingTowerPreview;
    }

    public void OnMouseEnter()
    {
        placeable = uiHoverListener.isUIOverride == false;
        towerPrefab = towerSelection.buyingTower;
        towerPreview = towerSelection.buyingTowerPreview;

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

            RemovePreview(); // Clear the preview reference after placing the tower

            StopTowerPlacement(); // Prevent further tower placement until the player selects a new tower
        } else if (!placeable)
        {
            StopTowerPlacement();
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
        towerSelection.buyingTower = null;
        towerSelection.buyingTowerPreview = null;

        towerPrefab = null;
        towerPreview = null;
    }
}
