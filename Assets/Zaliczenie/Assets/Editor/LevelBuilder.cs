using UnityEngine;
using UnityEditor;

public class LevelBuilder : EditorWindow
{
    [MenuItem("Tools/Zbuduj Gotową Mapę")]
    public static void BuildLevel()
    {
        GameObject oldRoot = GameObject.Find("--- WYGENEROWANA MAPA ---");
        if (oldRoot != null) DestroyImmediate(oldRoot);

        // Usuwamy ewentualne stare duplikaty LevelManagera poza mapą
        LevelManager[] oldManagers = FindObjectsOfType<LevelManager>();
        foreach (var m in oldManagers) DestroyImmediate(m.gameObject);

        GameObject root = new GameObject("--- WYGENEROWANA MAPA ---");
        Sprite squareSprite = CreateSolidSquareSprite();
        PhysicsMaterial2D noFriction = CreateNoFrictionMaterial();

        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1) groundLayer = 0;

        Color wallColor = new Color(0.16f, 0.16f, 0.20f);
        Color platColor = new Color(0.45f, 0.45f, 0.52f);
        Color deepPlatColor = new Color(0.28f, 0.34f, 0.42f);

        // --- 1. ZAMKNIĘTA OBUDOWA (DŁUGA NA ~95 JEDNOSTEK) ---
        GameObject wallsParent = new GameObject("Sciany_Zewnetrzne");
        wallsParent.transform.parent = root.transform;

        CreatePlatform("Wall_Left", new Vector2(-6f, 1f), new Vector2(2f, 28f), groundLayer, wallColor, squareSprite, wallsParent.transform);
        CreatePlatform("Wall_Right", new Vector2(92f, 1f), new Vector2(2f, 28f), groundLayer, wallColor, squareSprite, wallsParent.transform);
        CreatePlatform("Ceiling", new Vector2(43f, 14f), new Vector2(102f, 2f), groundLayer, wallColor, squareSprite, wallsParent.transform);

        // --- 2. GŁÓWNA ŚCIEŻKA (DŁUŻSZA, Z MAŁYMI PLATFORMAMI) ---
        GameObject platformsParent = new GameObject("Platformy");
        platformsParent.transform.parent = root.transform;

        // Strefa 1: Start
        CreatePlatform("Start_Platform", new Vector2(0f, 0f), new Vector2(10f, 2f), groundLayer, platColor, squareSprite, platformsParent.transform);
        CreatePlatform("Zone1_End", new Vector2(11.5f, 0f), new Vector2(6f, 2f), groundLayer, platColor, squareSprite, platformsParent.transform);

        // Strefa 2: Znikająca platforma
        GameObject disPlat = CreatePlatform("Disappearing_Platform", new Vector2(18.5f, 1.2f), new Vector2(3f, 0.8f), groundLayer, new Color(1f, 0.78f, 0.2f), squareSprite, platformsParent.transform);
        disPlat.AddComponent<DisappearingPlatform>();

        // Strefa 3: Checkpoint i szybki spadający głaz
        CreatePlatform("Zone3_CheckpointArea", new Vector2(28.5f, 0f), new Vector2(13f, 2f), groundLayer, platColor, squareSprite, platformsParent.transform);

        // Strefa 4: Małe, wymagające platformy (precyzyjne skoki)
        CreatePlatform("Precision_1", new Vector2(38.5f, 1.2f), new Vector2(1.6f, 0.7f), groundLayer, platColor, squareSprite, platformsParent.transform);
        CreatePlatform("Precision_2", new Vector2(42.5f, 2.5f), new Vector2(1.4f, 0.7f), groundLayer, platColor, squareSprite, platformsParent.transform);
        CreatePlatform("Precision_3", new Vector2(46.5f, 1.5f), new Vector2(1.5f, 0.7f), groundLayer, platColor, squareSprite, platformsParent.transform);
        CreatePlatform("Precision_4", new Vector2(51.0f, 2.8f), new Vector2(1.4f, 0.7f), groundLayer, platColor, squareSprite, platformsParent.transform);

        // Strefa 5: Długa platforma z ukrytymi, szybkimi miażdżącymi ścianami
        CreatePlatform("Zone5_CrusherFloor", new Vector2(61f, 0f), new Vector2(13f, 2f), groundLayer, platColor, squareSprite, platformsParent.transform);

        // Strefa 6: Ostatnie małe platformy przed metą
        CreatePlatform("Precision_5", new Vector2(71f, 1.6f), new Vector2(1.6f, 0.7f), groundLayer, platColor, squareSprite, platformsParent.transform);
        CreatePlatform("Precision_6", new Vector2(75.5f, 2.6f), new Vector2(1.5f, 0.7f), groundLayer, platColor, squareSprite, platformsParent.transform);
        CreatePlatform("Zone6_Finish", new Vector2(84.5f, 0f), new Vector2(13f, 2f), groundLayer, platColor, squareSprite, platformsParent.transform);

