#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

internal static class ZombieMainSceneIntegrator
{
    private const string NavMeshAssetPath = "Assets/_Project/Navigation/LightkeeperIslandNavMesh.asset";
    private const string ZombiePrefabPath = "Assets/_Project/Prefabs/Zombies/ZombieEnemy.prefab";

    [MenuItem("Tools/Zombie/Integrate Into LIGHTKEEPER Main")]
    private static void Integrate()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.path.EndsWith("LIGHTKEEPER_Main.unity"))
        {
            Debug.LogError("Open LIGHTKEEPER_Main.unity before running Zombie integration.");
            return;
        }
        if (GameObject.Find("Zombie Spawner") != null || GameObject.Find("Zombie Navigation") != null)
        {
            Debug.LogError("Zombie integration objects already exist. No changes were made.");
            return;
        }

        var playerObject = GameObject.Find("Player - Low Poly Fisher");
        var islandObject = GameObject.Find("Organic Island");
        var islandCollider = islandObject != null ? islandObject.GetComponent<MeshCollider>() : null;
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ZombiePrefabPath);
        if (playerObject == null || islandCollider == null || islandCollider.sharedMesh == null || prefab == null)
        {
            Debug.LogError("Integration prerequisites missing: player, Organic Island MeshCollider, or ZombieEnemy Prefab.");
            return;
        }

        var settings = NavMesh.GetSettingsByID(0);
        if (settings.agentTypeID != 0) settings = NavMesh.GetSettingsByID(0);
        settings.agentRadius = .34f;
        settings.agentHeight = 2f;
        settings.agentSlope = 45f;
        settings.agentClimb = .35f;
        var sources = new List<NavMeshBuildSource>
        {
            new NavMeshBuildSource
            {
                shape = NavMeshBuildSourceShape.Mesh,
                sourceObject = islandCollider.sharedMesh,
                transform = islandObject.transform.localToWorldMatrix,
                area = 0
            }
        };
        Bounds bounds = islandCollider.bounds;
        bounds.Expand(new Vector3(2f, 2f, 2f));
        var data = UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(settings, sources, bounds, Vector3.zero, Quaternion.identity);
        if (data == null)
        {
            Debug.LogError("Could not build NavMesh from Organic Island collider. No scene changes were made.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/_Project/Navigation"))
            AssetDatabase.CreateFolder("Assets/_Project", "Navigation");
        AssetDatabase.CreateAsset(data, NavMeshAssetPath);

        var navObject = new GameObject("Zombie Navigation");
        SceneManager.MoveGameObjectToScene(navObject, scene);
        var navComponent = navObject.AddComponent<ZombieSceneNavMesh>();
        var navSerialized = new SerializedObject(navComponent);
        navSerialized.FindProperty("navMeshData").objectReferenceValue = data;
        navSerialized.ApplyModifiedPropertiesWithoutUndo();

        var target = playerObject.GetComponent<ZombiePlayerTarget>();
        if (target == null) target = playerObject.AddComponent<ZombiePlayerTarget>();
        var combat = playerObject.GetComponent<PlayerZombieCombat>();
        if (combat == null) combat = playerObject.AddComponent<PlayerZombieCombat>();

        var spawnerObject = new GameObject("Zombie Spawner");
        SceneManager.MoveGameObjectToScene(spawnerObject, scene);
        var spawner = spawnerObject.AddComponent<ZombieSpawner>();
        var serialized = new SerializedObject(spawner);
        serialized.FindProperty("zombiePrefab").objectReferenceValue = prefab;
        serialized.FindProperty("player").objectReferenceValue = target.transform;
        serialized.FindProperty("islandCenter").vector3Value = islandObject.transform.position;
        serialized.FindProperty("islandExtents").vector3Value = new Vector3(bounds.extents.x, 4f, bounds.extents.z);
        serialized.FindProperty("maxAlive").intValue = 2;
        serialized.FindProperty("spawnInterval").floatValue = 60f;
        serialized.FindProperty("testCooldownOverride").boolValue = false;
        serialized.FindProperty("minPlayerDistance").floatValue = 12f;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        var navInstance = NavMesh.AddNavMeshData(data);
        bool sample = NavMesh.SamplePosition(islandObject.transform.position, out var hit, 10f, NavMesh.AllAreas);
        navInstance.Remove();
        Debug.Log($"Zombie integration saved. Island NavMesh sample={sample}, point={(sample ? hit.position.ToString() : "none")}, bounds={bounds}.");
    }
}
#endif