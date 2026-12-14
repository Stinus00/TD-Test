using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem.Interactions;

public class AddNewTower2 : EditorWindow
{
    private GameObject bulletPrefab;

    private float bulletDamage = 5.0f;
    private float bulletLifetime = 2.0f;
    private float bulletSpeed = 5.0f;
    private int bulletPierce = 1;

    private string towerName;
    private TowerType towerType = TowerType.Basic;
    private Sprite towerSprite;

    private float towerRange = 3.0f;
    private float towerFireRate = 1.0f;
    private int towerCost = 5;

    // Energy
    private int towerEnergyGeneration = 10;

    // Spawner
    private float towerSpawnRate = 10.0f;

    [MenuItem("TDTools/Add New Tower 2")]
    public static void ShowWindow()
    {
        Debug.Log("test");
        GetWindow<AddNewTower2>("Add New Tower 2");
    }

    private void OnEnable()
    {
        towerSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprites/Square.png");
    }

    private void OnGUI()
    {
        Sprite defaultSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprites/Square.png");
        GameObject defaultBulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Towers/Bullets/Bullet.prefab");

        GUILayout.Label("Tower Properties", EditorStyles.boldLabel);
        towerName = EditorGUILayout.TextField("Tower Name", towerName);
        towerType = (TowerType)EditorGUILayout.EnumPopup("Tower Type", towerType);

        towerSprite = (Sprite)EditorGUILayout.ObjectField("Tower Sprite", towerSprite, typeof(Sprite), false);
        towerCost = EditorGUILayout.IntField("Tower Cost", towerCost);

        GUILayout.Space(10);
        switch(towerType) {
            case TowerType.Spawner:
                GUILayout.Label("Spawner Properties", EditorStyles.boldLabel);
                bulletPrefab = (GameObject)EditorGUILayout.ObjectField("Spawned Unit Prefab", defaultBulletPrefab, typeof(GameObject), false);
                bulletDamage = EditorGUILayout.FloatField("Spawned Unit Health", bulletDamage);
                bulletSpeed = EditorGUILayout.FloatField("Spawned Unit Speed", bulletSpeed);
                bulletPierce = EditorGUILayout.IntField("Spawned Unit Pierce", bulletPierce);
                towerSpawnRate = EditorGUILayout.FloatField("Spawn Rate", towerSpawnRate);
                break;
            case TowerType.Basic:
                GUILayout.Label("Bullet Properties", EditorStyles.boldLabel);
                bulletPrefab = (GameObject)EditorGUILayout.ObjectField("Bullet Prefab", defaultBulletPrefab, typeof(GameObject), false);
                bulletDamage = EditorGUILayout.FloatField("Bullet Damage", bulletDamage);
                bulletLifetime = EditorGUILayout.FloatField("Bullet Lifetime", bulletLifetime);
                bulletSpeed = EditorGUILayout.FloatField("Bullet Speed", bulletSpeed);
                bulletPierce = EditorGUILayout.IntField("Bullet Pierce", bulletPierce);
                towerRange = EditorGUILayout.FloatField("Tower Range", towerRange);
                towerFireRate = EditorGUILayout.FloatField("Fire Rate", towerFireRate);
            break;
            case TowerType.Support:
                GUILayout.Label("Support Properties", EditorStyles.boldLabel);
                // Buff thingies
                break;
            case TowerType.Energy:
                GUILayout.Label("Energy Properties", EditorStyles.boldLabel);
                towerEnergyGeneration = EditorGUILayout.IntField("Energy Generation", towerEnergyGeneration);
                break;

        }

        if (GUILayout.Button("Create New Tower"))
        {
            CreateNewTower();
        }
    }

    private void OnInspectorUpdate()
    {
        Repaint();
    }

