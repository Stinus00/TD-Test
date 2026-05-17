using UnityEngine;

[System.Serializable]
public class Upgrade
{
    [SerializeField]
    private string name = "Test";
    [SerializeField]
    private string description = "Test Description";
    [SerializeField]
    private int cost = 20;
    [SerializeField]
    private Sprite sprite;
    
    private void Initialize(string name, string description, int cost) {
        this.name = name;
        this.description = description;
        this.cost = cost;
    }

}
