using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class WaypointsSpawner : EditorWindow
{
    private GameObject parentObj;
    private GameObject waypointPrefab;
    private int numberOfWaypoints = 1;
    private float spacing = 2f;

    [MenuItem("TDTools/Waypoints Spawner")]
    public static void ShowWindow()
    {
        GetWindow<WaypointsSpawner>("Waypoints Spawner");
    }

    private void OnGUI()
    {
        GUILayout.Label("Waypoint Spawner", EditorStyles.boldLabel);
        parentObj = (GameObject)EditorGUILayout.ObjectField("Parent Object", parentObj, typeof(GameObject), true);
        waypointPrefab = (GameObject)EditorGUILayout.ObjectField("Waypoint Prefab", waypointPrefab, typeof(GameObject), false);
        numberOfWaypoints = EditorGUILayout.IntField("Number of Waypoints", numberOfWaypoints);
        spacing = EditorGUILayout.FloatField("Spacing", spacing);

        if (GUILayout.Button("Spawn Waypoints"))
        {
            SpawnWaypoints();
        }
    }

    private void SpawnWaypoints()
    {
        if (waypointPrefab == null)
        {
            Debug.LogError("Please assign a waypoint prefab.");
            return;
        }

        for (int i = 0; i < numberOfWaypoints; i++)
        {
            // Create location spread out on the x-axis based on the index and spacing
            Vector3 position = new Vector3(i * spacing + 0.5f, 0.5f, -2f);
            GameObject waypoint = Instantiate(waypointPrefab, position, Quaternion.identity);

            // Add waypoint to the parent object and change name
            waypoint.transform.parent = parentObj.transform;
            List<GameObject> waypointsList = parentObj.GetComponent<Waypoints>().waypoints;
            waypointsList.Add(waypoint);
            int numberOfWaypoints = waypointsList.Count;
            waypoint.name = "Waypoint " + numberOfWaypoints; // Change name to easily keep track
            
            // Set the script as dirty so it doesn't get lost when saving the scene
            EditorUtility.SetDirty(parentObj.GetComponent<Waypoints>());
        }
    }
}