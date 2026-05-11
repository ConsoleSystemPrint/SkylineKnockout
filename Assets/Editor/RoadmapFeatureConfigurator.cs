using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

public static class RoadmapFeatureConfigurator
{
    [MenuItem("Tools/Platform2D/Configure Roadmap Features")]
    public static void Run()
    {
        GameObject player = FindInactiveObject("Player");
        GameObject bot = FindInactiveObject("Bot");
        GameObject bot2 = FindInactiveObject("Bot 2");
        GameObject bot3 = FindInactiveObject("Bot 3");

        ConfigureAnimator(player, "p1");
        ConfigureAnimator(bot, "p2");
        ConfigureAnimator(bot2, "p3");
        ConfigureAnimator(bot3, "p2");

        ConfigureWeaponMenu(player);
        ConfigureRewardedContinue();
        ConfigureEndMenuButton();
        ConfigureTouchOnlyControls();
        ConfigureNameplates();
        ConfigureEnemyHealthBars();

        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }

    [MenuItem("Tools/Platform2D/Configure Labels And Enemy Bars")]
    public static void ConfigureLabelsAndEnemyBars()
    {
        ConfigureNameplates();
        ConfigureEnemyHealthBars();

        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }

    private static T FindInactive<T>(string name) where T : Component
    {
        foreach (T item in Resources.FindObjectsOfTypeAll<T>())
        {
            if (item != null && item.gameObject.name == name && item.gameObject.scene.IsValid())
            {
                return item;
            }
        }

        return null;
    }

    private static GameObject FindInactiveObject(string name)
    {
        foreach (GameObject item in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (item != null && item.name == name && item.scene.IsValid())
            {
                return item;
            }
        }

        return null;
    }

    private static void ConfigureAnimator(GameObject fighter, string prefix)
    {
        if (fighter == null)
        {
            return;
        }

        SpriteRenderer renderer = fighter.GetComponentInChildren<SpriteRenderer>(true);
        if (renderer == null)
        {
            return;
        }

        CharacterSpriteAnimator animator = renderer.GetComponent<CharacterSpriteAnimator>();
        if (animator == null)
        {
            animator = renderer.gameObject.AddComponent<CharacterSpriteAnimator>();
        }

        animator.controller = fighter.GetComponent<CharacterController2D>();
        animator.health = fighter.GetComponent<HealthLivesController>();
        animator.spriteRenderer = renderer;
        animator.idleSprite = LoadSprite($"Assets/ThirdParty/Kenney/PlatformerArtCompletePack/Base pack/Player/{prefix}_stand.png");
        animator.jumpSprite = LoadSprite($"Assets/ThirdParty/Kenney/PlatformerArtCompletePack/Base pack/Player/{prefix}_jump.png");
        animator.hurtSprite = LoadSprite($"Assets/ThirdParty/Kenney/PlatformerArtCompletePack/Base pack/Player/{prefix}_hurt.png");
        animator.walkSprites = LoadWalk(prefix);
        animator.walkFps = 14f;

        if (animator.idleSprite != null)
        {
            renderer.sprite = animator.idleSprite;
        }

        EditorUtility.SetDirty(renderer.gameObject);
    }

