using UnityEngine;

public class SelectTower : MonoBehaviour
{
    private bool clicked = false;
    [SerializeField]
    private GameObject upgradePanel;
    private TowerSelection towerSelection;
    private UIHoverListener uiHoverListener;

    void Awake()
    {
        upgradePanel = GameObject.Find("UpgradeObject").transform.GetChild(0).gameObject;
        towerSelection = FindAnyObjectByType<TowerSelection>();
        uiHoverListener = FindAnyObjectByType<UIHoverListener>();
    }

    void OnMouseEnter()
    {
        if(clicked == false && uiHoverListener.isUIOverride == false)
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
        if(uiHoverListener.isUIOverride == false)
        {
            towerSelection.SelectTower(gameObject);
            Select();
        }
    }

    public void Select()
    {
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
