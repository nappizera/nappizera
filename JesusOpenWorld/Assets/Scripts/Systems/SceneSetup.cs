using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Run this once in the editor to set up the main scene automatically.
/// Attach to an empty GameObject in the scene and click "Setup Scene" in the inspector.
/// </summary>
[ExecuteAlways]
public class SceneSetup : MonoBehaviour
{
    [Header("Scene Settings")]
    public bool createTerrain = true;
    public int terrainSize = 500;
    public float terrainHeight = 50f;
    public bool createPlayer = true;
    public bool createEnemies = true;
    public bool createShop = true;
    public bool createChests = true;
    public bool createLighting = true;
    public bool bakeNavMesh = true;

    [Header("Prefabs (assign after creating)")]
    public GameObject playerPrefab;
    public GameObject centurionPrefab;
    public GameObject demonPrefab;
    public GameObject soldierPrefab;
    public GameObject magePrefab;
    public GameObject judasPrefab;
    public GameObject shopNPCAprefab;
    public GameObject chestPrefab;
    public GameObject blessingPickupPrefab;
    public GameObject energyBlastPrefab;
    public GameObject projectilePrefab;
    public GameObject enemyProjectilePrefab;

    [ContextMenu("Setup Scene")]
    public void SetupScene()
    {
        if (!Application.isEditor) return;

        Debug.Log("Iniciando setup da cena...");

        // 1. Terrain
        if (createTerrain) CreateTerrain();

        // 2. Lighting
        if (createLighting) CreateLighting();

        // 3. Player
        if (createPlayer) CreatePlayer();

        // 4. Enemies
        if (createEnemies) CreateEnemies();

        // 5. Shop NPC
        if (createShop) CreateShopNPC();

        // 6. Chests
        if (createChests) CreateChests();

        // 7. NavMesh
        if (bakeNavMesh) BakeNavMesh();

        Debug.Log("Setup da cena concluído!");
    }

    void CreateTerrain()
    {
        // Remove existing terrain
        var existingTerrain = FindObjectOfType<Terrain>();
        if (existingTerrain) DestroyImmediate(existingTerrain.gameObject);

        GameObject terrainObj = new GameObject("Terrain");
        terrainObj.transform.position = Vector3.zero;
        
        Terrain terrain = terrainObj.AddComponent<Terrain>();
        TerrainCollider terrainCollider = terrainObj.AddComponent<TerrainCollider>();
        
        TerrainData terrainData = new TerrainData();
        terrainData.size = new Vector3(terrainSize, terrainHeight, terrainSize);
        terrainData.heightmapResolution = 513;
        
        // Create basic heightmap with some hills
        float[,] heights = new float[513, 513];
        for (int x = 0; x < 513; x++)
        {
            for (int y = 0; y < 513; y++)
            {
                float nx = (float)x / 513f;
                float ny = (float)y / 513f;
                heights[x, y] = Mathf.PerlinNoise(nx * 4f, ny * 4f) * 0.3f + 
                               Mathf.PerlinNoise(nx * 8f, ny * 8f) * 0.1f;
            }
        }
        terrainData.SetHeights(0, 0, heights);
        
        // Add basic texture layers
        TerrainLayer layer1 = new TerrainLayer();
        layer1.diffuseTexture = CreateSolidTexture(Color.green);
        layer1.tileSize = new Vector2(20, 20);
        
        TerrainLayer layer2 = new TerrainLayer();
        layer2.diffuseTexture = CreateSolidTexture(new Color(0.4f, 0.3f, 0.2f));
        layer2.tileSize = new Vector2(50, 50);
        
        terrainData.terrainLayers = new TerrainLayer[] { layer1, layer2 };
        
        // Paint layers
        float[,,] alphamap = new float[terrainData.alphamapWidth, terrainData.alphamapHeight, 2];
        for (int x = 0; x < terrainData.alphamapWidth; x++)
        {
            for (int y = 0; y < terrainData.alphamapHeight; y++)
            {
                float nx = (float)x / terrainData.alphamapWidth;
                float ny = (float)y / terrainData.alphamapHeight;
                float height = heights[x * 2, y * 2]; // Approximate
                alphamap[x, y, 0] = height < 0.2f ? 1f : 0.5f; // Grass
                alphamap[x, y, 1] = height >= 0.2f ? 1f : 0.5f; // Dirt
            }
        }
        terrainData.SetAlphamaps(0, 0, alphamap);
        
        terrain.terrainData = terrainData;
        terrainCollider.terrainData = terrainData;
        
        // Save terrain data as asset
        #if UNITY_EDITOR
        UnityEditor.AssetDatabase.CreateAsset(terrainData, "Assets/TerrainData.asset");
        UnityEditor.AssetDatabase.CreateAsset(layer1, "Assets/TerrainLayer_Grass.asset");
        UnityEditor.AssetDatabase.CreateAsset(layer2, "Assets/TerrainLayer_Dirt.asset");
        #endif
    }