    private void CreateNewTower()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("Bullet prefab is not assigned.");
            return;
        }
        if (string.IsNullOrEmpty(towerName))
        {
            Debug.LogError("Tower name cannot be empty.");
            return;
        }
        if (towerSprite == null)
        {
            Debug.LogError("Tower sprite is not assigned.");
            return;
        }

        // Create the tower at a default position
        Vector3 position = new Vector3(0, 0, 0);

        GameObject tower = new GameObject(towerName);
        tower.transform.position = position;

        SpriteRenderer renderer = tower.AddComponent<SpriteRenderer>();
        renderer.sprite = towerSprite;

        switch(towerType)
        {
            case TowerType.Spawner:
                Spawning spawner = tower.AddComponent<Spawning>();
                spawner.spawnRate = towerSpawnRate;
                spawner.spawnPrefab = bulletPrefab;
                spawner.spawnHealth = bulletDamage;
                spawner.spawnSpeed = bulletSpeed;
                towerRange = 1;
                break;
            case TowerType.Basic:
                Targetting targeting = tower.AddComponent<Targetting>();
                targeting.range = towerRange;

                Shooting shooting = tower.AddComponent<Shooting>();
                shooting.shootInterval = towerFireRate;
                shooting.bulletPrefab = bulletPrefab;
                shooting.bulletDamage = bulletDamage;
                shooting.bulletLifetime = bulletLifetime;
                shooting.bulletSpeed = bulletSpeed;
                shooting.bulletPierce = bulletPierce;
                break;
            case TowerType.Support:
                // Support Thingies
                towerRange = 1;
                break;
            case TowerType.Energy:
                EnergyGenerator energyGenerator = tower.AddComponent<EnergyGenerator>();
                energyGenerator.energyGeneration = towerEnergyGeneration;
                towerRange = 1;
                // Energy Thingies
                break;
        }

        Placement placement = tower.AddComponent<Placement>();
        placement.cost = towerCost;

        tower.AddComponent<SelectTower>();

        tower.AddComponent<BoxCollider2D>();

        // Add Range Display
        GameObject rangeDisplay = new GameObject("Radius");
        rangeDisplay.transform.parent = tower.transform;
        rangeDisplay.transform.localPosition = Vector3.zero;

        SpriteRenderer rangeRenderer = rangeDisplay.AddComponent<SpriteRenderer>();
        rangeRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprites/Circle.png");
        rangeRenderer.color = new Color(1, 0, 0, 0.094f);

        rangeDisplay.transform.localScale = new Vector3(towerRange * 2, towerRange * 2, 1);

        rangeDisplay.AddComponent<ShowTargetRadius>();

        rangeDisplay.SetActive(false);

        // Save the tower as a prefab
        string prefabPath = $"Assets/Resources/Towers/{towerName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(tower, prefabPath);

        // Clean up the tower object in the scene
        DestroyImmediate(tower);

        // Create Preview Based on the new prefab
        GameObject preview = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
        preview.transform.position = new Vector3(0, 0, 0);
        preview.name = $"{towerName} Preview";

        switch(towerType)
        {
            case TowerType.Spawner:
                preview.GetComponent<Spawning>().enabled = false;
                break;
            case TowerType.Basic:
                preview.GetComponent<Targetting>().enabled = false;
                preview.GetComponent<Shooting>().enabled = false;
                break;
            case TowerType.Support:
                // Support thingies
                break;
            case TowerType.Energy:
                preview.GetComponent<EnergyGenerator>().enabled = false;
                break;
        }

        preview.GetComponent<Placement>().enabled = false;
        preview.GetComponent<BoxCollider2D>().enabled = false;

        preview.transform.GetChild(0).gameObject.SetActive(true); // Disable range display for preview
        preview.transform.GetChild(0).gameObject.GetComponent<ShowTargetRadius>().enabled = false;

        string previewPath = $"Assets/Resources/Towers/Previews/{towerName} Preview.prefab";
        PrefabUtility.SaveAsPrefabAsset(preview, previewPath);

        // Clean up the temporary tower object
        DestroyImmediate(preview);

        GameObject buyCard = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Buy Card.prefab"));
        GameObject towerPrefab = Resources.Load<GameObject>($"Towers/{towerName}");

        BuyCardParent buyCardParent = buyCard.GetComponent<BuyCardParent>();
        buyCardParent.SetTowerPrefab(
            towerPrefab
        );

        string buyCardPath = $"Assets/Prefabs/Buy Cards/BC - {towerName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(buyCard, buyCardPath);

        // Clean up the buycard in the scene
        DestroyImmediate(buyCard);

        Debug.Log($"New tower '{towerName}' created and saved as prefab at {prefabPath}");
    }
}

// public enum TowerType
// {
//     Basic,
//     Spawner,
//     Support,
//     Energy,
// }