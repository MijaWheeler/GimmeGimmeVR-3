using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public static class HomeGoodsStoreSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/HomeGoodsStore.unity";
    private const string MaterialFolder = "Assets/StoreMaterials";
    private const string ShelfPath = "Assets/LowPolyMetalRack/Prefabs/BoardShelf D.prefab";
    private const string RigPath = "Assets/Samples/XR Interaction Toolkit/3.6.1/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";

    [MenuItem("GimmeGimme/Create Home Goods Store Scene")]
    public static void CreateScene()
    {
        EnsureMaterialFolder();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.7f, 0.7f, 0.7f);
        RenderSettings.fog = false;
        Physics.gravity = new Vector3(0f, -9.81f, 0f);

        Material floorMaterial = CreateMaterial(
            "StoreFloor.mat",
            new Color(0.62f, 0.62f, 0.60f));
        Material wallMaterial = CreateMaterial(
            "StoreWalls.mat",
            new Color(0.78f, 0.78f, 0.75f));

        CreateFixedCube("Floor", new Vector3(0f, -0.1f, 0f), new Vector3(12f, 0.2f, 12f), floorMaterial);
        CreateFixedCube("Back Wall", new Vector3(0f, 2f, 5.9f), new Vector3(12f, 4f, 0.2f), wallMaterial);
        CreateFixedCube("Left Wall", new Vector3(-5.9f, 2f, 0f), new Vector3(0.2f, 4f, 12f), wallMaterial);
        CreateFixedCube("Right Wall", new Vector3(5.9f, 2f, 0f), new Vector3(0.2f, 4f, 12f), wallMaterial);

        CreateLighting();
        XRInteractionManager interactionManager = new GameObject("XR Interaction Manager")
            .AddComponent<XRInteractionManager>();
        GameObject rigPrefab = LoadPrefab(RigPath);
        GameObject rig = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab, scene);
        rig.name = "XR Origin (Store)";
        rig.transform.SetPositionAndRotation(new Vector3(0f, 0f, -3.8f), Quaternion.identity);
        Camera rigCamera = rig.GetComponentInChildren<Camera>(true);
        if (rigCamera == null)
            throw new InvalidOperationException("The XR Origin prefab does not contain a camera.");

        XRStoreBoundary boundary = rig.AddComponent<XRStoreBoundary>();
        boundary.SetTrackedHead(rigCamera.transform);

        GameObject shelfPrefab = LoadPrefab(ShelfPath);
        CreateShelf(shelfPrefab, scene, "Board Shelf D - Left", new Vector3(-3.8f, 0f, 0.7f), Quaternion.Euler(0f, 90f, 0f));
        CreateShelf(shelfPrefab, scene, "Board Shelf D - Center", new Vector3(0f, 0f, 3.65f), Quaternion.Euler(0f, 180f, 0f));
        CreateShelf(shelfPrefab, scene, "Board Shelf D - Right", new Vector3(3.8f, 0f, 0.7f), Quaternion.Euler(0f, -90f, 0f));

        CreateProduct(
            scene,
            "Fish",
            "Assets/ithappy/Food_Free/Prefabs/Fish_004.prefab",
            new Vector3(0f, 0f, 3.55f),
            1.48f,
            0.32f,
            0.25f);
        CreateProduct(
            scene,
            "Coffee",
            "Assets/ithappy/Food_Free/Prefabs/Coffee_005.prefab",
            new Vector3(0f, 0f, 3.55f),
            0.98f,
            0.20f,
            0.25f);
        CreateProduct(
            scene,
            "Egg",
            "Assets/ithappy/Food_Free/Prefabs/Egg_001.prefab",
            new Vector3(0f, 0f, 3.55f),
            0.53f,
            0.15f,
            0.25f);
        CreateProduct(
            scene,
            "Pepper",
            "Assets/ithappy/Food_Free/Prefabs/Pepper_003.prefab",
            new Vector3(0f, 0f, 3.55f),
            0.08f,
            0.18f,
            0.25f);

        SaveAndEnableBuildScene(scene);
    }

    private static void EnsureMaterialFolder()
    {
        if (!AssetDatabase.IsValidFolder(MaterialFolder))
            AssetDatabase.CreateFolder("Assets", "StoreMaterials");
    }

    private static Material CreateMaterial(string fileName, Color color)
    {
        string path = MaterialFolder + "/" + fileName;
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            if (shader == null)
                throw new InvalidOperationException("Could not find a supported material shader.");

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.15f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static GameObject CreateFixedCube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetPositionAndRotation(position, Quaternion.identity);
        cube.transform.localScale = scale;
        cube.GetComponent<MeshRenderer>().sharedMaterial = material;
        MeshRenderer renderer = cube.GetComponent<MeshRenderer>();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        GameObjectUtility.SetStaticEditorFlags(
            cube,
            StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
        return cube;
    }

    private static void CreateLighting()
    {
        GameObject lightObject = new GameObject("Store Lighting");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.96f, 0.9f);
        light.intensity = 1.1f;
        light.shadows = LightShadows.None;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static void CreateShelf(GameObject prefab, Scene scene, string name, Vector3 position, Quaternion rotation)
    {
        GameObject shelf = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        shelf.name = name;
        shelf.transform.SetPositionAndRotation(position, rotation);
        StaticEditorFlags flags =
            StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
        foreach (Transform child in shelf.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.SetStaticEditorFlags(child.gameObject, flags);

            MeshFilter meshFilter = child.GetComponent<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null || child.GetComponent<Collider>() != null)
                continue;

            MeshCollider collider = child.gameObject.AddComponent<MeshCollider>();
            collider.sharedMesh = meshFilter.sharedMesh;
        }
    }

    private static void CreateProduct(
        Scene scene,
        string name,
        string prefabPath,
        Vector3 targetBoundsCenter,
        float boardTop,
        float desiredMaximumSize,
        float mass)
    {
        GameObject product = (GameObject)PrefabUtility.InstantiatePrefab(LoadPrefab(prefabPath), scene);
        product.name = name;
        product.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

        Bounds bounds = GetRendererBounds(product);
        float sourceMaximumSize = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        if (sourceMaximumSize <= 0f)
            throw new InvalidOperationException(name + " prefab has no visible mesh bounds.");

        product.transform.localScale = Vector3.one * (desiredMaximumSize / sourceMaximumSize);
        bounds = GetRendererBounds(product);
        Vector3 localBoundsCenter = bounds.center - product.transform.position;
        Vector3 localBoundsMinimum = bounds.min - product.transform.position;
        product.transform.position = new Vector3(
            targetBoundsCenter.x - localBoundsCenter.x,
            boardTop - localBoundsMinimum.y,
            targetBoundsCenter.z - localBoundsCenter.z);

        BoxCollider collider = product.AddComponent<BoxCollider>();
        bounds = GetRendererBounds(product);
        collider.center = product.transform.InverseTransformPoint(bounds.center);
        collider.size = bounds.size / product.transform.lossyScale.x;

        Rigidbody body = product.AddComponent<Rigidbody>();
        body.mass = mass;
        body.useGravity = true;
        body.isKinematic = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        XRGrabInteractable interactable = product.AddComponent<XRGrabInteractable>();
        interactable.throwOnDetach = true;
    }

    private static Bounds GetRendererBounds(GameObject root)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return new Bounds(root.transform.position, Vector3.zero);

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    private static GameObject LoadPrefab(string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
            throw new InvalidOperationException("Required prefab not found: " + path);
        return prefab;
    }

    private static void SaveAndEnableBuildScene(Scene scene)
    {
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new InvalidOperationException("Could not save " + ScenePath);

        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (buildScene.path != ScenePath)
                buildScenes.Add(buildScene);
        }

        EditorBuildSettings.scenes = buildScenes.ToArray();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Created HomeGoodsStore scene with static store fixtures and four ray-grabbable products.");
    }
}
