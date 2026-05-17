using UnityEngine;

public class HoverShowRange : MonoBehaviour
{
    void OnMouseEnter()
    {
        this.transform.GetChild(0).gameObject.SetActive(true);
    }

    void OnMouseExit()
    {
        this.transform.GetChild(0).gameObject.SetActive(false);
    }
}