        // --- 3. PLATFORMY NA DOLE (GŁĘBOKIE PODZIEMIE POZA KAMERĄ) ---
        CreatePlatform("Deep_Plat_1", new Vector2(6f, -6.0f), new Vector2(6f, 1.2f), groundLayer, deepPlatColor, squareSprite, platformsParent.transform);
        CreatePlatform("Deep_Plat_2", new Vector2(16f, -7.8f), new Vector2(6.5f, 1.2f), groundLayer, deepPlatColor, squareSprite, platformsParent.transform);
        CreatePlatform("Deep_Plat_3", new Vector2(27f, -6.5f), new Vector2(6f, 1.2f), groundLayer, deepPlatColor, squareSprite, platformsParent.transform);
        CreatePlatform("Deep_Plat_4", new Vector2(39f, -8.2f), new Vector2(6.5f, 1.2f), groundLayer, deepPlatColor, squareSprite, platformsParent.transform);
        CreatePlatform("Deep_Plat_5", new Vector2(52f, -6.8f), new Vector2(6f, 1.2f), groundLayer, deepPlatColor, squareSprite, platformsParent.transform);
        CreatePlatform("Deep_Plat_6", new Vector2(65f, -8.0f), new Vector2(6.5f, 1.2f), groundLayer, deepPlatColor, squareSprite, platformsParent.transform);
        CreatePlatform("Deep_Plat_7", new Vector2(77f, -6.2f), new Vector2(6f, 1.2f), groundLayer, deepPlatColor, squareSprite, platformsParent.transform);

        // --- 4. STREFA ŚMIERCI ---
        GameObject deathZone = new GameObject("DeathZone_Podloga");
        deathZone.transform.parent = root.transform;
        deathZone.transform.position = new Vector2(43f, -12.0f);
        deathZone.transform.localScale = new Vector3(102f, 1.5f, 1f);
        SpriteRenderer dzSr = deathZone.AddComponent<SpriteRenderer>();
        dzSr.sprite = squareSprite;
        dzSr.color = new Color(0.8f, 0.15f, 0.15f);
        BoxCollider2D dzCol = deathZone.AddComponent<BoxCollider2D>();
        dzCol.isTrigger = true;
        deathZone.AddComponent<KillOnTouch>();

        // --- 5. ZNAJDŹKI (6 sztuk: 3 u góry + 3 ukryte głęboko na dole) ---
        int totalCollectibles = 6;
        CreateCollectible("Collectible_1", new Vector2(2f, 2.2f), squareSprite, root.transform);
        CreateCollectible("Collectible_2", new Vector2(18.5f, 2.9f), squareSprite, root.transform);
        CreateCollectible("Collectible_3", new Vector2(51.0f, 4.3f), squareSprite, root.transform);
        CreateCollectible("Collectible_Deep_1", new Vector2(16f, -6.1f), squareSprite, root.transform);
        CreateCollectible("Collectible_Deep_2", new Vector2(39f, -6.5f), squareSprite, root.transform);
        CreateCollectible("Collectible_Deep_3", new Vector2(65f, -6.3f), squareSprite, root.transform);

        // --- 6. CHECKPOINT ---
        GameObject cp = new GameObject("Checkpoint");
        cp.transform.parent = root.transform;
        cp.transform.position = new Vector2(32.5f, 2f);
        cp.transform.localScale = new Vector3(0.6f, 2f, 1f);
        SpriteRenderer cpSr = cp.AddComponent<SpriteRenderer>();
        cpSr.sprite = squareSprite;
        cpSr.color = Color.white;
        BoxCollider2D cpCol = cp.AddComponent<BoxCollider2D>();
        cpCol.isTrigger = true;
        cp.AddComponent<Checkpoint>();

        // --- 7. PUŁAPKA #1: NAGŁE KOLCE (100% isTrigger = true, brak przyciągania!) ---
        GameObject spikes = new GameObject("Popup_Spikes");
        spikes.transform.parent = root.transform;
        spikes.transform.position = new Vector2(11.5f, 1.4f);
        spikes.transform.localScale = new Vector3(2.2f, 0.8f, 1f);
        SpriteRenderer spSr = spikes.AddComponent<SpriteRenderer>();
        spSr.sprite = squareSprite;
        spSr.color = new Color(0.95f, 0.1f, 0.1f);
        BoxCollider2D spCol = spikes.AddComponent<BoxCollider2D>();
        spCol.isTrigger = true;
        spikes.AddComponent<KillOnTouch>();
        spikes.SetActive(false);

