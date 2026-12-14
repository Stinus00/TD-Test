using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuyCardParent : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public Image towerImage;

    [Header("Tower Info")]
    public GameObject towerPrefab = null;
    [Header("Tower Details (Don't edit directly, set via prefab)")]
    [SerializeField]
    private string towerName = "Tower Name";
    [SerializeField]
    private int towerPrice = 20;
    [SerializeField]
    private Sprite towerSprite = null;

    public void SetTowerInfo(string name, int price, Sprite image)
    {
        towerName = name;
        towerPrice = price;
        towerSprite = image;
    }

    public void SetTowerPrefab(GameObject prefab)
    {
        towerPrefab = prefab;
    }

    public int GetTowerPrice()
    {
        return towerPrice;
    }

    void OnValidate()
    {
        if (nameText != null)
            nameText.text = towerName;

        if (priceText != null)
            priceText.text = "$ " + towerPrice.ToString();

        if (towerImage != null)
            towerImage.sprite = towerSprite;

        if (towerPrefab != null) {
            Button button = GetComponent<Button>();
            if (button != null) {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => {
                    TowerSelection towerSelection = FindAnyObjectByType<TowerSelection>();
                    if (towerSelection != null) {
                        towerSelection.BuyTower(towerPrefab);
                    } else {
                        Debug.LogError("TowerSelection script not found in the scene.");
                    }
                });

                towerPrice = towerPrefab.GetComponent<Placement>().cost;
                towerName = towerPrefab.name;
                towerSprite = towerPrefab.GetComponent<SpriteRenderer>().sprite;

                nameText.text = towerName;
                priceText.text = "$ " + towerPrice.ToString();
                towerImage.sprite = towerSprite;

                #if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(this);
                UnityEditor.EditorUtility.SetDirty(this.gameObject.GetComponent<Button>());
                #endif

            } else {
                Debug.LogError("Button component not found on this GameObject.");
            }
        }
    }
}
