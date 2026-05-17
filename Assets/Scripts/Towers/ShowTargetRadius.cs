using UnityEngine;

public class ShowTargetRadius : MonoBehaviour
{
    private float radius = 5.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        radius = this.transform.parent.GetComponent<Targetting>().range;
        this.transform.localScale = new Vector3(radius * 2, radius * 2, 1);
    }

    public void UpdateRadius(float range)
    {
        radius = range;
        this.transform.localScale = new Vector3(radius * 2, radius * 2, 1);
    }
}