        GameObject spikeTrigger = new GameObject("SpikesTrigger");
        spikeTrigger.transform.parent = root.transform;
        spikeTrigger.transform.position = new Vector2(10.0f, 1.6f);
        BoxCollider2D stCol = spikeTrigger.AddComponent<BoxCollider2D>();
        stCol.size = new Vector2(1.0f, 2.5f);
        stCol.isTrigger = true;
        TrapTrigger stScript = spikeTrigger.AddComponent<TrapTrigger>();
        stScript.trapObject = spikes;

        // --- 8. PUŁAPKA #2: BARDZO SZYBKI SPADAJĄCY GŁAZ ---
        GameObject boulder = new GameObject("FallingBoulder");
        boulder.transform.parent = root.transform;
        boulder.transform.position = new Vector2(30f, 10.5f);
        boulder.transform.localScale = new Vector3(2.2f, 2.2f, 1f);
        SpriteRenderer bSr = boulder.AddComponent<SpriteRenderer>();
        bSr.sprite = squareSprite;
        bSr.color = new Color(0.35f, 0.35f, 0.35f);
        boulder.AddComponent<CircleCollider2D>();
        Rigidbody2D bRb = boulder.AddComponent<Rigidbody2D>();
        bRb.gravityScale = 8.5f; // Bardzo szybki spadek!
        boulder.AddComponent<KillOnTouch>();
        boulder.SetActive(false);

        GameObject bTrigger = new GameObject("BoulderTrigger");
        bTrigger.transform.parent = root.transform;
        bTrigger.transform.position = new Vector2(28.5f, 2.2f);
        BoxCollider2D btCol = bTrigger.AddComponent<BoxCollider2D>();
        btCol.size = new Vector2(1.5f, 3.5f);
        btCol.isTrigger = true;
        TrapTrigger btScript = bTrigger.AddComponent<TrapTrigger>();
        btScript.trapObject = boulder;

        // --- 9. PUŁAPKA #3: KULA OGNIA ---
        GameObject fireballTemplate = new GameObject("Fireball_Template");
        fireballTemplate.transform.parent = root.transform;
        fireballTemplate.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
        SpriteRenderer fbSr = fireballTemplate.AddComponent<SpriteRenderer>();
        fbSr.sprite = squareSprite;
        fbSr.color = new Color(1f, 0.45f, 0f);
        CircleCollider2D fbCol = fireballTemplate.AddComponent<CircleCollider2D>();
        fbCol.isTrigger = true;
        Rigidbody2D fbRb = fireballTemplate.AddComponent<Rigidbody2D>();
        fbRb.gravityScale = 0f;
        fireballTemplate.AddComponent<KillOnTouch>();
        fireballTemplate.SetActive(false);

        GameObject shooter = new GameObject("Fireball_Turret");
        shooter.transform.parent = root.transform;
        shooter.transform.position = new Vector2(27f, -4.5f);
        shooter.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
        SpriteRenderer shSr = shooter.AddComponent<SpriteRenderer>();
        shSr.sprite = squareSprite;
        shSr.color = new Color(0.6f, 0.1f, 0.1f);
        FireballShooter shooterScript = shooter.AddComponent<FireballShooter>();
        shooterScript.fireballPrefab = fireballTemplate;
        shooterScript.range = 7f;

        // --- 10. PUŁAPKA #4: BARDZO SZYBKIE, NIEWIDOCZNE Z KAMERY MIAŻDŻĄCE ŚCIANY ---
        GameObject crusherZone = new GameObject("CrushingWalls_Trap");
        crusherZone.transform.parent = root.transform;
        crusherZone.transform.position = new Vector2(61f, 2.0f);
        BoxCollider2D czCol = crusherZone.AddComponent<BoxCollider2D>();
        czCol.size = new Vector2(2.8f, 3.5f);
        czCol.isTrigger = true;

        // Daleko poza kadrem kamery (góra i dół)
        GameObject cTop = CreatePlatform("Crush_Wall_Top", new Vector2(61f, 10.5f), new Vector2(4f, 1.8f), groundLayer, wallColor, squareSprite, crusherZone.transform);
        cTop.AddComponent<KillOnTouch>();

        GameObject cBottom = CreatePlatform("Crush_Wall_Bottom", new Vector2(61f, -6.5f), new Vector2(4f, 1.8f), groundLayer, wallColor, squareSprite, crusherZone.transform);
        cBottom.AddComponent<KillOnTouch>();

        CrushingWalls cwScript = crusherZone.AddComponent<CrushingWalls>();
        cwScript.topWall = cTop.transform;
        cwScript.bottomWall = cBottom.transform;
        cwScript.moveDistance = 7.6f; // Przelatują szybko do samego środka
        cwScript.crushSpeed = 14f;    // Bardzo szybkie!

