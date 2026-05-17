using UnityEngine;

public class CheckCanAfford : MonoBehaviour
{
    private PlayerStats playerStats;
    private int towerCost = 50;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStats = GameObject.Find("Player Actions").GetComponent<PlayerStats>();
        towerCost = GetComponent<BuyCardParent>().GetTowerPrice();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerStats != null)
        {
            if (playerStats.CanAfford(towerCost) && !this.gameObject.GetComponent<UnityEngine.UI.Button>().interactable)
            {
                this.gameObject.GetComponent<UnityEngine.UI.Button>().interactable = true;
            }
            else if (!playerStats.CanAfford(towerCost) && this.gameObject.GetComponent<UnityEngine.UI.Button>().interactable)
            {
                this.gameObject.GetComponent<UnityEngine.UI.Button>().interactable = false;
            }
        }
    }
}
