using JetBrains.Annotations;
using UnityEngine;

public class StopSelection : MonoBehaviour
{
    [SerializeField]
    private TowerSelection towerSelection;

    public void OnClick()
    {
        print("banana");
        towerSelection.SelectTower(null);
    }
}