    Texture2D CreateSolidTexture(Color color)
    {
        Texture2D tex = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    void CreateLighting()
    {
        // Sun
        GameObject sunObj = new GameObject("Sun");
        Light sun = sunObj.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        sun.color = new Color(1f, 0.95f, 0.8f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.8f;
        sunObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Ambient
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.6f, 0.8f);
        RenderSettings.ambientEquatorColor = new Color(0.3f, 0.35f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);
        RenderSettings.ambientIntensity = 1f;

        // Fog
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.7f, 0.8f, 0.9f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.001f;

        // Skybox (procedural)
        Material skyboxMat = new Material(Shader.Find("Skybox/Procedural"));
        skyboxMat.SetFloat("_AtmosphereThickness", 1f);
        skyboxMat.SetColor("_SkyTint", new Color(0.5f, 0.7f, 1f));
        skyboxMat.SetColor("_GroundColor", new Color(0.3f, 0.3f, 0.3f));
        skyboxMat.SetFloat("_Exposure", 1.2f);
        RenderSettings.skybox = skyboxMat;
    }

    void CreatePlayer()
    {
        GameObject playerObj;
        
        if (playerPrefab != null)
        {
            playerObj = Instantiate(playerPrefab);
            playerObj.name = "Player";
        }
        else
        {
            // Create player from primitives
            playerObj = CreatePlayerFromPrimitives();
        }

        playerObj.tag = "Player";
        playerObj.layer = LayerMask.NameToLayer("Player");
        playerObj.transform.position = new Vector3(0, 5, 0);

        // Add components
        SetupPlayerComponents(playerObj);
    }

    GameObject CreatePlayerFromPrimitives()
    {
        GameObject player = new GameObject("Player");
        
        // Body (capsule)
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(player.transform);
        body.transform.localPosition = new Vector3(0, 1, 0);
        body.transform.localScale = new Vector3(0.5f, 1.2f, 0.5f);
        DestroyImmediate(body.GetComponent<CapsuleCollider>());

        // Head
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(player.transform);
        head.transform.localPosition = new Vector3(0, 2.5f, 0);
        head.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        DestroyImmediate(head.GetComponent<SphereCollider>());

        // Arms
        GameObject leftArm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        leftArm.name = "LeftArm";
        leftArm.transform.SetParent(player.transform);
        leftArm.transform.localPosition = new Vector3(-0.6f, 1.8f, 0);
        leftArm.transform.localRotation = Quaternion.Euler(0, 0, 90);
        leftArm.transform.localScale = new Vector3(0.15f, 0.6f, 0.15f);
        DestroyImmediate(leftArm.GetComponent<CapsuleCollider>());

        GameObject rightArm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        rightArm.name = "RightArm";
        rightArm.transform.SetParent(player.transform);
        rightArm.transform.localPosition = new Vector3(0.6f, 1.8f, 0);
        rightArm.transform.localRotation = Quaternion.Euler(0, 0, -90);
        rightArm.transform.localScale = new Vector3(0.15f, 0.6f, 0.15f);
        DestroyImmediate(rightArm.GetComponent<CapsuleCollider>());

        // Legs
        GameObject leftLeg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        leftLeg.name = "LeftLeg";
        leftLeg.transform.SetParent(player.transform);
        leftLeg.transform.localPosition = new Vector3(-0.2f, 0.3f, 0);
        leftLeg.transform.localScale = new Vector3(0.15f, 0.8f, 0.15f);
        DestroyImmediate(leftLeg.GetComponent<CapsuleCollider>());

        GameObject rightLeg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        rightLeg.name = "RightLeg";
        rightLeg.transform.SetParent(player.transform);
        rightLeg.transform.localPosition = new Vector3(0.2f, 0.3f, 0);
        rightLeg.transform.localScale = new Vector3(0.15f, 0.8f, 0.15f);
        DestroyImmediate(rightLeg.GetComponent<CapsuleCollider>());

        // Loincloth (starting tunic)
        GameObject loincloth = GameObject.CreatePrimitive(PrimitiveType.Cube);
        loincloth.name = "Tunic";
        loincloth.transform.SetParent(player.transform);
        loincloth.transform.localPosition = new Vector3(0, 0.8f, 0);
        loincloth.transform.localScale = new Vector3(0.6f, 0.3f, 0.4f);
        DestroyImmediate(loincloth.GetComponent<BoxCollider>());
        
        // Color it
        var mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.4f, 0.3f, 0.2f);
        loincloth.GetComponent<Renderer>().material = mat;

        // Attack point
        GameObject attackPoint = new GameObject("AttackPoint");
        attackPoint.transform.SetParent(player.transform);
        attackPoint.transform.localPosition = new Vector3(0, 1.5f, 1f);

        // Blast spawn point
        GameObject blastPoint = new GameObject("BlastSpawnPoint");
        blastPoint.transform.SetParent(player.transform);
        blastPoint.transform.localPosition = new Vector3(0, 1.5f, 1.5f);

        // Weapon hold point
        GameObject weaponPoint = new GameObject("WeaponHoldPoint");
        weaponPoint.transform.SetParent(player.transform);
        weaponPoint.transform.localPosition = new Vector3(0.4f, 1.5f, 0.5f);
        weaponPoint.transform.localRotation = Quaternion.Euler(0, 90, 0);

        // Camera
        GameObject camObj = new GameObject("PlayerCamera");
        camObj.transform.SetParent(player.transform);
        camObj.transform.localPosition = new Vector3(0, 2.3f, 0);
        Camera cam = camObj.AddComponent<Camera>();
        cam.fieldOfView = 70f;
        cam.nearClipPlane = 0.1f;

        // Audio listener
        camObj.AddComponent<AudioListener>();

        return player;
    }

