// AI-generated
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Procedural first-pass environment generator for LIGHTKEEPER.
/// Run from Unity: LIGHTKEEPER > Build Improved Island.
/// World footprint remains approximately 40 x 40 units (10 x 10 design cells).
/// </summary>
public static class IslandSceneBuilder
{
    private const float IslandRadius = 20f;
    private const int IslandSegments = 96;
    private const int IslandRings = 12;
    private const float WaterSize = 120f;

    private static Material grass;
    private static Material grassLight;
    private static Material sand;
    private static Material cliff;
    private static Material water;
    private static Material wood;
    private static Material darkWood;
    private static Material stone;
    private static Material white;
    private static Material red;
    private static Material glass;
    private static Material leavesDark;
    private static Material leavesLight;
    private static Material leavesOlive;
    private static Material shirt;
    private static Material trousers;
    private static Material skin;
    private static Material shoes;
    private static Material flame;

    [MenuItem("LIGHTKEEPER/Build Improved Island")]
    public static void BuildImprovedIsland()
    {
        EnsureFolders();
        CreateMaterials();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject world = new GameObject("LIGHTKEEPER World");
        Transform environment = NewGroup("Environment", world.transform);
        Transform buildings = NewGroup("Buildings", world.transform);
        Transform vegetation = NewGroup("Vegetation", world.transform);
        Transform props = NewGroup("Props", world.transform);
        Transform lighting = NewGroup("Lighting", world.transform);

        BuildWater(environment);
        BuildIsland(environment);
        BuildLighthouse(buildings);
        BuildDock(buildings);
        BuildCampfire(props);
        BuildTrees(vegetation);
        BuildPlayer(props);
        BuildLighting(lighting);
        BuildCamera();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/LIGHTKEEPER_Main.unity");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("LIGHTKEEPER improved island generated. Check the Console for errors.");
        EditorUtility.DisplayDialog(
            "LIGHTKEEPER",
            "Improved island generated. Inspect the scene and Console before committing.",
            "OK"
        );
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Project"))
            AssetDatabase.CreateFolder("Assets", "_Project");
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Materials"))
            AssetDatabase.CreateFolder("Assets/_Project", "Materials");
    }

