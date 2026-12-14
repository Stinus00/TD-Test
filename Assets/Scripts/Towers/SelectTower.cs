using UnityEngine;

public class SelectTower : MonoBehaviour
{
    private bool clicked = false;
    [SerializeField]
    private GameObject upgradePanel;
    private TowerSelection towerSelection;

    void Awake()
    {
        upgradePanel = GameObject.Find("UpgradeObject").transform.GetChild(0).gameObject;
        towerSelection = FindAnyObjectByType<TowerSelection>();
    }

    void OnMouseEnter()
    {
        if(clicked == false)
        {
            transform.GetChild(0).gameObject.SetActive(true);
        }
    }

    void OnMouseExit()
    {
        if(clicked == false)
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }
    }

    void OnMouseDown()
    {
        towerSelection.SelectTower(gameObject);
        clicked = true;
        transform.GetChild(0).gameObject.SetActive(true);
        upgradePanel.SetActive(true);
    }

    public void Unselect()
    {
        clicked = false;
        transform.GetChild(0).gameObject.SetActive(false);
        upgradePanel.SetActive(false);
    }
}