    void SetupPlayerComponents(GameObject player)
    {
        // CharacterController
        var cc = player.GetComponent<CharacterController>();
        if (cc == null) cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0, 1, 0);
        cc.slopeLimit = 45f;
        cc.stepOffset = 0.3f;

        // Rigidbody (for knockback)
        var rb = player.GetComponent<Rigidbody>();
        if (rb == null) rb = player.AddComponent<Rigidbody>();
        rb.mass = 80f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        // Scripts
        player.AddComponent<PlayerController>();
        player.AddComponent<PlayerCombat>();
        player.AddComponent<PlayerHealth>();
        player.AddComponent<PlayerTunic>();
        player.AddComponent<PlayerMiracles>();

        // Setup references
        var controller = player.GetComponent<PlayerController>();
        controller.cameraTransform = player.transform.Find("PlayerCamera")?.transform;
        controller.attackPoint = player.transform.Find("AttackPoint")?.transform;
        controller.groundLayer = LayerMask.GetMask("Default", "Terrain");

        var combat = player.GetComponent<PlayerCombat>();
        combat.attackPoint = player.transform.Find("AttackPoint")?.transform;
        combat.blastSpawnPoint = player.transform.Find("BlastSpawnPoint")?.transform;
        combat.weaponHoldPoint = player.transform.Find("WeaponHoldPoint")?.transform;
        combat.enemyLayer = LayerMask.GetMask("Enemy");

        var health = player.GetComponent<PlayerHealth>();
        var tunic = player.GetComponent<PlayerTunic>();
        tunic.tunicRenderer = player.transform.Find("Tunic")?.GetComponent<Renderer>();

        // Create tunic materials
        CreateTunicMaterials(tunic);

        var miracles = player.GetComponent<PlayerMiracles>();

