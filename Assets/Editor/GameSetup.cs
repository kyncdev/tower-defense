using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Sadece Unity Editor'de çalışır, oyunun içine girmez.
// Üst menüden "Tower Defense" altında prefabları ve sahneyi kurar, build alır.
public static class GameSetup
{
    const string ScenePath = "Assets/Scenes/GameScene.unity";
    static readonly Color Ink = new Color(0.16f, 0.12f, 0.18f);

    static Material spriteMaterial;
    static Font font;

    [MenuItem("Tower Defense/1 - Oyunu Kur")]
    public static void Build()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Önce Play modundan çık.");
            return;
        }

        if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Oyunu Kur",
            "GameScene ve prefablar sıfırdan kurulacak. Elle yaptığın değişiklikler silinir.", "Devam", "Vazgeç"))
        {
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        // Sahne en başta açılmalı: yeni sahne açmak, yüklü prefabları bellekten siler
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        if (System.Array.IndexOf(InternalEditorUtility.tags, "Enemy") < 0) InternalEditorUtility.AddTag("Enemy");

        ImportSprites();
        CreateMaterial();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // ---------- Prefablar ----------
        GameObject explosion = EffectPrefab("Explosion", "explosion", 0.35f, 0.3f);
        GameObject poof = EffectPrefab("DeathEffect", "poof", 0.4f, 0.6f);
        GameObject slash = EffectPrefab("SlashEffect", "slash", 0.2f, 0.3f);

        GameObject arrow = ProjectilePrefab("Arrow", "arrow", 11f, 0f, null);
        GameObject fireball = ProjectilePrefab("Fireball", "fireball", 7f, 1.1f, explosion);

        Enemy goblin = EnemyPrefab("Goblin", "goblin", 40, 1.2f, 6, 10, 1, 0.3f, 0.5f, 0.2f, poof);
        Enemy wolf = EnemyPrefab("Wolf", "wolf", 28, 2.1f, 5, 15, 1, 0.3f, 0.5f, 0.12f, poof);
        Enemy ogre = EnemyPrefab("Ogre", "ogre", 180, 0.8f, 15, 40, 3, 0.45f, 0.8f, 0.3f, poof);

        Unit[] units =
        {
            UnitPrefab("Knight", "knight", "Şövalye", UnitType.Melee, 40, 2.1f, 13, 0.8f, null, slash, "sword"),
            UnitPrefab("Archer", "archer", "Nişancı", UnitType.Ranged, 60, 3.8f, 12, 0.9f, arrow, null, "arrow"),
            UnitPrefab("Mage", "mage", "Büyücü", UnitType.Ranged, 90, 3f, 20, 1.5f, fireball, null, "fireball"),
            UnitPrefab("Priest", "priest", "Rahip", UnitType.Support, 70, 3.6f, 0, 1f, null, null, null)
        };

        GameObject spotPrefab = SpotPrefab();

        // ---------- Sahne ----------
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, -0.4f, -10f);
        Camera cam = cameraObject.GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.49f, 0.71f, 0.34f);

        SpriteObject("Map", "map", 0, null);

        GameObject castle = SpriteObject("Base", "castle", 2, null);
        castle.transform.position = new Vector3(0f, -3.45f, 0f);
        BoxCollider2D castleCollider = castle.AddComponent<BoxCollider2D>();
        castleCollider.isTrigger = true;
        castleCollider.size = new Vector2(1.6f, 1f);
        castleCollider.offset = new Vector2(0f, 0.15f);
        castle.AddComponent<PlayerBase>();

        // Yol noktaları: üç doğma noktası, ortak kavşak ve base
        Transform waypoints = new GameObject("Waypoints").transform;
        Transform left = Point("SpawnLeft", waypoints, -9.8f, 0f);
        Transform top = Point("SpawnTop", waypoints, 0f, 5.6f);
        Transform right = Point("SpawnRight", waypoints, 9.8f, 0f);
        Transform center = Point("Center", waypoints, 0f, 0f);
        Transform end = Point("BasePoint", waypoints, 0f, -3.4f);

        // Artının dört köşesine ikişer yer
        Transform spotsParent = new GameObject("BuildSpots").transform;
        BuildSpot[] spots = new BuildSpot[8];
        float[] xs = { -3.3f, -1.7f, 1.7f, 3.3f };
        for (int i = 0; i < 8; i++)
        {
            GameObject spot = (GameObject)PrefabUtility.InstantiatePrefab(spotPrefab);
            spot.name = "BuildSpot" + (i + 1);
            spot.transform.SetParent(spotsParent);
            spot.transform.position = new Vector3(xs[i % 4], i < 4 ? 1.65f : -1.65f, 0f);
            spots[i] = spot.GetComponent<BuildSpot>();
        }

        GameObject rangeCircle = SpriteObject("RangeCircle", "range", 3, null);

        // ---------- Yöneticiler ----------
        GameManager game = new GameObject("GameManager").AddComponent<GameManager>();
        game.winSound = Sound("win");
        game.loseSound = Sound("lose");
        game.baseHitSound = Sound("base_hit");

        GameObject soundObject = new GameObject("SoundManager", typeof(AudioSource));
        soundObject.GetComponent<AudioSource>().playOnAwake = false;
        soundObject.AddComponent<SoundManager>();

        AudioSource music = new GameObject("Music").AddComponent<AudioSource>();
        music.clip = Sound("music");
        music.loop = true;
        music.playOnAwake = true;
        music.volume = 0.3f;

        BuildManager build = new GameObject("BuildManager").AddComponent<BuildManager>();
        build.unitPrefabs = units;
        build.spots = spots;
        build.rangeCircle = rangeCircle.transform;
        build.placeSound = Sound("place");

        WaveManager waves = new GameObject("WaveManager").AddComponent<WaveManager>();
        waves.goblinPrefab = goblin;
        waves.wolfPrefab = wolf;
        waves.ogrePrefab = ogre;
        waves.waveStartSound = Sound("wave_start");
        waves.paths = new[]
        {
            new EnemyPath { points = new[] { left, center, end } },
            new EnemyPath { points = new[] { top, center, end } },
            new EnemyPath { points = new[] { right, center, end } }
        };
        waves.waves = new[]
        {
            NewWave(6, 0, 0, 1, 1.3f),
            NewWave(8, 4, 0, 2, 1f),
            NewWave(12, 8, 2, 3, 0.85f),
            NewWave(16, 12, 6, 3, 0.7f),
            NewWave(19, 17, 11, 3, 0.55f)
        };

        CreateUI(game, build, waves, units);

        // ---------- Kaydet ve build ayarları ----------
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;
        AssetDatabase.SaveAssets();
        Debug.Log("Oyun kuruldu! Play tuşuna basabilirsin.");
    }

    [MenuItem("Tower Defense/2 - Windows Build Al")]
    public static void BuildWindows()
    {
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Build/TowerDefense.exe",
            target = BuildTarget.StandaloneWindows64
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Build sonucu: " + report.summary.result);
    }

    // ==================== Görseller ====================

    static void ImportSprites()
    {
        foreach (string name in new[] { "knight", "archer", "mage", "priest" }) ImportSprite(name, 155f);
        foreach (string n in new[] { "1", "2" })
        {
            ImportSprite("goblin" + n, 160f);
            ImportSprite("wolf" + n, 165f);
            ImportSprite("ogre" + n, 170f);
        }
        ImportSprite("map", 120f);
        ImportSprite("castle", 170f);
        ImportSprite("arrow", 200f);
        ImportSprite("fireball", 170f);
        ImportSprite("explosion", 110f);
        ImportSprite("poof", 140f);
        ImportSprite("slash", 130f);
        ImportSprite("range", 504f);
        ImportSprite("buff", 190f);
        ImportSprite("heart", 100f);
        ImportSprite("coin", 100f);
        ImportSprite("spot", 120f, new Vector2(0.5f, 0.82f), 0);
        ImportSprite("square", 16f, new Vector2(0f, 0.5f), 0);
        ImportSprite("panel", 100f, new Vector2(0.5f, 0.5f), 32);
    }

    static void ImportSprite(string name, float pixelsPerUnit)
    {
        ImportSprite(name, pixelsPerUnit, new Vector2(0.5f, 0.5f), 0);
    }

    static void ImportSprite(string name, float pixelsPerUnit, Vector2 pivot, int border)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath("Assets/Sprites/" + name + ".png");
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.maxTextureSize = 4096;

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spritePixelsPerUnit = pixelsPerUnit;
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = pivot;
        settings.spriteBorder = new Vector4(border, border, border, border);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }

    // Işık kullanmadığımız için sprite'ları ışıktan etkilenmeyen materyalle çizeriz.
    static void CreateMaterial()
    {
        const string path = "Assets/Prefabs/SpriteUnlit.mat";
        spriteMaterial = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (spriteMaterial != null)
        {
            return;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null)
        {
            shader = Shader.Find("Sprites/Default");
        }
        spriteMaterial = new Material(shader);
        AssetDatabase.CreateAsset(spriteMaterial, path);
    }

    static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/" + name + ".png");
    }

    static AudioClip Sound(string name)
    {
        return name == null ? null : AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + name + ".wav");
    }

    // ==================== Prefablar ====================

    static GameObject SpriteObject(string name, string sprite, int order, Transform parent)
    {
        GameObject go = new GameObject(name);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = LoadSprite(sprite);
        renderer.sharedMaterial = spriteMaterial;
        renderer.sortingOrder = order;
        if (parent != null)
        {
            go.transform.SetParent(parent, false);
        }
        return go;
    }

    static GameObject SavePrefab(GameObject go)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/" + go.name + ".prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static GameObject EffectPrefab(string name, string sprite, float duration, float grow)
    {
        GameObject go = SpriteObject(name, sprite, 9, null);
        FadeEffect effect = go.AddComponent<FadeEffect>();
        effect.duration = duration;
        effect.growAmount = grow;
        return SavePrefab(go);
    }

    static GameObject ProjectilePrefab(string name, string sprite, float speed, float splash, GameObject hitEffect)
    {
        GameObject go = SpriteObject(name, sprite, 8, null);
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CircleCollider2D circle = go.AddComponent<CircleCollider2D>();
        circle.radius = 0.15f;
        circle.isTrigger = true;
        Projectile projectile = go.AddComponent<Projectile>();
        projectile.speed = speed;
        projectile.splashRadius = splash;
        projectile.hitEffect = hitEffect;
        return SavePrefab(go);
    }

    static Enemy EnemyPrefab(string name, string sprite, int health, float speed, int gold, int score,
        int damage, float radius, float barHeight, float frameTime, GameObject deathEffect)
    {
        GameObject go = SpriteObject(name, sprite + "1", 5, null);
        go.tag = "Enemy";
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        go.AddComponent<CircleCollider2D>().radius = radius;

        // Can çubuğu: koyu zemin ve üstünde yeşil kısım
        GameObject back = SpriteObject("HealthBack", "square", 10, go.transform);
        back.GetComponent<SpriteRenderer>().color = Ink;
        back.transform.localPosition = new Vector3(-0.38f, barHeight, 0f);
        back.transform.localScale = new Vector3(0.76f, 0.14f, 1f);
        GameObject bar = SpriteObject("HealthBar", "square", 11, go.transform);
        bar.GetComponent<SpriteRenderer>().color = new Color(0.4f, 0.85f, 0.3f);
        bar.transform.localPosition = new Vector3(-0.35f, barHeight, 0f);
        bar.transform.localScale = new Vector3(0.7f, 0.08f, 1f);

        Enemy enemy = go.AddComponent<Enemy>();
        enemy.maxHealth = health;
        enemy.speed = speed;
        enemy.goldReward = gold;
        enemy.scoreReward = score;
        enemy.baseDamage = damage;
        enemy.walkFrames = new[] { LoadSprite(sprite + "1"), LoadSprite(sprite + "2") };
        enemy.frameTime = frameTime;
        enemy.healthBar = bar.transform;
        enemy.deathEffect = deathEffect;
        enemy.deathSound = Sound("enemy_death");
        return SavePrefab(go).GetComponent<Enemy>();
    }

    static Unit UnitPrefab(string name, string sprite, string displayName, UnitType type, int cost, float range,
        int damage, float interval, GameObject projectile, GameObject slash, string sound)
    {
        GameObject go = SpriteObject(name, sprite, 6, null);
        GameObject buff = SpriteObject("BuffIcon", "buff", 7, go.transform);
        buff.transform.localPosition = new Vector3(-0.5f, 0.45f, 0f);
        buff.SetActive(false);

        Unit unit = go.AddComponent<Unit>();
        unit.unitName = displayName;
        unit.type = type;
        unit.cost = cost;
        unit.range = range;
        unit.damage = damage;
        unit.attackInterval = interval;
        unit.projectilePrefab = projectile;
        unit.slashEffect = slash;
        unit.buffIcon = buff;
        unit.attackSound = Sound(sound);
        return SavePrefab(go).GetComponent<Unit>();
    }

    static GameObject SpotPrefab()
    {
        GameObject go = SpriteObject("BuildSpot", "spot", 1, null);
        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(1.4f, 1.4f);
        box.offset = new Vector2(0f, -0.1f);
        go.AddComponent<BuildSpot>();
        return SavePrefab(go);
    }

    static Transform Point(string name, Transform parent, float x, float y)
    {
        Transform point = new GameObject(name).transform;
        point.SetParent(parent);
        point.position = new Vector3(x, y, 0f);
        return point;
    }

    static Wave NewWave(int goblins, int wolves, int ogres, int openPaths, float interval)
    {
        return new Wave
        {
            goblinCount = goblins,
            wolfCount = wolves,
            ogreCount = ogres,
            openPathCount = openPaths,
            spawnInterval = interval
        };
    }

    // ==================== Arayüz ====================

    static void CreateUI(GameManager game, BuildManager build, WaveManager waves, Unit[] units)
    {
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        Transform canvas = canvasObject.transform;
        UIManager ui = canvasObject.AddComponent<UIManager>();

        Color cream = new Color(0.97f, 0.93f, 0.82f);
        Vector2 topLeft = new Vector2(0f, 1f);
        Vector2 topRight = new Vector2(1f, 1f);
        Vector2 topCenter = new Vector2(0.5f, 1f);
        Vector2 bottomCenter = new Vector2(0.5f, 0f);
        Vector2 middle = new Vector2(0.5f, 0.5f);

        // Sol üst: can ve altın
        RectTransform stats = Panel("StatsPanel", canvas, topLeft, new Vector2(20f, -20f), new Vector2(330f, 80f), cream);
        Icon("HeartIcon", stats, "heart", new Vector2(-125f, 0f), 50f);
        ui.livesText = Label("LivesText", stats, "15", 38, new Vector2(-60f, 0f), new Vector2(80f, 60f));
        Icon("CoinIcon", stats, "coin", new Vector2(25f, 0f), 50f);
        ui.goldText = Label("GoldText", stats, "130", 38, new Vector2(100f, 0f), new Vector2(100f, 60f));

        // Sağ üst: skor ve dalga
        RectTransform info = Panel("InfoPanel", canvas, topRight, new Vector2(-20f, -20f), new Vector2(460f, 80f), cream);
        ui.scoreText = Label("ScoreText", info, "Skor: 0", 34, new Vector2(-105f, 0f), new Vector2(220f, 60f));
        ui.waveText = Label("WaveText", info, "Dalga: 0 / 5", 34, new Vector2(110f, 0f), new Vector2(220f, 60f));

        // Üst orta: mesaj (koyu kenarlıklı beyaz yazı)
        ui.messageText = Label("MessageText", canvas, "", 34, Vector2.zero, new Vector2(900f, 60f));
        RectTransform messageRect = ui.messageText.rectTransform;
        messageRect.anchorMin = messageRect.anchorMax = messageRect.pivot = topCenter;
        messageRect.anchoredPosition = new Vector2(0f, -110f);
        ui.messageText.color = Color.white;
        Outline outline = ui.messageText.gameObject.AddComponent<Outline>();
        outline.effectColor = Ink;
        outline.effectDistance = new Vector2(3f, -3f);

        // Alt: birim butonları
        ui.normalButtonColor = cream;
        ui.selectedButtonColor = new Color(1f, 0.82f, 0.3f);
        ui.unitButtonImages = new Image[units.Length];
        string[] sprites = { "knight", "archer", "mage", "priest" };
        for (int i = 0; i < units.Length; i++)
        {
            RectTransform rect = Panel(units[i].name + "Button", canvas, bottomCenter,
                new Vector2(-720f + i * 290f, 14f), new Vector2(276f, 106f), cream);
            Button button = MakeButton(rect);
            UnityEventTools.AddIntPersistentListener(button.onClick, build.SelectUnit, i);
            Icon("Icon", rect, sprites[i], new Vector2(-84f, 2f), 96f);
            Label("NameText", rect, (i + 1) + ". " + units[i].unitName, 28, new Vector2(44f, 20f), new Vector2(170f, 40f));
            Icon("CoinIcon", rect, "coin", new Vector2(12f, -22f), 34f);
            Label("CostText", rect, units[i].cost.ToString(), 30, new Vector2(64f, -22f), new Vector2(70f, 40f));
            ui.unitButtonImages[i] = rect.GetComponent<Image>();
        }

        RectTransform waveRect = Panel("WaveButton", canvas, bottomCenter,
            new Vector2(560f, 14f), new Vector2(340f, 106f), new Color(0.95f, 0.45f, 0.3f));
        ui.waveButton = MakeButton(waveRect);
        UnityEventTools.AddPersistentListener(ui.waveButton.onClick, waves.StartNextWave);
        Label("WaveButtonText", waveRect, "Dalgayı Başlat", 36, Vector2.zero, new Vector2(320f, 80f)).color = Color.white;

        // Bitiş ekranı: koyu zemin, başlık, skor, Yeniden Başlat
        GameObject end = new GameObject("EndPanel", typeof(RectTransform), typeof(Image));
        end.transform.SetParent(canvas, false);
        RectTransform endRect = end.GetComponent<RectTransform>();
        endRect.anchorMin = Vector2.zero;
        endRect.anchorMax = Vector2.one;
        endRect.offsetMin = endRect.offsetMax = Vector2.zero;
        end.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

        RectTransform box = Panel("EndBox", end.transform, middle, Vector2.zero, new Vector2(700f, 440f), cream);
        ui.endTitleText = Label("EndTitle", box, "GAME OVER", 84, new Vector2(0f, 120f), new Vector2(660f, 120f));
        ui.endScoreText = Label("EndScore", box, "Skorun: 0", 46, new Vector2(0f, 10f), new Vector2(660f, 70f));
        RectTransform restart = Panel("RestartButton", box, middle, new Vector2(0f, -120f), new Vector2(380f, 110f),
            new Color(0.35f, 0.7f, 0.35f));
        UnityEventTools.AddPersistentListener(MakeButton(restart).onClick, game.RestartGame);
        Label("RestartText", restart, "Yeniden Başlat", 40, Vector2.zero, new Vector2(360f, 80f)).color = Color.white;

        ui.endPanel = end;
        end.SetActive(false);
    }

    static RectTransform Panel(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        Image image = go.GetComponent<Image>();
        image.sprite = LoadSprite("panel");
        image.type = Image.Type.Sliced;
        image.color = color;
        return rect;
    }

    static Button MakeButton(RectTransform rect)
    {
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.GetComponent<Image>();
        Navigation navigation = button.navigation;
        navigation.mode = Navigation.Mode.None;
        button.navigation = navigation;
        return button;
    }

    static void Icon(string name, Transform parent, string sprite, Vector2 position, float size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(size, size);
        rect.anchoredPosition = position;
        Image image = go.GetComponent<Image>();
        image.sprite = LoadSprite(sprite);
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    static Text Label(string name, Transform parent, string content, int size, Vector2 position, Vector2 boxSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = boxSize;
        rect.anchoredPosition = position;
        Text text = go.GetComponent<Text>();
        text.font = font;
        text.fontStyle = FontStyle.Bold;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.color = Ink;
        text.raycastTarget = false;
        text.text = content;
        return text;
    }
}