    private static Transform NewGroup(string name, Transform parent)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent, false);
        return group.transform;
    }

    private static Material MakeMaterial(string fileName, Color color, float smoothness = 0.15f, bool emission = false)
    {
        string path = "Assets/_Project/Materials/" + fileName + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        material.name = fileName;
        material.color = color;
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (emission)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.8f);
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void CreateMaterials()
    {
        grass = MakeMaterial("IslandGrass", new Color(0.34f, 0.49f, 0.29f));
        grassLight = MakeMaterial("IslandGrassLight", new Color(0.43f, 0.57f, 0.33f));
        sand = MakeMaterial("WarmSand", new Color(0.72f, 0.62f, 0.42f));
        cliff = MakeMaterial("IslandCliff", new Color(0.39f, 0.34f, 0.27f));
        water = MakeMaterial("OceanWater", new Color(0.16f, 0.39f, 0.48f), 0.48f);
        wood = MakeMaterial("NaturalWood", new Color(0.37f, 0.22f, 0.13f));
        darkWood = MakeMaterial("DarkWood", new Color(0.20f, 0.12f, 0.08f));
        stone = MakeMaterial("LighthouseStone", new Color(0.68f, 0.67f, 0.58f));
        white = MakeMaterial("LighthouseWhite", new Color(0.88f, 0.85f, 0.75f));
        red = MakeMaterial("LighthouseRed", new Color(0.55f, 0.16f, 0.14f));
        glass = MakeMaterial("LanternGlass", new Color(0.32f, 0.62f, 0.72f), 0.85f, true);
        leavesDark = MakeMaterial("ForestLeavesDark", new Color(0.16f, 0.31f, 0.19f));
        leavesLight = MakeMaterial("ForestLeavesLight", new Color(0.31f, 0.46f, 0.24f));
        leavesOlive = MakeMaterial("ForestLeavesOlive", new Color(0.43f, 0.47f, 0.22f));
        shirt = MakeMaterial("PlayerJacket", new Color(0.72f, 0.68f, 0.55f));
        trousers = MakeMaterial("PlayerTrousers", new Color(0.16f, 0.19f, 0.20f));
        skin = MakeMaterial("PlayerSkin", new Color(0.72f, 0.49f, 0.34f));
        shoes = MakeMaterial("PlayerShoes", new Color(0.20f, 0.13f, 0.09f));
        flame = MakeMaterial("FireGlow", new Color(1f, 0.34f, 0.06f), 0.1f, true);
    }

    private static float EdgeRadius(float angle)
    {
        float variation =
            1f
            + 0.055f * Mathf.Sin(angle * 3f + 0.6f)
            + 0.035f * Mathf.Sin(angle * 5f + 1.8f)
            + 0.022f * Mathf.Sin(angle * 9f + 0.2f);
        return IslandRadius * variation;
    }

    private static Vector3 IslandPoint(float angle, float radius, float y)
    {
        float edge = EdgeRadius(angle);
        float r = radius * edge;
        float x = Mathf.Cos(angle) * r;
        float z = Mathf.Sin(angle) * r;
        float gentleHeight = 0.10f * Mathf.Sin(x * 0.34f) + 0.08f * Mathf.Cos(z * 0.29f);
        return new Vector3(x, y + gentleHeight * radius, z);
    }

    private static Mesh BuildRadialMesh(float innerRadius, float outerRadius, float baseY, bool sideSkirt)
    {
        int rings = sideSkirt ? IslandRings + 1 : IslandRings;
        int verticesPerRing = IslandSegments;
        int extra = sideSkirt ? IslandSegments : 0;
        Vector3[] vertices = new Vector3[rings * verticesPerRing + extra];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[(rings - 1) * IslandSegments * 6 + (sideSkirt ? IslandSegments * 6 : 0)];

        for (int ring = 0; ring < rings; ring++)
        {
            float t = ring / (float)(rings - 1);
            float radius = Mathf.Lerp(innerRadius, outerRadius, t);
            for (int i = 0; i < IslandSegments; i++)
            {
                float angle = i * Mathf.PI * 2f / IslandSegments;
                int index = ring * verticesPerRing + i;
                vertices[index] = IslandPoint(angle, radius, baseY);
                uvs[index] = new Vector2(0.5f + vertices[index].x / 45f, 0.5f + vertices[index].z / 45f);
            }
        }

        int tri = 0;
        for (int ring = 0; ring < rings - 1; ring++)
        {
            for (int i = 0; i < IslandSegments; i++)
            {
                int next = (i + 1) % IslandSegments;
                int a = ring * verticesPerRing + i;
                int b = ring * verticesPerRing + next;
                int c = (ring + 1) * verticesPerRing + i;
                int d = (ring + 1) * verticesPerRing + next;
                triangles[tri++] = a; triangles[tri++] = b; triangles[tri++] = c;
                triangles[tri++] = b; triangles[tri++] = d; triangles[tri++] = c;
            }
        }

        if (sideSkirt)
        {
            int lowerStart = rings * verticesPerRing;
            for (int i = 0; i < IslandSegments; i++)
            {
                float angle = i * Mathf.PI * 2f / IslandSegments;
                Vector3 p = IslandPoint(angle, outerRadius, baseY);
                vertices[lowerStart + i] = new Vector3(p.x * 0.985f, -1.15f, p.z * 0.985f);
                uvs[lowerStart + i] = uvs[(rings - 1) * verticesPerRing + i];

                int next = (i + 1) % IslandSegments;
                int topA = (rings - 1) * verticesPerRing + i;
                int topB = (rings - 1) * verticesPerRing + next;
                int lowA = lowerStart + i;
                int lowB = lowerStart + next;
                triangles[tri++] = topA; triangles[tri++] = lowA; triangles[tri++] = topB;
                triangles[tri++] = topB; triangles[tri++] = lowA; triangles[tri++] = lowB;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = sideSkirt ? "Irregular Island Mesh" : "Island Surface Mesh";
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }


    private static Mesh SaveMeshAsset(Mesh mesh, string path)
    {
        if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null)
            AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        return AssetDatabase.LoadAssetAtPath<Mesh>(path);
    }

    private static void BuildIsland(Transform parent)
    {
        GameObject land = new GameObject("Organic Island");
        land.transform.SetParent(parent, false);
        MeshFilter filter = land.AddComponent<MeshFilter>();
        MeshRenderer renderer = land.AddComponent<MeshRenderer>();
        MeshCollider collider = land.AddComponent<MeshCollider>();
        Mesh mesh = SaveMeshAsset(BuildRadialMesh(0f, 1f, 0f, true),
            "Assets/_Project/IslandMesh.asset");
        filter.sharedMesh = mesh;
        renderer.sharedMaterial = grass;
        collider.sharedMesh = mesh;

        GameObject beach = new GameObject("Irregular Sandy Shore");
        beach.transform.SetParent(parent, false);
        beach.AddComponent<MeshFilter>().sharedMesh = SaveMeshAsset(
            BuildRadialMesh(0.91f, 1.015f, -0.035f, false),
            "Assets/_Project/ShoreMesh.asset");
        beach.AddComponent<MeshRenderer>().sharedMaterial = sand;

        // A few broad, low-poly rock formations around the outer coast.
        System.Random random = new System.Random(128);
        for (int i = 0; i < 12; i++)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            Vector3 p = IslandPoint(angle, 0.94f, 0.08f);
            GameObject rock = CreatePrimitive(PrimitiveType.Sphere, "Coastal Rock", p,
                new Vector3(0.8f + (float)random.NextDouble(), 0.45f + (float)random.NextDouble() * 0.4f, 0.8f),
                cliff, parent);
            rock.transform.rotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
        }
    }

    private static void BuildWater(Transform parent)
    {
        int segments = 72;
        float half = WaterSize * 0.5f;
        Vector3[] vertices = new Vector3[(segments + 1) * (segments + 1)];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[segments * segments * 6];

        for (int z = 0; z <= segments; z++)
        {
            for (int x = 0; x <= segments; x++)
            {
                float px = -half + WaterSize * x / segments;
                float pz = -half + WaterSize * z / segments;
                float wave = 0.055f * Mathf.Sin(px * 0.42f + pz * 0.18f)
                           + 0.035f * Mathf.Cos(pz * 0.36f - px * 0.13f);
                int index = z * (segments + 1) + x;
                vertices[index] = new Vector3(px, -0.48f + wave, pz);
                uvs[index] = new Vector2(x / (float)segments, z / (float)segments);
            }
        }

        int t = 0;
        for (int z = 0; z < segments; z++)
        {
            for (int x = 0; x < segments; x++)
            {
                int a = z * (segments + 1) + x;
                int b = a + 1;
                int c = a + segments + 1;
                int d = c + 1;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "Faceted Ocean Surface";
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GameObject ocean = new GameObject("Low Poly Ocean");
        ocean.transform.SetParent(parent, false);
        ocean.AddComponent<MeshFilter>().sharedMesh = SaveMeshAsset(mesh, "Assets/_Project/OceanMesh.asset");
        ocean.AddComponent<MeshRenderer>().sharedMaterial = water;
    }

    private static GameObject CreatePrimitive(PrimitiveType type, string name, Vector3 position,
        Vector3 scale, Material material, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        return obj;
    }

    private static void CreateCylinder(string name, Transform parent, Vector3 position,
        float radiusBottom, float radiusTop, float height, Material material, int sides = 12)
    {
        Vector3[] vertices = new Vector3[sides * 2 + 2];
        int[] triangles = new int[sides * 12];
        float half = height * 0.5f;

        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            float x = Mathf.Cos(angle);
            float z = Mathf.Sin(angle);
            vertices[i] = new Vector3(x * radiusBottom, -half, z * radiusBottom);
            vertices[sides + i] = new Vector3(x * radiusTop, half, z * radiusTop);
        }
        int bottomCenter = sides * 2;
        int topCenter = bottomCenter + 1;
        vertices[bottomCenter] = new Vector3(0f, -half, 0f);
        vertices[topCenter] = new Vector3(0f, half, 0f);

        int t = 0;
        for (int i = 0; i < sides; i++)
        {
            int n = (i + 1) % sides;
            triangles[t++] = i; triangles[t++] = sides + i; triangles[t++] = n;
            triangles[t++] = n; triangles[t++] = sides + i; triangles[t++] = sides + n;
            triangles[t++] = bottomCenter; triangles[t++] = n; triangles[t++] = i;
            triangles[t++] = topCenter; triangles[t++] = sides + i; triangles[t++] = sides + n;
        }

        Mesh mesh = new Mesh();
        mesh.name = name + " Mesh";
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static void BuildLighthouse(Transform parent)
    {
        Transform lighthouse = NewGroup("Lighthouse - Level 1", parent);
        lighthouse.localPosition = new Vector3(-10f, 0f, -9f);

        CreatePrimitive(PrimitiveType.Cube, "Stone Foundation", new Vector3(0f, 0.28f, 0f),
            new Vector3(3.7f, 0.55f, 3.7f), stone, lighthouse);

        CreateCylinder("Tapered Lighthouse Tower", lighthouse, new Vector3(0f, 2.8f, 0f),
            1.25f, 0.82f, 5.0f, white, 14);

        CreateCylinder("Lower Red Band", lighthouse, new Vector3(0f, 1.35f, 0f),
            1.14f, 1.07f, 0.72f, red, 14);
        CreateCylinder("Upper Red Band", lighthouse, new Vector3(0f, 3.55f, 0f),
            0.99f, 0.91f, 0.62f, red, 14);

        CreateCylinder("Gallery Platform", lighthouse, new Vector3(0f, 5.35f, 0f),
            1.42f, 1.42f, 0.22f, darkWood, 16);
        CreateCylinder("Lantern Room", lighthouse, new Vector3(0f, 6.15f, 0f),
            0.86f, 0.86f, 1.35f, glass, 12);
        CreateCylinder("Lantern Base", lighthouse, new Vector3(0f, 5.55f, 0f),
            1.02f, 1.02f, 0.16f, red, 14);
        CreateCylinder("Lantern Top Rim", lighthouse, new Vector3(0f, 6.85f, 0f),
            1.03f, 1.03f, 0.16f, red, 14);
        CreateCylinder("Roof Eaves", lighthouse, new Vector3(0f, 7.02f, 0f),
            1.28f, 1.08f, 0.18f, darkWood, 14);
        CreateCylinder("Red Conical Roof", lighthouse, new Vector3(0f, 7.48f, 0f),
            1.12f, 0.08f, 0.78f, red, 14);
        CreateCylinder("Roof Finial", lighthouse, new Vector3(0f, 7.98f, 0f),
            0.10f, 0.025f, 0.42f, darkWood, 8);

        // Balcony railing: low-poly posts and a simple circular top rail.
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.PI * 2f / 16f;
            Vector3 p = new Vector3(Mathf.Cos(a) * 1.42f, 5.78f, Mathf.Sin(a) * 1.42f);
            CreateCylinder("Balcony Railing Post", lighthouse, p, 0.035f, 0.035f, 0.78f, darkWood, 6);
        }
        CreateCylinder("Balcony Outer Rail", lighthouse, new Vector3(0f, 6.17f, 0f),
            1.48f, 1.48f, 0.07f, darkWood, 20);

        CreatePrimitive(PrimitiveType.Cube, "Lighthouse Door", new Vector3(0f, 0.85f, -1.27f),
            new Vector3(0.62f, 1.15f, 0.10f), darkWood, lighthouse);

        GameObject beacon = new GameObject("Warm Beacon Light");
        beacon.transform.SetParent(lighthouse, false);
        beacon.transform.localPosition = new Vector3(0f, 6.2f, 0f);
        Light beaconLight = beacon.AddComponent<Light>();
        beaconLight.type = LightType.Point;
        beaconLight.color = new Color(1f, 0.78f, 0.43f);
        beaconLight.intensity = 3.2f;
        beaconLight.range = 15f;
    }

    private static void BuildDock(Transform parent)
    {
        Transform dock = NewGroup("Fishing Dock - Over Water", parent);
        dock.localPosition = new Vector3(17.5f, -0.05f, 0f);

        // The first part meets the island edge; the rest projects beyond the shoreline.
        for (int i = 0; i < 7; i++)
        {
            CreatePrimitive(PrimitiveType.Cube, "Dock Plank " + (i + 1),
                new Vector3(i * 1.05f, 0f, 0f), new Vector3(1.12f, 0.18f, 3.0f),
                i % 2 == 0 ? wood : darkWood, dock);
        }

        for (int x = 0; x < 4; x++)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                CreateCylinder("Dock Pile", dock,
                    new Vector3(x * 1.85f + 0.7f, -0.82f, side * 1.12f),
                    0.12f, 0.10f, 1.9f, darkWood, 8);
            }
        }

        CreatePrimitive(PrimitiveType.Cube, "Dock End Crossbeam", new Vector3(6.0f, -0.02f, 0f),
            new Vector3(0.22f, 0.22f, 3.4f), darkWood, dock);
        CreatePrimitive(PrimitiveType.Cube, "Fishing Crate", new Vector3(4.9f, 0.34f, 0.75f),
            new Vector3(0.75f, 0.65f, 0.65f), wood, dock);
        CreateCylinder("Dock Bollard", dock, new Vector3(1.0f, 0.35f, -1.05f),
            0.12f, 0.12f, 0.55f, darkWood, 8);
    }

    private static void BuildTrees(Transform parent)
    {
        System.Random random = new System.Random(42);
        int created = 0;
        int attempts = 0;

        while (created < 52 && attempts < 1200)
        {
            attempts++;
            float x = (float)(random.NextDouble() * 34.0 - 17.0);
            float z = (float)(random.NextDouble() * 34.0 - 17.0);
            float radius = Mathf.Sqrt(x * x + z * z);
            float angle = Mathf.Atan2(z, x);
            if (radius > EdgeRadius(angle) * 0.84f) continue;

            // Keep the lighthouse, dock approach and central campfire area open.
            if (Vector2.Distance(new Vector2(x, z), new Vector2(-10f, -9f)) < 4.3f) continue;
            if (x > 9f && Mathf.Abs(z) < 3.0f) continue;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(0f, 1f)) < 4.0f) continue;

            float height = 2.5f + (float)random.NextDouble() * 1.5f;
            float crown = 0.95f + (float)random.NextDouble() * 0.55f;
            Transform tree = NewGroup("Low Poly Tree " + created.ToString("00"), parent);
            tree.localPosition = new Vector3(x, 0f, z);
            tree.localRotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f,
                (float)random.NextDouble() * 7f - 3.5f);

            CreateCylinder("Angular Trunk", tree, new Vector3(0f, height * 0.42f, 0f),
                0.19f, 0.12f, height * 0.84f, wood, 7);

            Material crownMat = created % 3 == 0 ? leavesOlive :
                                created % 3 == 1 ? leavesDark : leavesLight;
            int style = created % 3;

            if (style == 0)
            {
                CreateCylinder("Lower Faceted Crown", tree, new Vector3(0f, height, 0f),
                    crown * 0.72f, 0.05f, crown * 1.45f, crownMat, 7);
                CreateCylinder("Upper Faceted Crown", tree, new Vector3(0f, height + crown * 0.72f, 0f),
                    crown * 0.52f, 0.02f, crown * 1.1f, leavesLight, 7);
            }
            else if (style == 1)
            {
                CreatePrimitive(PrimitiveType.Sphere, "Faceted Leaf Cluster A",
                    new Vector3(0f, height, 0f), new Vector3(crown * 1.45f, crown * 1.15f, crown * 1.3f),
                    crownMat, tree);
                CreatePrimitive(PrimitiveType.Sphere, "Faceted Leaf Cluster B",
                    new Vector3(crown * 0.42f, height + crown * 0.35f, -0.12f),
                    new Vector3(crown, crown, crown), leavesLight, tree);
            }
            else
            {
                CreateCylinder("Pine Lower Tier", tree, new Vector3(0f, height - 0.05f, 0f),
                    crown * 0.82f, 0.03f, crown * 1.25f, crownMat, 6);
                CreateCylinder("Pine Middle Tier", tree, new Vector3(0f, height + crown * 0.55f, 0f),
                    crown * 0.62f, 0.02f, crown * 1.05f, leavesLight, 6);
                CreateCylinder("Pine Top Tier", tree, new Vector3(0f, height + crown * 1.05f, 0f),
                    crown * 0.40f, 0.01f, crown * 0.85f, crownMat, 6);
            }
            created++;
        }
    }

    private static void BuildCampfire(Transform parent)
    {
        Transform camp = NewGroup("Campfire", parent);
        camp.localPosition = new Vector3(0f, 0f, 1f);
        CreatePrimitive(PrimitiveType.Cylinder, "Stone Fire Ring", Vector3.zero,
            new Vector3(1.25f, 0.22f, 1.25f), stone, camp);

        for (int i = 0; i < 3; i++)
        {
            GameObject log = CreatePrimitive(PrimitiveType.Cylinder, "Firewood",
                new Vector3(0f, 0.28f, 0f), new Vector3(0.15f, 0.72f, 0.15f),
                darkWood, camp);
            log.transform.localRotation = Quaternion.Euler(0f, i * 60f, 90f);
        }

        CreateCylinder("Stylized Flame", camp, new Vector3(0f, 0.72f, 0f),
            0.28f, 0.015f, 0.95f, flame, 7);

        GameObject lightObject = new GameObject("Campfire Glow");
        lightObject.transform.SetParent(camp, false);
        lightObject.transform.localPosition = new Vector3(0f, 1.0f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.43f, 0.16f);
        light.intensity = 2.0f;
        light.range = 8f;
    }

    private static void BuildPlayer(Transform parent)
    {
        Transform player = NewGroup("Player - Low Poly Fisher", parent);
        player.localPosition = new Vector3(1.8f, 0.05f, 5.0f);
        player.localRotation = Quaternion.Euler(0f, 25f, 0f);

        CreatePrimitive(PrimitiveType.Capsule, "Torso", new Vector3(0f, 1.12f, 0f),
            new Vector3(0.72f, 0.78f, 0.42f), shirt, player);
        CreatePrimitive(PrimitiveType.Sphere, "Head", new Vector3(0f, 2.08f, 0f),
            new Vector3(0.48f, 0.55f, 0.45f), skin, player);
        CreatePrimitive(PrimitiveType.Cube, "Hair", new Vector3(0f, 2.38f, -0.04f),
            new Vector3(0.50f, 0.18f, 0.47f), darkWood, player);

        CreatePrimitive(PrimitiveType.Cube, "Left Leg", new Vector3(-0.20f, 0.43f, 0f),
            new Vector3(0.22f, 0.82f, 0.28f), trousers, player);
        CreatePrimitive(PrimitiveType.Cube, "Right Leg", new Vector3(0.20f, 0.43f, 0f),
            new Vector3(0.22f, 0.82f, 0.28f), trousers, player);
        CreatePrimitive(PrimitiveType.Cube, "Left Shoe", new Vector3(-0.20f, 0.08f, 0.13f),
            new Vector3(0.28f, 0.16f, 0.45f), shoes, player);
        CreatePrimitive(PrimitiveType.Cube, "Right Shoe", new Vector3(0.20f, 0.08f, 0.13f),
            new Vector3(0.28f, 0.16f, 0.45f), shoes, player);

        GameObject leftArm = CreatePrimitive(PrimitiveType.Capsule, "Left Arm",
            new Vector3(-0.48f, 1.15f, 0f), new Vector3(0.20f, 0.62f, 0.20f), shirt, player);
        leftArm.transform.localRotation = Quaternion.Euler(0f, 0f, -12f);
        GameObject rightArm = CreatePrimitive(PrimitiveType.Capsule, "Right Arm",
            new Vector3(0.48f, 1.15f, 0f), new Vector3(0.20f, 0.62f, 0.20f), shirt, player);
        rightArm.transform.localRotation = Quaternion.Euler(0f, 0f, 12f);
    }

    private static void BuildLighting(Transform parent)
    {
        GameObject sun = new GameObject("Soft Afternoon Sun");
        sun.transform.SetParent(parent, false);
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        Light directional = sun.AddComponent<Light>();
        directional.type = LightType.Directional;
        directional.intensity = 1.15f;
        directional.color = new Color(1f, 0.88f, 0.72f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.58f, 0.61f, 0.57f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.69f, 0.76f, 0.77f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0025f;
    }

    private static void BuildCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 31f, -34f);
        cameraObject.transform.LookAt(new Vector3(0f, 1.0f, 0f));
        camera.orthographic = true;
        camera.orthographicSize = 27f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 200f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.69f, 0.78f, 0.82f);
        cameraObject.AddComponent<AudioListener>();
    }
}