    private static Sprite LoadSprite(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.spritePixelsPerUnit = 70f;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Sprite[] LoadWalk(string prefix)
    {
        List<Sprite> frames = new List<Sprite>();
        for (int i = 1; i <= 11; i++)
        {
            string path = $"Assets/ThirdParty/Kenney/PlatformerArtCompletePack/Base pack/Player/{prefix}_walk/PNG/{prefix}_walk{i:00}.png";
            Sprite sprite = LoadSprite(path);
            if (sprite != null)
            {
                frames.Add(sprite);
            }
        }

        return frames.ToArray();
    }

    private static void ConfigureWeaponMenu(GameObject player)
    {
        GameManager manager = FindInactive<GameManager>("Game Manager");
        GameObject mainMenu = FindInactiveObject("Main Menu Panel");
        if (manager == null || mainMenu == null)
        {
            return;
        }

        WeaponSelector selector = manager.GetComponent<WeaponSelector>();
        if (selector == null)
        {
            selector = manager.gameObject.AddComponent<WeaponSelector>();
        }

        manager.weaponSelector = selector;
        selector.targetWeapon = player != null ? player.GetComponent<WeaponController>() : null;
        selector.presets = new[]
        {
            new WeaponPreset { displayName = "Пистолет", price = 0, fireRate = 6.2f, projectileSpeed = 15f, knockback = 8.5f, damage = 18 },
            new WeaponPreset { displayName = "Дробовик", price = 100, fireRate = 2.2f, projectileSpeed = 11f, knockback = 12f, damage = 32 },
            new WeaponPreset { displayName = "Бластер", price = 300, fireRate = 9f, projectileSpeed = 18f, knockback = 6f, damage = 12 }
        };

        RectTransform menuRect = mainMenu.GetComponent<RectTransform>();
        ApplyModernPanel(mainMenu);
        MoveButton(menuRect, "Start Button", new Vector2(0f, -190f), new Vector2(260f, 64f), 34);
        StyleButton(menuRect.Find("Start Button") != null ? menuRect.Find("Start Button").GetComponent<Button>() : null, new Color(0.15f, 0.64f, 0.95f, 0.94f));

        Text coins = MakeLabel(menuRect, "Coins Label", "МОНЕТЫ: 0", new Vector2(0f, 98f), new Vector2(420f, 38f));
        coins.color = new Color(1f, 0.85f, 0.26f, 1f);
        selector.currencyText = coins;

        Text label = MakeLabel(menuRect, "Weapon Selection Label", "ОРУЖИЕ: ПИСТОЛЕТ", new Vector2(0f, 52f), new Vector2(520f, 34f));
        selector.selectedWeaponText = label;

        Button pistol = MakeButton(menuRect, "Weapon Pistol Button", "ПИСТОЛЕТ\nВЫБРАНО", new Vector2(-210f, -34f), new Vector2(185f, 78f), new Color(0.15f, 0.42f, 0.9f, 0.92f));
        Button shotgun = MakeButton(menuRect, "Weapon Shotgun Button", "ДРОБОВИК\n100 МОНЕТ", new Vector2(0f, -34f), new Vector2(185f, 78f), new Color(0.86f, 0.36f, 0.12f, 0.92f));
        Button blaster = MakeButton(menuRect, "Weapon Blaster Button", "БЛАСТЕР\n300 МОНЕТ", new Vector2(210f, -34f), new Vector2(185f, 78f), new Color(0.42f, 0.2f, 0.85f, 0.92f));
        StyleButton(pistol, new Color(0.15f, 0.42f, 0.9f, 0.92f));
        StyleButton(shotgun, new Color(0.86f, 0.36f, 0.12f, 0.92f));
        StyleButton(blaster, new Color(0.42f, 0.2f, 0.85f, 0.92f));

        Text status = MakeLabel(menuRect, "Shop Status Label", "Пистолет открыт сразу. Победа даёт 100 монет.", new Vector2(0f, -104f), new Vector2(650f, 30f));
        status.fontSize = 20;
        status.resizeTextMaxSize = 20;
        status.color = new Color(0.83f, 0.9f, 1f, 1f);
        selector.statusText = status;
        selector.weaponButtons = new[] { pistol, shotgun, blaster };

        pistol.onClick.RemoveAllListeners();
        shotgun.onClick.RemoveAllListeners();
        blaster.onClick.RemoveAllListeners();
        UnityEventTools.AddPersistentListener(pistol.onClick, selector.SelectPistol);
        UnityEventTools.AddPersistentListener(shotgun.onClick, selector.SelectShotgun);
        UnityEventTools.AddPersistentListener(blaster.onClick, selector.SelectBlaster);
        selector.SelectWeapon(selector.selectedIndex);

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(mainMenu);
    }

    private static void ConfigureRewardedContinue()
    {
        GameManager manager = FindInactive<GameManager>("Game Manager");
        GameObject endPanel = FindInactiveObject("End Panel");
        if (manager == null || endPanel == null)
        {
            return;
        }

        RectTransform endRect = endPanel.GetComponent<RectTransform>();
        Button continueButton = MakeButton(endRect, "Rewarded Continue Button", "ПРОДОЛЖИТЬ ЗА РЕКЛАМУ", new Vector2(0f, -78f), new Vector2(420f, 58f), new Color(0.1f, 0.58f, 0.28f, 0.95f));
        StyleButton(continueButton, new Color(0.1f, 0.58f, 0.28f, 0.95f));
        continueButton.onClick.RemoveAllListeners();
        UnityEventTools.AddPersistentListener(continueButton.onClick, manager.ContinueAfterRewardedAd);
        continueButton.gameObject.SetActive(false);
        manager.rewardedContinueButton = continueButton;

        MoveButton(endRect, "Restart Button", new Vector2(0f, -150f), new Vector2(300f, 58f), 28);
        StyleButton(endRect.Find("Restart Button") != null ? endRect.Find("Restart Button").GetComponent<Button>() : null, new Color(0.15f, 0.42f, 0.9f, 0.92f));

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(endPanel);
    }

    private static void ConfigureEndMenuButton()
    {
        GameManager manager = FindInactive<GameManager>("Game Manager");
        GameObject endPanel = FindInactiveObject("End Panel");
        if (manager == null || endPanel == null)
        {
            return;
        }

        RectTransform endRect = endPanel.GetComponent<RectTransform>();
        Button menuButton = MakeButton(endRect, "Main Menu Button", "В МЕНЮ", new Vector2(0f, -220f), new Vector2(300f, 58f), new Color(0.18f, 0.2f, 0.32f, 0.95f));
        StyleButton(menuButton, new Color(0.18f, 0.2f, 0.32f, 0.95f));
        menuButton.onClick.RemoveAllListeners();
        UnityEventTools.AddPersistentListener(menuButton.onClick, manager.ShowMainMenu);
        manager.mainMenuButton = menuButton;

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(endPanel);
    }

    private static void ConfigureTouchOnlyControls()
    {
        MobileControls controls = Object.FindAnyObjectByType<MobileControls>(FindObjectsInactive.Include);
        if (controls == null)
        {
            return;
        }

        MobileControlsVisibility visibility = controls.GetComponent<MobileControlsVisibility>();
        if (visibility == null)
        {
            visibility = controls.gameObject.AddComponent<MobileControlsVisibility>();
        }

        var touchObjects = new System.Collections.Generic.List<GameObject>();
        VirtualJoystick joystick = Object.FindAnyObjectByType<VirtualJoystick>(FindObjectsInactive.Include);
        if (joystick != null)
        {
            touchObjects.Add(joystick.gameObject);
        }

        foreach (MobileActionButton button in Object.FindObjectsByType<MobileActionButton>(FindObjectsInactive.Include))
        {
            if (button != null && !touchObjects.Contains(button.gameObject))
            {
                touchObjects.Add(button.gameObject);
            }
        }

        visibility.touchOnlyControls = touchObjects.ToArray();
        visibility.showInEditor = false;
        EditorUtility.SetDirty(controls.gameObject);
    }

    private static void ConfigureNameplates()
    {
        ConfigureNameplate(FindInactiveObject("Player"), "ИГРОК", new Color(0.25f, 0.65f, 1f, 1f));
        ConfigureNameplate(FindInactiveObject("Bot"), "БОТ 1", new Color(1f, 0.45f, 0.25f, 1f));
        ConfigureNameplate(FindInactiveObject("Bot 2"), "БОТ 2", new Color(1f, 0.62f, 0.22f, 1f));
        ConfigureNameplate(FindInactiveObject("Bot 3"), "БОТ 3", new Color(1f, 0.3f, 0.45f, 1f));
    }

    private static void ConfigureNameplate(GameObject fighter, string label, Color color)
    {
        if (fighter == null)
        {
            return;
        }

        Transform existing = fighter.transform.Find("Nameplate");
        GameObject plate = existing != null ? existing.gameObject : new GameObject("Nameplate", typeof(TextMesh), typeof(CharacterNameplate));
        if (existing == null)
        {
            plate.transform.SetParent(fighter.transform, false);
        }

        TextMesh text = plate.GetComponent<TextMesh>();
        text.text = label;
        text.fontSize = 42;
        text.characterSize = 0.055f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = color;
        text.fontStyle = FontStyle.Bold;

        CharacterNameplate nameplate = plate.GetComponent<CharacterNameplate>();
        nameplate.localOffset = new Vector3(0f, 1.08f, -0.05f);
        plate.transform.localPosition = nameplate.localOffset;
        plate.transform.localScale = Vector3.one;

        EditorUtility.SetDirty(plate);
    }

    private static void ConfigureEnemyHealthBars()
    {
        GameManager manager = FindInactive<GameManager>("Game Manager");
        GameObject firstBarObject = FindInactiveObject("Bot Health Bar");
        if (firstBarObject == null)
        {
            firstBarObject = FindInactiveObject("Bot 1 Health Bar");
        }

        if (manager == null || firstBarObject == null)
        {
            return;
        }

        HealthBarUI[] enemyBars = new HealthBarUI[3];
        Transform parent = firstBarObject.transform.parent;
        for (int i = 0; i < enemyBars.Length; i++)
        {
            string barName = "Bot " + (i + 1) + " Health Bar";
            GameObject barObject = i == 0 ? firstBarObject : FindInactiveObject(barName);
            if (barObject == null)
            {
                barObject = Object.Instantiate(firstBarObject, parent);
            }

            barObject.name = barName;
            RectTransform rect = barObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(18f, -82f - i * 58f);
            rect.sizeDelta = new Vector2(430f, 50f);

            HealthBarUI bar = barObject.GetComponent<HealthBarUI>();
            bar.displayName = "БОТ " + (i + 1);
            bar.SetTarget(null);
            barObject.SetActive(i == 0);
            enemyBars[i] = bar;

            EditorUtility.SetDirty(barObject);
        }

        manager.botHealthBar = enemyBars[0];
        manager.enemyHealthBars = enemyBars;
        EditorUtility.SetDirty(manager);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }

    private static Button MakeButton(Transform parent, string name, string label, Vector2 anchored, Vector2 size, Color color)
    {
        Transform child = parent.Find(name);
        GameObject existing = child != null ? child.gameObject : null;
        if (existing == null)
        {
            existing = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            existing.transform.SetParent(parent, false);

            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(existing.transform, false);
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }

        RectTransform rect = existing.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchored;
        rect.sizeDelta = size;

        Image image = existing.GetComponent<Image>();
        image.color = color;

        Button button = existing.GetComponent<Button>();
        Text text = existing.GetComponentInChildren<Text>(true);
        text.text = label;
        text.font = UiFont();
        text.fontSize = Mathf.RoundToInt(size.y * 0.42f);
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 14;
        text.resizeTextMaxSize = Mathf.RoundToInt(size.y * 0.45f);
        return button;
    }

    private static void ApplyModernPanel(GameObject panel)
    {
        if (panel == null)
        {
            return;
        }

        Image image = panel.GetComponent<Image>();
        if (image == null)
        {
            image = panel.AddComponent<Image>();
        }

        Sprite panelSprite = LoadUiSprite("Assets/SlimUI/Modern Menu 1/Graphics/Frames/Panel 1920x1080px.png");
        if (panelSprite != null)
        {
            image.sprite = panelSprite;
            image.type = Image.Type.Sliced;
        }

        image.color = new Color(0.04f, 0.07f, 0.13f, 0.88f);
        EditorUtility.SetDirty(panel);
    }

    private static void StyleButton(Button button, Color tint)
    {
        if (button == null)
        {
            return;
        }

        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            Sprite buttonSprite = LoadUiSprite("Assets/SlimUI/Modern Menu 1/Graphics/Buttons/Button Fram 256px.png");
            if (buttonSprite != null)
            {
                image.sprite = buttonSprite;
                image.type = Image.Type.Sliced;
            }

            image.color = tint;
        }

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 1f, 1f, 0.9f);
        colors.pressedColor = new Color(0.8f, 0.92f, 1f, 1f);
        colors.disabledColor = new Color(0.45f, 0.45f, 0.5f, 0.65f);
        button.colors = colors;

