#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class BabyLevel1SceneBuilder
{
    private const string Root = "Assets/BabyLevel1";

    [MenuItem("Tools/Just a Normal Baby/Create Level 1 Demo Scene")]
    public static void CreateDemoScene()
    {
        Directory.CreateDirectory(Root + "/Scenes");
        Directory.CreateDirectory(Root + "/Materials");
        AssetDatabase.Refresh();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material cream = Mat("CreamFloor", new Color(0.95f, 0.88f, 0.79f));
        Material pink = Mat("PinkWalls", new Color(0.90f, 0.58f, 0.71f));
        Material rose = Mat("RoseFurniture", new Color(0.91f, 0.42f, 0.60f));
        Material white = Mat("BabyWhite", new Color(0.99f, 0.97f, 0.91f));
        Material yellow = Mat("BottleYellow", new Color(0.99f, 0.85f, 0.43f));
        Material peach = Mat("BabyPeach", new Color(0.98f, 0.78f, 0.67f));
        Material dark = Mat("EyeDark", new Color(0.16f, 0.12f, 0.15f));

        // Room: 10 x 10 with an open front for easy editor inspection.
        Cube("Floor", new Vector3(0f, -0.15f, 0f), new Vector3(10f, 0.3f, 10f), cream);
        Cube("BackWall", new Vector3(0f, 2.15f, 5f), new Vector3(10f, 4.3f, 0.3f), pink);
        Cube("LeftWall", new Vector3(-5f, 2.15f, 0f), new Vector3(0.3f, 4.3f, 10f), pink);
        Cube("RightWall", new Vector3(5f, 2.15f, 0f), new Vector3(0.3f, 4.3f, 10f), pink);
        Cube("SideTable", new Vector3(-2f, 0.45f, 1.2f), new Vector3(1.7f, 0.9f, 1.1f), rose);
        Cube("BabyCribBase", new Vector3(2f, 0.48f, 2f), new Vector3(2.4f, 0.5f, 1.6f), white);
        Cube("CribBackRail", new Vector3(2f, 1.02f, 2.8f), new Vector3(2.4f, 0.8f, 0.15f), rose);
        Cube("CribLeftRail", new Vector3(0.8f, 1.02f, 2f), new Vector3(0.15f, 0.8f, 1.6f), rose);
        Cube("CribRightRail", new Vector3(3.2f, 1.02f, 2f), new Vector3(0.15f, 0.8f, 1.6f), rose);

        // Bottle is a single root interaction target, with mesh children.
        GameObject bottle = new GameObject("MilkBottle - Press E");
        bottle.transform.position = new Vector3(-2f, 1.05f, 1.2f);
        CapsuleCollider bottleCollider = bottle.AddComponent<CapsuleCollider>();
        bottleCollider.height = 0.45f;
        bottleCollider.radius = 0.17f;
        BabyLevel1Interactable bottleInteract = bottle.AddComponent<BabyLevel1Interactable>();
        bottleInteract.kind = BabyLevel1Interactable.Kind.MilkBottle;
        BottleVisual(bottle.transform, white, yellow);

        // Baby is static in this minimal first level.
        GameObject baby = new GameObject("Baby - Press E to Feed");
        baby.transform.position = new Vector3(2f, 1.07f, 2f);
        SphereCollider babyCollider = baby.AddComponent<SphereCollider>();
        babyCollider.radius = 0.45f;
        BabyLevel1Interactable babyInteract = baby.AddComponent<BabyLevel1Interactable>();
        babyInteract.kind = BabyLevel1Interactable.Kind.Baby;
        Sphere("BabyHead", baby.transform, Vector3.zero, new Vector3(0.80f, 0.78f, 0.78f), peach);
        Sphere("BabyBody", baby.transform, new Vector3(0, -0.29f, -0.05f), new Vector3(0.62f, 0.48f, 0.54f), white);
        Sphere("BabyEyeL", baby.transform, new Vector3(-0.16f, 0.10f, -0.36f), Vector3.one * 0.085f, dark);
        Sphere("BabyEyeR", baby.transform, new Vector3(0.16f, 0.10f, -0.36f), Vector3.one * 0.085f, dark);

        // Character Controller + camera + visible held bottle.
        GameObject player = new GameObject("Player - WASD / Mouse");
        player.transform.position = new Vector3(0f, 0.05f, -2.8f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.7f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0, 0.85f, 0);
        cc.stepOffset = 0.25f;
        GameObject cameraObj = new GameObject("Main Camera");
        cameraObj.tag = "MainCamera";
        cameraObj.transform.SetParent(player.transform, false);
        cameraObj.transform.localPosition = new Vector3(0f, 1.5f, 0f);
        Camera camera = cameraObj.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        cameraObj.AddComponent<AudioListener>();
        BabyLevel1Player controller = player.AddComponent<BabyLevel1Player>();
        controller.cameraPivot = cameraObj.transform;

        GameObject heldBottle = new GameObject("HeldMilkBottle - hidden until pickup");
        heldBottle.transform.SetParent(cameraObj.transform, false);
        heldBottle.transform.localPosition = new Vector3(0.32f, -0.30f, 0.72f);
        heldBottle.transform.localRotation = Quaternion.Euler(-10f, 0f, -15f);
        heldBottle.transform.localScale = Vector3.one * 0.8f;
        BottleVisual(heldBottle.transform, white, yellow);
        heldBottle.SetActive(false);

        GameObject managerObj = new GameObject("BabyLevel1Game - Task Manager");
        BabyLevel1Game game = managerObj.AddComponent<BabyLevel1Game>();
        game.playerCamera = camera;
        game.heldBottle = heldBottle;
        game.interactionDistance = 3f;

        GameObject sunObj = new GameObject("Directional Light");
        Light light = sunObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.5f;
        sunObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        RenderSettings.ambientLight = new Color(.75f, .73f, .75f);

        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), Root + "/Scenes/BabyLevel1.unity");
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = player;
        EditorGUIUtility.PingObject(player);
        Debug.Log("Baby Level 1 created! Open Assets/BabyLevel1/Scenes/BabyLevel1.unity and press Play. Move: WASD, look: Mouse, interact: E.");
        EditorUtility.DisplayDialog("Just a Normal Baby", "Level 1 demo scene created at Assets/BabyLevel1/Scenes/BabyLevel1.unity. Press Play to test!", "OK");
    }

    private static Material Mat(string name, Color color)
    {
        string path = Root + "/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        material = new Material(shader) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static GameObject Cube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.position = position;
        cube.transform.localScale = scale;
        cube.GetComponent<Renderer>().sharedMaterial = material;
        return cube;
    }

    private static void Sphere(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = name;
        ball.transform.SetParent(parent, false);
        ball.transform.localPosition = position;
        ball.transform.localScale = scale;
        ball.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(ball.GetComponent<Collider>());
    }

    private static void BottleVisual(Transform parent, Material body, Material lid)
    {
        GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseObj.name = "BottleBody";
        baseObj.transform.SetParent(parent, false);
        baseObj.transform.localPosition = Vector3.zero;
        baseObj.transform.localScale = new Vector3(0.28f, 0.16f, 0.28f);
        baseObj.GetComponent<Renderer>().sharedMaterial = body;
        Object.DestroyImmediate(baseObj.GetComponent<Collider>());
        GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cap.name = "BottleCap";
        cap.transform.SetParent(parent, false);
        cap.transform.localPosition = new Vector3(0, 0.20f, 0);
        cap.transform.localScale = new Vector3(0.24f, 0.06f, 0.24f);
        cap.GetComponent<Renderer>().sharedMaterial = lid;
        Object.DestroyImmediate(cap.GetComponent<Collider>());
    }
}
#endif
