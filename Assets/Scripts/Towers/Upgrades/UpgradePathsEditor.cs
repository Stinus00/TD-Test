using UnityEngine;
using UnityEditor;
using System;
using System.Linq;

[CustomEditor(typeof(UpgradePaths))]
public class UpgradePathsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty towerType =
            serializedObject.FindProperty("towerType");

        EditorGUILayout.PropertyField(towerType, true);

        EditorGUILayout.Space();

        SerializedProperty upgradePath1 =
            serializedObject.FindProperty("upgradePath1");

        EditorGUILayout.PropertyField(upgradePath1, true);

        UpgradePaths path1 = (UpgradePaths)target;

        if (GUILayout.Button("Add Upgrade Path 1"))
        {
            GenericMenu menu = new GenericMenu();

            var types = TypeCache.GetTypesDerivedFrom<Upgrade>();

            foreach (Type type in types)
            {
                if (type.IsAbstract || type.IsGenericType)
                    continue;

                menu.AddItem(
                    new GUIContent(type.Name),
                    false,
                    () => AddUpgradePath1(path1, type)
                );
            }

            menu.ShowAsContext();
        }

        EditorGUILayout.Space();

        SerializedProperty upgradePath2 =
            serializedObject.FindProperty("upgradePath2");

        EditorGUILayout.PropertyField(upgradePath2, true);

        UpgradePaths path2 = (UpgradePaths)target;

        if (GUILayout.Button("Add Upgrade Path 2"))
        {
            GenericMenu menu = new GenericMenu();

            var types = TypeCache.GetTypesDerivedFrom<Upgrade>();

            foreach (Type type in types)
            {
                if (type.IsAbstract || type.IsGenericType)
                    continue;

                menu.AddItem(
                    new GUIContent(type.Name),
                    false,
                    () => AddUpgradePath2(path2, type)
                );
            }

            menu.ShowAsContext();
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void AddUpgradePath1(UpgradePaths paths, Type type)
    {
        Undo.RecordObject(paths, "Add Upgrade");

        var upgrade = (Upgrade)Activator.CreateInstance(type);

        paths.upgradePath1.Add(upgrade);

        EditorUtility.SetDirty(paths);
    }

    private void AddUpgradePath2(UpgradePaths paths, Type type)
    {
        Undo.RecordObject(paths, "Add Upgrade");

        var upgrade = (Upgrade)Activator.CreateInstance(type);

        paths.upgradePath2.Add(upgrade);

        EditorUtility.SetDirty(paths);
    }
}