        Text text = button.GetComponentInChildren<Text>(true);
        if (text != null)
        {
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
            text.fontSize = 20;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 12;
            text.resizeTextMaxSize = 22;
        }

        EditorUtility.SetDirty(button);
    }

    private static Sprite LoadUiSprite(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void MoveButton(Transform parent, string name, Vector2 anchored, Vector2 size, int fontSize)
    {
        Transform child = parent.Find(name);
        if (child == null)
        {
            return;
        }

        RectTransform rect = child.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchoredPosition = anchored;
            rect.sizeDelta = size;
        }

        Text text = child.GetComponentInChildren<Text>(true);
        if (text != null)
        {
            text.fontSize = fontSize;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 18;
            text.resizeTextMaxSize = fontSize;
        }
    }

    private static Text MakeLabel(Transform parent, string name, string label, Vector2 anchored, Vector2 size)
    {
        Transform child = parent.Find(name);
        GameObject existing = child != null ? child.gameObject : null;
        if (existing == null)
        {
            existing = new GameObject(name, typeof(RectTransform), typeof(Text));
            existing.transform.SetParent(parent, false);
        }

        RectTransform rect = existing.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchored;
        rect.sizeDelta = size;

        Text text = existing.GetComponent<Text>();
        text.text = label;
        text.font = UiFont();
        text.fontStyle = FontStyle.Bold;
        text.fontSize = 28;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 14;
        text.resizeTextMaxSize = 28;
        return text;
    }

    private static Font UiFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        return font;
    }
}