        // Energy blast prefab
        if (energyBlastPrefab == null)
        {
            energyBlastPrefab = CreateEnergyBlastPrefab();
        }
        combat.energyBlastPrefab = energyBlastPrefab;
    }

    void CreateTunicMaterials(PlayerTunic tunic)
    {
        tunic.tunicMaterials = new Material[7];
        Color[] colors = {
            new Color(0.4f, 0.3f, 0.2f), // 1 - Surrada
            new Color(0.5f, 0.35f, 0.25f), // 2 - Remendada
            new Color(0.6f, 0.4f, 0.3f), // 3 - Discípulo
            new Color(0.7f, 0.5f, 0.35f), // 4 - Abençoada
            new Color(0.8f, 0.7f, 0.5f), // 5 - Sagrada
            new Color(0.9f, 0.9f, 0.7f), // 6 - Celestial
            Color.white // 7 - Divina
        };

        for (int i = 0; i < 7; i++)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = colors[i];
            if (i >= 5) mat.SetFloat("_Metallic", 0.3f);
            if (i == 6) 
            {
                mat.SetFloat("_Metallic", 0.5f);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", new Color(0.5f, 0.5f, 0.3f));
            }
            tunic.tunicMaterials[i] = mat;
        }
    }

    GameObject CreateEnergyBlastPrefab()
    {
        GameObject blast = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        blast.name = "EnergyBlast";
        blast.transform.localScale = Vector3.one * 0.3f;
        DestroyImmediate(blast.GetComponent<SphereCollider>());
        
        var rb = blast.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        
        var col = blast.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.5f;

        var script = blast.AddComponent<EnergyBlast>();
        script.hitLayer = LayerMask.GetMask("Enemy");
        script.explosionRadius = 2f;

        // Visual
        Material mat = new Material(Shader.Find("Standard"));
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", Color.cyan * 3f);
        mat.color = Color.cyan;
        blast.GetComponent<Renderer>().material = mat;

        // Particle trail
        var trail = blast.AddComponent<TrailRenderer>();
        trail.time = 0.3f;
        trail.startWidth = 0.3f;
        trail.endWidth = 0f;
        trail.material = mat;

        #if UNITY_EDITOR
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(blast, "Assets/Prefabs/EnergyBlast.prefab");
        #endif

        return blast;
    }

    void CreateEnemies()
    {
        GameObject enemiesParent = new GameObject("Enemies");
        
        // Spawn points around player
        Vector3[] spawnPoints = new Vector3[]
        {
            new Vector3(20, 0, 20), new Vector3(-20, 0, 20),
            new Vector3(20, 0, -20), new Vector3(-20, 0, -20),
            new Vector3(40, 0, 0), new Vector3(-40, 0, 0),
            new Vector3(0, 0, 40), new Vector3(0, 0, -40),
            new Vector3(30, 0, 30), new Vector3(-30, 0, -30)
        };

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            EnemyType type = (EnemyType)(i % 4);
            GameObject enemy = CreateEnemy(type, spawnPoints[i]);
            enemy.transform.SetParent(enemiesParent.transform);
        }

        // Boss Judas at center far away
        GameObject judas = CreateEnemy(EnemyType.Boss, new Vector3(0, 0, 100));
        judas.name = "Judas_Iscariotes";
        judas.transform.SetParent(enemiesParent.transform);
    }

    GameObject CreateEnemy(EnemyType type, Vector3 position)
    {
        GameObject enemy = new GameObject($"Enemy_{type}");
        enemy.transform.position = position;
        enemy.layer = LayerMask.NameToLayer("Enemy");
        enemy.tag = "Enemy";

        // Body based on type
        GameObject body;
        Material mat = new Material(Shader.Find("Standard"));
        
        switch (type)
        {
            case EnemyType.Centurion:
                body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.transform.localScale = new Vector3(0.5f, 1.3f, 0.5f);
                mat.color = new Color(0.6f, 0.4f, 0.2f); // Bronze armor
                break;
            case EnemyType.Demon:
                body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.transform.localScale = new Vector3(0.6f, 1.5f, 0.6f);
                mat.color = Color.red;
                // Horns
                GameObject horn1 = GameObject.CreatePrimitive(PrimitiveType.Cone);
                horn1.transform.SetParent(body.transform);
                horn1.transform.localPosition = new Vector3(-0.15f, 0.8f, 0.1f);
                horn1.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
                GameObject horn2 = GameObject.CreatePrimitive(PrimitiveType.Cone);
                horn2.transform.SetParent(body.transform);
                horn2.transform.localPosition = new Vector3(0.15f, 0.8f, 0.1f);
                horn2.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
                break;
            case EnemyType.Soldier:
                body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.transform.localScale = new Vector3(0.5f, 1.3f, 0.5f);
                mat.color = new Color(0.3f, 0.3f, 0.5f); // Dark armor
                break;
            case EnemyType.SatanicMage:
                body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.transform.localScale = new Vector3(0.5f, 1.4f, 0.5f);
                mat.color = new Color(0.4f, 0.1f, 0.4f); // Purple robes
                break;
            case EnemyType.Boss:
                body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.transform.localScale = new Vector3(1f, 2.5f, 1f);
                mat.color = new Color(0.8f, 0.2f, 0.2f); // Red boss
                break;
            default:
                body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.transform.localScale = new Vector3(0.5f, 1.3f, 0.5f);
                mat.color = Color.gray;
                break;
        }

        body.name = "Body";
        body.transform.SetParent(enemy.transform);
        body.transform.localPosition = new Vector3(0, 1, 0);
        DestroyImmediate(body.GetComponent<CapsuleCollider>());
        body.GetComponent<Renderer>().material = mat;

        // Head
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(enemy.transform);
        head.transform.localPosition = new Vector3(0, 2.2f, 0);
        head.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        DestroyImmediate(head.GetComponent<SphereCollider>());
        head.GetComponent<Renderer>().material = mat;

        // Collider for enemy
        var col = enemy.AddComponent<CapsuleCollider>();
        col.height = 2.5f;
        col.radius = 0.4f;
        col.center = new Vector3(0, 1.2f, 0);

        // NavMeshAgent
        var agent = enemy.AddComponent<NavMeshAgent>();
        agent.speed = type == EnemyType.Boss ? 4f : 3.5f;
        agent.acceleration = 8f;
        agent.stoppingDistance = 1.5f;

        // Scripts
        var health = enemy.AddComponent<EnemyHealth>();
        health.enemyType = type;
        health.isBoss = (type == EnemyType.Boss);
        health.blessingsOnKill = type == EnemyType.Boss ? 50 : (type == EnemyType.SatanicMage ? 15 : (type == EnemyType.Demon ? 10 : 5));
        
        if (type == EnemyType.Boss)
        {
            health.maxHealth = 500f;
            health.bossName = "Judas Iscariotes";
        }
        else if (type == EnemyType.SatanicMage)
        {
            health.maxHealth = 100f;
        }
        else if (type == EnemyType.Demon)
        {
            health.maxHealth = 80f;
        }
        else if (type == EnemyType.Soldier)
        {
            health.maxHealth = 60f;
        }
        else
        {
            health.maxHealth = 50f;
        }

        var ai = enemy.AddComponent<EnemyAI>();
        ai.enemyType = type;
        ai.isBoss = (type == EnemyType.Boss);
        
        if (type == EnemyType.Boss)
        {
            ai.meleeDamage = 40f;
            ai.projectileDamage = 30f;
            ai.detectionRange = 50f;
            ai.attackRange = 3f;
        }
        else if (type == EnemyType.SatanicMage)
        {
            ai.canTeleport = true;
            ai.projectileDamage = 20f;
            ai.attackRange = 15f;
        }
        else if (type == EnemyType.Demon)
        {
            ai.projectileDamage = 15f;
            ai.attackRange = 12f;
        }
        else if (type == EnemyType.Soldier)
        {
            ai.projectileDamage = 12f;
            ai.attackRange = 20f;
        }

        // Projectile prefab for ranged enemies
        if (enemyProjectilePrefab == null)
        {
            enemyProjectilePrefab = CreateEnemyProjectilePrefab();
        }
        ai.projectilePrefab = enemyProjectilePrefab;
        
        // Fire point
        GameObject firePoint = new GameObject("FirePoint");
        firePoint.transform.SetParent(enemy.transform);
        firePoint.transform.localPosition = new Vector3(0, 2f, 0.8f);
        ai.firePoint = firePoint.transform;

        // Blessing pickup prefab
        if (blessingPickupPrefab == null)
        {
            blessingPickupPrefab = CreateBlessingPickupPrefab();
        }
        health.blessingPickupPrefab = blessingPickupPrefab;

        return enemy;
    }

    GameObject CreateEnemyProjectilePrefab()
    {
        GameObject proj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        proj.name = "EnemyProjectile";
        proj.transform.localScale = Vector3.one * 0.2f;
        DestroyImmediate(proj.GetComponent<SphereCollider>());
        
        var rb = proj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        
        var col = proj.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.3f;

        var script = proj.AddComponent<EnemyProjectile>();
        script.hitLayer = LayerMask.GetMask("Player");
        script.lifetime = 5f;

        Material mat = new Material(Shader.Find("Standard"));
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", Color.red * 2f);
        mat.color = Color.red;
        proj.GetComponent<Renderer>().material = mat;

        #if UNITY_EDITOR
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(proj, "Assets/Prefabs/EnemyProjectile.prefab");
        #endif

        return proj;
    }

    GameObject CreateBlessingPickupPrefab()
    {
        GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pickup.name = "BlessingPickup";
        pickup.transform.localScale = Vector3.one * 0.5f;
        DestroyImmediate(pickup.GetComponent<BoxCollider>());
        
        var col = pickup.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = Vector3.one * 1.5f;

        var script = pickup.AddComponent<BlessingPickup>();

        Material mat = new Material(Shader.Find("Standard"));
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", Color.yellow * 2f);
        mat.color = Color.yellow;
        pickup.GetComponent<Renderer>().material = mat;

        #if UNITY_EDITOR
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(pickup, "Assets/Prefabs/BlessingPickup.prefab");
        #endif

        return pickup;
    }

    void CreateShopNPC()
    {
        GameObject shop = new GameObject("ShopNPC");
        shop.transform.position = new Vector3(10, 0, 10);
        shop.layer = LayerMask.NameToLayer("Default");

        // Golden cube as placeholder
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.SetParent(shop.transform);
        body.transform.localScale = new Vector3(1f, 2f, 1f);
        DestroyImmediate(body.GetComponent<BoxCollider>());
        
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = Color.yellow;
        mat.SetFloat("_Metallic", 1f);
        body.GetComponent<Renderer>().material = mat;

        // Collider for interaction
        var col = shop.AddComponent<BoxCollider>();
        col.size = new Vector3(2f, 2f, 2f);
        col.isTrigger = true;

        // Shop system
        var shopSystem = shop.AddComponent<ShopSystem>();
        shopSystem.shopNPC = shop.transform;

        #if UNITY_EDITOR
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(shop, "Assets/Prefabs/ShopNPC.prefab");
        #endif
    }

    void CreateChests()
    {
        Vector3[] chestPositions = new Vector3[]
        {
            new Vector3(15, 0, 15),
            new Vector3(-15, 0, 15),
            new Vector3(15, 0, -15),
            new Vector3(-15, 0, -15),
            new Vector3(0, 0, 50)
        };

        GameObject chestsParent = new GameObject("Chests");

        foreach (var pos in chestPositions)
        {
            GameObject chest = new GameObject("Chest");
            chest.transform.position = pos;
            chest.transform.SetParent(chestsParent.transform);

            // Chest model
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "ChestBody";
            body.transform.SetParent(chest.transform);
            body.transform.localScale = new Vector3(1.5f, 1f, 1f);
            body.transform.localPosition = new Vector3(0, 0.5f, 0);
            
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.4f, 0.3f, 0.1f);
            body.GetComponent<Renderer>().material = mat;

            // Open model (lid)
            GameObject lid = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lid.name = "ChestLid";
            lid.transform.SetParent(chest.transform);
            lid.transform.localScale = new Vector3(1.6f, 0.2f, 1.1f);
            lid.transform.localPosition = new Vector3(0, 1.1f, 0.05f);
            lid.GetComponent<Renderer>().material = mat;

            var chestScript = chest.AddComponent<Chest>();
            chestScript.closedModel = body;
            chestScript.openModel = lid;
            chestScript.minBlessings = 20;
            chestScript.maxBlessings = 60;
        }
    }

    void BakeNavMesh()
    {
        #if UNITY_EDITOR
        UnityEditor.AI.NavMeshBuilder.BuildNavMesh();
        Debug.Log("NavMesh baked!");
        #endif
    }
}