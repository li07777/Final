#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using JANBComplete;

public static class JANBLevel2Fixer
{
    private const string ProjectilePath = "Assets/JANBComplete/Prefabs/Projectile.prefab";
    private const string ScenePath = "Assets/JANBComplete/Scenes/JANB_Level2.unity";

    [MenuItem("Tools/Just a Normal Baby/Repair Projectile Prefab + Level 2")]
    public static void Repair()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // Load the existing Prefab and repair its broken MonoBehaviour reference.
        GameObject root = PrefabUtility.LoadPrefabContents(ProjectilePath);
        if (root == null)
        {
            EditorUtility.DisplayDialog("Missing Prefab", "Cannot locate " + ProjectilePath, "OK");
            return;
        }
        try
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            }

            JANBProjectile projectile = root.GetComponent<JANBProjectile>();
            if (projectile == null) projectile = root.AddComponent<JANBProjectile>();
            Rigidbody rb = root.GetComponent<Rigidbody>();
            if (rb == null) rb = root.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            Collider col = root.GetComponent<Collider>();
            if (col == null) col = root.AddComponent<SphereCollider>();
            col.isTrigger = false;

            PrefabUtility.SaveAsPrefabAsset(root, ProjectilePath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (GameObject go in scene.GetRootGameObjects())
        foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Training Sign")
            {
                t.rotation = Quaternion.identity;
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Repair Complete", "Projectile Prefab repaired and gravity disabled. Open Level 2 and test firing.", "OK");
    }
}
#endif
