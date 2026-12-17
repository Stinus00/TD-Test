using System.Collections;
using UnityEngine;

public class ShowExplosionRadius : MonoBehaviour
{
    private float radius = 5.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(DestroySelf());
    }

    IEnumerator DestroySelf()
    {
        yield return new WaitForSeconds(0.25f);
        Destroy(gameObject);
    }

    public void UpdateRadius(float range)
    {
        radius = range;
        this.transform.localScale = new Vector3(radius * 2, radius * 2, 1);
    }
}
