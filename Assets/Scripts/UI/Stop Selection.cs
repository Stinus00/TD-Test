using UnityEngine;

public class StopSelection : MonoBehaviour
{
    [SerializeField]
    private TowerSelection towerSelection;
    private UIHoverListener uiHoverListener;

    private void Awake()
    {
        towerSelection = FindAnyObjectByType<TowerSelection>();
        uiHoverListener = FindAnyObjectByType<UIHoverListener>();
    }

    private void OnMouseDown()
    {
        if(uiHoverListener.isUIOverride == false)
        {
            towerSelection.SelectTower(null);
            towerSelection.StopBuyingTower();
        }
    }
}
