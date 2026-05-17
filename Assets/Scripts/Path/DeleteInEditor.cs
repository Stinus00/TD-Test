using UnityEngine;

[ExecuteInEditMode]
public class DeleteInEditor : MonoBehaviour
{
    private void OnDestroy()
    {
        Debug.Log("destroyed " + this.gameObject.name);
        if (Time.frameCount != 0 && Time.renderedFrameCount != 0)//not loading scene
        {
            this.transform.parent.GetComponent<Waypoints>().waypoints.Remove(this.gameObject);
        }
    }
}