        // --- 11. PORTAL I LEVEL MANAGER ---
        GameObject portal = new GameObject("FinishPortal");
        portal.transform.parent = root.transform;
        portal.transform.position = new Vector2(88f, 2.4f);
        portal.transform.localScale = new Vector3(1.5f, 3.0f, 1f);
        SpriteRenderer pSr = portal.AddComponent<SpriteRenderer>();
        pSr.sprite = squareSprite;
        pSr.color = new Color(0.6f, 0.1f, 0.9f);
        BoxCollider2D pCol = portal.AddComponent<BoxCollider2D>();
        pCol.isTrigger = true;
        portal.AddComponent<FinishPortal>();

        GameObject lmObj = new GameObject("LevelManager");
        lmObj.transform.parent = root.transform;
        lmObj.AddComponent<AudioSource>();
        LevelManager lm = lmObj.AddComponent<LevelManager>();
        lm.totalCollectibles = totalCollectibles;
        lm.portalObject = portal;

        // --- 12. GRACZ I KAMERA ---
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector3 spawnPos = new Vector3(-2.5f, 1.8f, 0f);

        if (player == null)
        {
            player = new GameObject("Player");
            player.tag = "Player";
            SpriteRenderer plSr = player.AddComponent<SpriteRenderer>();
            plSr.sprite = squareSprite;
            plSr.color = Color.cyan;
            Rigidbody2D plRb = player.AddComponent<Rigidbody2D>();
            plRb.constraints = RigidbodyConstraints2D.FreezeRotation;
            plRb.gravityScale = 2.5f;
            BoxCollider2D plCol = player.AddComponent<BoxCollider2D>();
            plCol.sharedMaterial = noFriction;
            player.AddComponent<AudioSource>();

            GameObject gc = new GameObject("GroundCheck");
            gc.transform.parent = player.transform;
            gc.transform.localPosition = new Vector3(0f, -0.52f, 0f);

            PlayerController pc = player.AddComponent<PlayerController>();
            pc.groundCheck = gc.transform;
            pc.groundLayer = LayerMask.GetMask("Ground");
            pc.jumpForce = 9.5f;
            pc.teleportDistance = 5.5f;
        }
        else
        {
            player.transform.position = spawnPos;
            BoxCollider2D plCol = player.GetComponent<BoxCollider2D>();
            if (plCol != null) plCol.sharedMaterial = noFriction;
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.currentRespawnPosition = spawnPos;
                pc.groundLayer = LayerMask.GetMask("Ground");
                pc.jumpForce = 9.5f;
                pc.teleportDistance = 5.5f;
            }
        }

        if (Camera.main != null)
        {
            Camera.main.transform.parent = player.transform;
            Camera.main.transform.localPosition = new Vector3(0f, 1.5f, -10f);
            Camera.main.orthographic = true;
            Camera.main.orthographicSize = 6.5f;
        }

        Selection.activeGameObject = root;
        Debug.Log($"Gotowe! Dłuższa mapa z {totalCollectibles} znajdźkami (3 u góry + 3 na dole) wygenerowana!");
    }

    private static Sprite CreateSolidSquareSprite()
    {
        string path = "Assets/SolidSquare.png";
        Texture2D tex = new Texture2D(16, 16);
        Color[] pixels = new Color[16 * 16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();

        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static PhysicsMaterial2D CreateNoFrictionMaterial()
    {
        string path = "Assets/NoFriction.physicsMaterial2D";
        PhysicsMaterial2D mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (mat == null)
        {
            mat = new PhysicsMaterial2D("NoFriction");
            mat.friction = 0f;
            mat.bounciness = 0f;
            AssetDatabase.CreateAsset(mat, path);
            AssetDatabase.SaveAssets();
        }
        return mat;
    }

    private static GameObject CreatePlatform(string name, Vector2 pos, Vector2 size, int layer, Color color, Sprite sprite, Transform parent)
    {
        GameObject plat = new GameObject(name);
        plat.transform.parent = parent;
        plat.transform.position = pos;
        plat.transform.localScale = size;
        plat.layer = layer;
        SpriteRenderer sr = plat.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        plat.AddComponent<BoxCollider2D>();
        return plat;
    }

    private static void CreateCollectible(string name, Vector2 pos, Sprite sprite, Transform parent)
    {
        GameObject col = new GameObject(name);
        col.transform.parent = parent;
        col.transform.position = pos;
        col.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
        SpriteRenderer sr = col.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(1f, 0.85f, 0f);
        CircleCollider2D cc = col.AddComponent<CircleCollider2D>();
        cc.isTrigger = true;
        col.AddComponent<Collectible>();
    }
}