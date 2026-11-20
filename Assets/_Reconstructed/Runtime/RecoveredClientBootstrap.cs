// PHASE 9 — exact shipped bundle bootstrap + reconstructed runtime glue.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class RecoveredClientBootstrap : MonoBehaviour
{
    private static bool installed;
    private static RecoveredClientBootstrap runtimeInstance;
    private readonly List<AssetBundle> loaded = new List<AssetBundle>();
    private GameObject loadingRoot;
    private Image loadingFill;
    private TMP_Text loadingStatus;
    private AudioListener loadingAudioListener;
    private bool menuInputReady;
    private bool watchingSceneTransitions;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPlaySession()
    {
        // Enter Play Mode can keep managed statics when Domain Reload is disabled.
        // Never let a destroyed bootstrap suppress the next recovered-client startup.
        installed = false;
        runtimeInstance = null;
        RecoveredBundleRuntime.ResetSession();
        RecoveredSaveRuntime.ResetSession();
        RecoveredShaderRuntime.ResetSession();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (installed) return;
        installed = true;
        RecoveredShaderRuntime.CaptureLocalShaders();
        var go = new GameObject("RecoveredClientBootstrap");
        DontDestroyOnLoad(go);
        go.AddComponent<RecoveredClientBootstrap>();
    }

    private void Awake()
    {
        runtimeInstance = this;
        CreateLoadingScreen();
    }

    public static void ShowSceneTransition(string sceneName)
    {
        if (runtimeInstance == null) return;
        runtimeInstance.CreateLoadingScreen();
        runtimeInstance.SetLoadingProgress(0.02f,
            string.Equals(sceneName, "Gameplay", StringComparison.OrdinalIgnoreCase)
                ? "Preparing match"
                : "Loading " + (string.IsNullOrEmpty(sceneName) ? "scene" : sceneName));
    }

    private IEnumerator Start()
    {
        SetLoadingProgress(0.01f, "Preparing client");
        string root = Combine(Application.streamingAssetsPath, "RecoveredAddressables/WebGL");
        string manifestUrl = Combine(Application.streamingAssetsPath, "RecoveredAddressables/bundle_manifest.txt");
        using (var req = UnityWebRequest.Get(manifestUrl))
        {
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
            {
                SetLoadingProgress(0f, "Unable to read game files");
                Debug.LogError("Recovered bundle manifest: " + req.error);
                yield break;
            }
            string[] files = req.downloadHandler.text.Split(new[] {'\r','\n'}, StringSplitOptions.RemoveEmptyEntries);
            AssetBundle menuBundle = null;
            for (int i = 0; i < files.Length; i++)
            {
                string fileName = files[i].Trim();
                SetLoadingProgress(0.04f + 0.84f * (i / (float)Mathf.Max(1, files.Length)),
                    "Loading game files  " + (i + 1) + "/" + files.Length);

                // The shipped AudioConfig contains WebGL/FMOD FSB payloads. Those clips
                // cannot be decoded by the Windows/macOS Editor and produce one native
                // error per clip. Editor/Standalone uses the recovered OGG files under
                // Resources/RecoveredAudio through AudioController's fallback instead.
                if (Application.platform != RuntimePlatform.WebGLPlayer &&
                    fileName.IndexOf("configs_audioconfig.asset_", StringComparison.OrdinalIgnoreCase) >= 0)
                    continue;

                string url = Combine(root, fileName);
                using (var br = UnityWebRequestAssetBundle.GetAssetBundle(url))
                {
                    yield return br.SendWebRequest();
                    if (br.result != UnityWebRequest.Result.Success) { Debug.LogWarning("Bundle load failed " + fileName + ": " + br.error); continue; }
                    var ab = DownloadHandlerAssetBundle.GetContent(br);
                    if (ab == null) continue;
                    loaded.Add(ab);
                    RecoveredBundleRuntime.Register(ab, fileName);
                    var scenes = ab.GetAllScenePaths();
                    for (int s = 0; s < scenes.Length; s++) if (scenes[s].EndsWith("/menu.unity", StringComparison.OrdinalIgnoreCase)) menuBundle = ab;
                }
            }
            RecoveredSaveRuntime.Initialize();
            if (menuBundle != null)
            {
                string[] scenes = menuBundle.GetAllScenePaths();
                for (int i=0;i<scenes.Length;i++) if (scenes[i].EndsWith("/menu.unity", StringComparison.OrdinalIgnoreCase))
                {
                    SetLoadingProgress(0.9f, "Opening main menu");
                    var operation = SceneManager.LoadSceneAsync(scenes[i], LoadSceneMode.Single);
                    while (operation != null && !operation.isDone)
                    {
                        SetLoadingProgress(0.9f + 0.09f * Mathf.Clamp01(operation.progress / 0.9f), "Opening main menu");
                        yield return null;
                    }
                    yield return null;
                    StabilizeLoadedMenu();
                    yield return null;
                    StabilizeLoadedMenu();
                    yield return new WaitForEndOfFrame();
                    StabilizeLoadedMenu();
                    SetLoadingProgress(1f, "Ready");
                    yield return null;
                    HideLoadingScreen();
                    BeginWatchingSceneTransitions();
                    yield break;
                }
            }
            SetLoadingProgress(0f, "Main menu was not found");
            Debug.LogError("Recovered Menu scene was not found in the recovered client bundles.");
        }
    }

    private void BeginWatchingSceneTransitions()
    {
        if (watchingSceneTransitions) return;
        watchingSceneTransitions = true;
        SceneManager.sceneLoaded += OnRuntimeSceneLoaded;
    }

    private void OnRuntimeSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CreateLoadingScreen();
        SetLoadingProgress(0.55f, "Preparing " + (string.IsNullOrEmpty(scene.name) ? "scene" : scene.name));
        EnsureSceneAudio(scene);
        StartCoroutine(StabilizeRuntimeScene(scene));
    }

    private static void EnsureSceneAudio(Scene scene)
    {
        if (!scene.IsValid() || FindSceneComponent<AudioListener>(scene) != null) return;
        var cameras = FindSceneComponents<Camera>(scene);
        for (int i = 0; i < cameras.Length; i++)
            if (cameras[i] != null && cameras[i].isActiveAndEnabled)
            {
                cameras[i].gameObject.AddComponent<AudioListener>();
                return;
            }
    }

    private IEnumerator StabilizeRuntimeScene(Scene scene)
    {
        yield return null;
        if (!scene.IsValid()) yield break;
        if (scene.path.EndsWith("/menu.unity", StringComparison.OrdinalIgnoreCase))
        {
            SetLoadingProgress(0.7f, "Preparing menu");
            StabilizeLoadedMenu();
            yield return null;
            StabilizeLoadedMenu();
            yield return new WaitForEndOfFrame();
            StabilizeLoadedMenu();
            RecoveredShaderRuntime.RepairScene(scene);
            SetLoadingProgress(1f, "Ready");
            yield return null;
            HideLoadingScreen();
        }
        else if (scene.path.EndsWith("/gameplay.unity", StringComparison.OrdinalIgnoreCase))
        {
            menuInputReady = false;
            SetLoadingProgress(0.68f, "Repairing match visuals");
            RecoveredShaderRuntime.RepairScene(scene);
            RecoveredGameplayRuntime.Stabilize(scene);
            yield return null;
            SetLoadingProgress(0.9f, "Building map and teams");
            RecoveredGameplayRuntime.Stabilize(scene);
            yield return new WaitForEndOfFrame();
            RecoveredShaderRuntime.RepairScene(scene);
            SetLoadingProgress(1f, "Battle ready");
            yield return null;
            HideLoadingScreen();
        }
        else
        {
            HideLoadingScreen();
        }
    }

    private void OnDestroy()
    {
        if (watchingSceneTransitions) SceneManager.sceneLoaded -= OnRuntimeSceneLoaded;
        if (ReferenceEquals(runtimeInstance, this)) runtimeInstance = null;
    }

    private void LateUpdate()
    {
        if (!menuInputReady) return;
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.path.EndsWith("/menu.unity", StringComparison.OrdinalIgnoreCase)) return;
        if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
        if (!Cursor.visible) Cursor.visible = true;
    }

    private void StabilizeLoadedMenu()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid()) return;

        RecoveredShaderRuntime.RepairScene(scene);

        // Warm inactive panels too.  In the recovered scene many menu roots are disabled
        // at load time, so their original Awake/Start methods would otherwise run only
        // after the player opens them and leave the first rendered frame empty.
        var localizations = FindSceneComponents<Localization>(scene);
        for (int i = 0; i < localizations.Length; i++)
            if (localizations[i] != null) localizations[i].Localize("en");
        var textLocalizators = FindSceneComponents<TextLocalizator>(scene);
        for (int i = 0; i < textLocalizators.Length; i++)
            if (textLocalizators[i] != null) textLocalizators[i].SetLocalization("en");
        var languageTexts = FindSceneComponents<YG.LanguageYG>(scene);
        for (int i = 0; i < languageTexts.Length; i++)
            if (languageTexts[i] != null) languageTexts[i].SwitchLanguage("en");

        var brawlerHolders = FindSceneComponents<BrawlersHolderPanel>(scene);
        for (int i = 0; i < brawlerHolders.Length; i++)
            if (brawlerHolders[i] != null) brawlerHolders[i].UpdateData();
        RepairBrawlerCards(scene, brawlerHolders);
        var dailyRewards = FindSceneComponents<EveryDayRewardController>(scene);
        for (int i = 0; i < dailyRewards.Length; i++)
            if (dailyRewards[i] != null) dailyRewards[i].UpdateData();
        var passPanels = FindSceneComponents<PassPanelHolder>(scene);
        for (int i = 0; i < passPanels.Length; i++)
            if (passPanels[i] != null) passPanels[i].Visualizate();
        var questControllers = FindSceneComponents<QuestController>(scene);
        for (int i = 0; i < questControllers.Length; i++)
            if (questControllers[i] != null) questControllers[i].UpdateData();

        var podium = FindSceneComponent<BrawlerPodium>(scene);
        if (podium != null)
        {
            podium.gameObject.SetActive(true);
            podium.LoadCurrentBrawler();
        }

        var account = FindSceneComponent<AcountPanelController>(scene);
        if (account != null)
        {
            if (RecoveredSaveRuntime.NeedsInitialName) account.ShowFirstNamePanel();
            else
            {
                if (account.inputFirstName != null) account.inputFirstName.SetActive(false);
                if (account.mainMenu != null) account.mainMenu.SetActive(true);
            }
        }

        Camera activeCamera = null;
        var cameras = FindSceneComponents<Camera>(scene);
        for (int i = 0; i < cameras.Length; i++)
        {
            var camera = cameras[i];
            if (camera == null) continue;
            if (camera.gameObject.name == "Main Camera")
            {
                camera.gameObject.SetActive(true);
                camera.enabled = true;
                activeCamera = camera;
                break;
            }
            if (activeCamera == null && camera.isActiveAndEnabled) activeCamera = camera;
        }

        if (loadingAudioListener != null) loadingAudioListener.enabled = false;
        if (activeCamera != null && FindSceneComponent<AudioListener>(scene) == null)
            activeCamera.gameObject.AddComponent<AudioListener>();

        EnsureMenuInput(scene);
        menuInputReady = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Canvas.ForceUpdateCanvases();
        RecoveredShaderRuntime.RepairScene(scene);
    }

    private static void RepairBrawlerCards(Scene scene, BrawlersHolderPanel[] holders)
    {
        var config = ConfigHolder.Instance != null ? ConfigHolder.Instance.brawlersConfig : null;
        if (config == null) config = RecoveredBundleRuntime.LoadFirstAsset<BrawlersConfig>();
        if (config == null || config.brawlers == null || config.brawlers.Length == 0) return;

        var panels = FindSceneComponents<BrawlerPanelUI>(scene);
        int total = config.brawlers.Length;
        int opened = 0;
        for (int i = 0; i < panels.Length; i++)
        {
            bool real = i < total;
            panels[i].gameObject.SetActive(real);
            if (!real) continue;
            panels[i].characterType = config.brawlers[i].brawler;
            panels[i].UpdateData();
            if (panels[i].hasBrawler) opened++;
        }

        for (int h = 0; h < holders.Length; h++)
        {
            var holder = holders[h];
            if (holder == null) continue;
            if (holder.numUnlockBrawlersText != null)
                for (int i = 0; i < holder.numUnlockBrawlersText.Length; i++)
                    if (holder.numUnlockBrawlersText[i] != null) holder.numUnlockBrawlersText[i].text = opened.ToString();
            if (holder.numAllBrawlersText != null)
                for (int i = 0; i < holder.numAllBrawlersText.Length; i++)
                    if (holder.numAllBrawlersText[i] != null) holder.numAllBrawlersText[i].text = total.ToString();
        }
    }

    private static void EnsureMenuInput(Scene scene)
    {
        var eventSystem = FindSceneComponent<EventSystem>(scene);
        if (eventSystem == null)
        {
            var inputObject = new GameObject("Recovered EventSystem");
            SceneManager.MoveGameObjectToScene(inputObject, scene);
            eventSystem = inputObject.AddComponent<EventSystem>();
        }

        eventSystem.gameObject.SetActive(true);
        eventSystem.enabled = true;

        var standalone = eventSystem.GetComponent<StandaloneInputModule>();
        if (standalone == null) standalone = eventSystem.gameObject.AddComponent<StandaloneInputModule>();
        var modules = eventSystem.GetComponents<BaseInputModule>();
        for (int i = 0; i < modules.Length; i++)
            modules[i].enabled = ReferenceEquals(modules[i], standalone);
        standalone.enabled = true;

        var canvases = FindSceneComponents<Canvas>(scene);
        for (int i = 0; i < canvases.Length; i++)
            if (canvases[i] != null && canvases[i].GetComponent<GraphicRaycaster>() == null)
                canvases[i].gameObject.AddComponent<GraphicRaycaster>();
    }

    private void CreateLoadingScreen()
    {
        if (loadingRoot != null) return;

        loadingRoot = new GameObject("Recovered Loading Screen");
        loadingRoot.transform.SetParent(transform, false);

        var cameraObject = new GameObject("Recovered Loading Camera");
        cameraObject.transform.SetParent(loadingRoot.transform, false);
        var camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.02f, 0.28f, 0.62f, 1f);
        camera.cullingMask = 0;
        camera.depth = -100f;
        if (UnityEngine.Object.FindFirstObjectByType<AudioListener>() == null)
            loadingAudioListener = cameraObject.AddComponent<AudioListener>();

        var canvasObject = new GameObject("Loading Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(loadingRoot.transform, false);
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var background = CreateImage(canvasObject.transform, "Background", new Color(0.02f, 0.35f, 0.76f, 1f));
        Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        var glow = CreateImage(background.transform, "Bottom Glow", new Color(0.02f, 0.16f, 0.38f, 0.7f));
        Stretch(glow.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.36f), Vector2.zero, Vector2.zero);

        var title = CreateText(background.transform, "Title", "BRAWL STARS", 76f, FontStyles.Bold);
        Stretch(title.rectTransform, new Vector2(0.1f, 0.55f), new Vector2(0.9f, 0.75f), Vector2.zero, Vector2.zero);
        title.color = new Color(1f, 0.86f, 0.08f, 1f);

        var subtitle = CreateText(background.transform, "Subtitle", "RECOVERED CLIENT", 26f, FontStyles.Bold);
        Stretch(subtitle.rectTransform, new Vector2(0.1f, 0.49f), new Vector2(0.9f, 0.57f), Vector2.zero, Vector2.zero);
        subtitle.color = Color.white;

        var barBack = CreateImage(background.transform, "Progress Background", new Color(0.015f, 0.08f, 0.18f, 0.92f));
        Stretch(barBack.rectTransform, new Vector2(0.27f, 0.39f), new Vector2(0.73f, 0.425f), Vector2.zero, Vector2.zero);

        loadingFill = CreateImage(barBack.transform, "Progress Fill", new Color(1f, 0.8f, 0.04f, 1f));
        loadingFill.type = Image.Type.Filled;
        loadingFill.fillMethod = Image.FillMethod.Horizontal;
        loadingFill.fillOrigin = 0;
        loadingFill.fillAmount = 0f;
        Stretch(loadingFill.rectTransform, Vector2.zero, Vector2.one, new Vector2(5f, 5f), new Vector2(-5f, -5f));

        loadingStatus = CreateText(background.transform, "Status", "Preparing client", 24f, FontStyles.Normal);
        Stretch(loadingStatus.rectTransform, new Vector2(0.15f, 0.31f), new Vector2(0.85f, 0.38f), Vector2.zero, Vector2.zero);
        loadingStatus.color = new Color(0.86f, 0.94f, 1f, 1f);
    }

    private void SetLoadingProgress(float progress, string status)
    {
        if (loadingFill != null) loadingFill.fillAmount = Mathf.Clamp01(progress);
        if (loadingStatus != null) loadingStatus.text = status ?? string.Empty;
    }

    private void HideLoadingScreen()
    {
        if (loadingRoot == null) return;
        Destroy(loadingRoot);
        loadingRoot = null;
        loadingFill = null;
        loadingStatus = null;
        loadingAudioListener = null;
    }

    private static Image CreateImage(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string value, float size, FontStyles style)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private static void Stretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }

    private static T FindSceneComponent<T>(Scene scene) where T : Component
    {
        var all = FindSceneComponents<T>(scene);
        return all.Length > 0 ? all[0] : null;
    }

    private static T[] FindSceneComponents<T>(Scene scene) where T : Component
    {
        var result = new List<T>();
        var roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            var components = roots[i].GetComponentsInChildren<T>(true);
            if (components != null && components.Length > 0) result.AddRange(components);
        }
        return result.ToArray();
    }

    private static string Combine(string a, string b)
    {
        if (a.Contains("://") || a.StartsWith("jar:")) return a.TrimEnd('/') + "/" + b.Replace("\\", "/").TrimStart('/');
        return "file://" + Path.Combine(a,b).Replace("\\", "/");
    }
}


public static class RecoveredBundleRuntime
{
    private sealed class Entry
    {
        public AssetBundle bundle;
        public string fileName;
        public string[] assetNames;
    }

    private static readonly List<Entry> entries = new List<Entry>();
    private static readonly Dictionary<string, GameObject> prefabCache = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Component> componentPrefabCache = new Dictionary<string, Component>(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<Type, UnityEngine.Object> assetTypeCache = new Dictionary<Type, UnityEngine.Object>();

    public static void ResetSession()
    {
        entries.Clear();
        prefabCache.Clear();
        componentPrefabCache.Clear();
        assetTypeCache.Clear();
    }

    public static void Register(AssetBundle bundle, string fileName)
    {
        if (bundle == null) return;
        for (int i = 0; i < entries.Count; i++) if (ReferenceEquals(entries[i].bundle, bundle)) return;
        string[] names;
        try { names = bundle.GetAllAssetNames(); } catch { names = Array.Empty<string>(); }
        entries.Add(new Entry { bundle = bundle, fileName = fileName ?? string.Empty, assetNames = names ?? Array.Empty<string>() });
        RecoveredShaderRuntime.RepairBundle(bundle);
    }

    public static GameObject LoadPrefab(string address)
    {
        if (string.IsNullOrEmpty(address)) return null;
        GameObject cached;
        if (prefabCache.TryGetValue(address, out cached) && cached != null) return cached;
        string key = Normalize(address);

        // First use the exact asset path names serialized into the shipped bundles.
        for (int e = 0; e < entries.Count; e++)
        {
            var entry = entries[e];
            for (int i = 0; i < entry.assetNames.Length; i++)
            {
                string name = entry.assetNames[i];
                string baseName = Normalize(Path.GetFileNameWithoutExtension(name));
                if (!string.Equals(baseName, key, StringComparison.OrdinalIgnoreCase)) continue;
                var prefab = entry.bundle.LoadAsset<GameObject>(name);
                if (prefab != null) { prefabCache[address] = prefab; return prefab; }
            }
        }

        // Brawler bundles contain their recovered address key in the bundle filename.
        string bundleNeedle = "assets_" + key.Replace("-", "_") + "_";
        for (int e = 0; e < entries.Count; e++)
        {
            var entry = entries[e];
            if (entry.fileName.IndexOf(bundleNeedle, StringComparison.OrdinalIgnoreCase) < 0) continue;
            GameObject[] prefabs;
            try { prefabs = entry.bundle.LoadAllAssets<GameObject>(); } catch { prefabs = Array.Empty<GameObject>(); }
            if (prefabs.Length > 0 && prefabs[0] != null) { prefabCache[address] = prefabs[0]; return prefabs[0]; }
        }
        return null;
    }

    // Every recovered brawler lives in its own Addressables bundle, alongside many
    // nested GameObjects.  LoadAllAssets<GameObject>()[0] is therefore not a stable
    // way to select the actual character prefab.  Resolve the root by its shipped
    // BrawlerRootHolder identity so the same path works for all 48 characters.
    public static GameObject LoadBrawlerPrefab(BrawlersConfig.Brawler brawler)
    {
        string address = BrawlersConfig.GetAddress(brawler);
        GameObject direct = LoadPrefab(address);
        if (HasBrawlerRoot(direct, brawler)) return direct;

        string key = Normalize(address);
        string bundleNeedle = "assets_" + key.Replace("-", "_") + "_";
        GameObject fallback = null;
        for (int e = 0; e < entries.Count; e++)
        {
            var entry = entries[e];
            if (entry.fileName.IndexOf(bundleNeedle, StringComparison.OrdinalIgnoreCase) < 0) continue;
            GameObject[] prefabs;
            try { prefabs = entry.bundle.LoadAllAssets<GameObject>(); }
            catch { continue; }
            for (int i = 0; i < prefabs.Length; i++)
            {
                var candidate = prefabs[i];
                if (candidate == null) continue;
                var root = candidate.GetComponentInChildren<BrawlerRootHolder>(true);
                if (root == null) continue;
                if (fallback == null) fallback = candidate;
                if (root.brawler != brawler) continue;
                prefabCache[address] = candidate;
                return candidate;
            }
        }

        if (fallback != null) prefabCache[address] = fallback;
        return fallback;
    }

    public static BrawlerRootHolder PrepareBrawlerInstance(GameObject instance, BrawlersConfig.Brawler brawler, int skin)
    {
        if (instance == null) return null;
        instance.SetActive(true);
        var root = FindBrawlerRoot(instance, brawler);
        if (root == null) return null;

        root.gameObject.SetActive(true);
        root.SetSkin(Mathf.Max(0, skin));
        var allAttackEffects = root.GetComponentsInChildren<AttackEffect>(true);
        for (int i = 0; i < allAttackEffects.Length; i++)
        {
            if (allAttackEffects[i] == null) continue;
            allAttackEffects[i].isActive = true;
            allAttackEffects[i].PrepareTemplates();
        }

        // Preserve each renderer's serialized enabled state.  Character prefabs use
        // disabled renderers for alternate weapons/body pieces and enabling them all
        // produces the detached, orbiting limbs seen in the recovered client.
        var renderers = root.GetComponentsInChildren<Renderer>(false);
        for (int i = 0; i < renderers.Length; i++)
        {
            var skinned = renderers[i] as SkinnedMeshRenderer;
            if (skinned != null) skinned.updateWhenOffscreen = true;
        }

        var animators = root.GetComponentsInChildren<Animator>(true);
        Animator primaryAnimator = null;
        for (int i = 0; i < animators.Length; i++)
        {
            var animator = animators[i];
            if (animator == null || !animator.gameObject.activeInHierarchy ||
                animator.runtimeAnimatorController == null) continue;
            animator.enabled = true;
            animator.speed = 1f;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.Rebind();
            if (primaryAnimator == null) primaryAnimator = animator;
        }
        if (primaryAnimator != null) root.animator = primaryAnimator;
        RecoveredShaderRuntime.RepairHierarchy(instance);
        return root;
    }

    public static void PlayMenuAnimation(BrawlerRootHolder root)
    {
        PlayAnimation(root, true, null, "Main.Win", "Win", "Main.Idle", "Idle");
    }

    public static void PlayGameplayAnimation(BrawlerRootHolder root, PersonController owner = null)
    {
        PlayAnimation(root, false, owner, "Main.Idle", "Idle", "Main.Walk", "Walk");
    }

    private static void PlayAnimation(BrawlerRootHolder root, bool menu, PersonController owner, params string[] states)
    {
        if (root == null) return;
        var animators = root.GetComponentsInChildren<Animator>(false);
        for (int a = 0; a < animators.Length; a++)
        {
            var animator = animators[a];
            if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null) continue;
            animator.speed = 1f;
            for (int i = 0; i < states.Length; i++)
            {
                int stateHash = Animator.StringToHash(states[i]);
                if (!animator.HasState(0, stateHash)) continue;
                animator.Play(stateHash, 0, 0f);
                animator.Update(0f);
                break;
            }
        }

        var driver = root.GetComponent<RecoveredBrawlerAnimationDriver>();
        if (driver == null) driver = root.gameObject.AddComponent<RecoveredBrawlerAnimationDriver>();
        driver.Configure(root, owner, menu);
    }

    public static BrawlerRootHolder FindBrawlerRoot(GameObject instance, BrawlersConfig.Brawler brawler)
    {
        if (instance == null) return null;
        var direct = instance.GetComponent<BrawlerRootHolder>();
        if (direct != null && direct.brawler == brawler) return direct;

        var candidates = instance.GetComponentsInChildren<BrawlerRootHolder>(true);
        BrawlerRootHolder best = null;
        int bestDepth = int.MaxValue;
        for (int i = 0; i < candidates.Length; i++)
        {
            var candidate = candidates[i];
            if (candidate == null || candidate.brawler != brawler) continue;
            int depth = 0;
            Transform cursor = candidate.transform;
            while (cursor != null && cursor != instance.transform)
            {
                depth++;
                cursor = cursor.parent;
            }
            if (depth >= bestDepth) continue;
            best = candidate;
            bestDepth = depth;
        }
        return best;
    }

    private static bool HasBrawlerRoot(GameObject prefab, BrawlersConfig.Brawler brawler)
    {
        if (prefab == null) return false;
        var root = FindBrawlerRoot(prefab, brawler);
        return root != null && root.brawler == brawler;
    }

    public static T LoadFirstAsset<T>() where T : UnityEngine.Object
    {
        UnityEngine.Object cached;
        if (assetTypeCache.TryGetValue(typeof(T), out cached) && cached != null) return cached as T;

        string typeNeedle = typeof(T).Name.ToLowerInvariant();
        for (int pass = 0; pass < 2; pass++)
        {
            for (int e = 0; e < entries.Count; e++)
            {
                var entry = entries[e];
                bool likely = entry.fileName.ToLowerInvariant().Contains(typeNeedle);
                if ((pass == 0) != likely) continue;
                try
                {
                    var assets = entry.bundle.LoadAllAssets<T>();
                    if (assets != null && assets.Length > 0 && assets[0] != null)
                    {
                        assetTypeCache[typeof(T)] = assets[0];
                        return assets[0];
                    }
                }
                catch { }
            }
        }
        return null;
    }

    public static T LoadPrefabComponent<T>(string preferredGameObjectName = null) where T : Component
    {
        string cacheKey = typeof(T).FullName + "|" + (preferredGameObjectName ?? string.Empty);
        Component cached;
        if (componentPrefabCache.TryGetValue(cacheKey, out cached) && cached != null) return cached as T;

        T fallback = null;
        // UI/card prefabs live in duplicateassetisolation_assets_all. Search likely
        // shared bundles first, then fall back to the rest of the registered corpus.
        for (int pass = 0; pass < 2; pass++)
            for (int e = 0; e < entries.Count; e++)
            {
                var entry = entries[e];
                bool likely = entry.fileName.IndexOf("duplicateasset", StringComparison.OrdinalIgnoreCase) >= 0;
                if ((pass == 0) != likely) continue;
                GameObject[] prefabs;
                try { prefabs = entry.bundle.LoadAllAssets<GameObject>(); }
                catch { continue; }
                for (int i = 0; i < prefabs.Length; i++)
                {
                    var prefab = prefabs[i];
                    if (prefab == null) continue;
                    var component = prefab.GetComponentInChildren<T>(true);
                    if (component == null) continue;
                    if (fallback == null) fallback = component;
                    if (!string.IsNullOrEmpty(preferredGameObjectName) &&
                        !string.Equals(component.gameObject.name, preferredGameObjectName, StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(prefab.name, preferredGameObjectName, StringComparison.OrdinalIgnoreCase)) continue;
                    componentPrefabCache[cacheKey] = component;
                    return component;
                }
            }
        if (fallback != null) componentPrefabCache[cacheKey] = fallback;
        return fallback;
    }

    private static string Normalize(string value)
    {
        return (value ?? string.Empty).Trim().ToLowerInvariant().Replace("_", "-");
    }
}

// Keeps the recovered AnimatorControllers on their authored states.  The original
// controller assets are intact in the offline bundles, but the scene-side movement
// controller and the bundle-side Animator no longer share serialized references after
// reconstruction.  This small bridge reconnects them without replacing any clips.
public sealed class RecoveredBrawlerAnimationDriver : MonoBehaviour
{
    private Animator[] animators = Array.Empty<Animator>();
    private PersonController owner;
    private bool menu;
    private bool lastMoving;
    private bool movementInitialized;

    public void Configure(BrawlerRootHolder root, PersonController person, bool menuAnimation)
    {
        owner = person;
        menu = menuAnimation;
        animators = root != null ? root.GetComponentsInChildren<Animator>(false) : Array.Empty<Animator>();
        movementInitialized = false;

        for (int i = 0; i < animators.Length; i++)
        {
            var animator = animators[i];
            if (animator == null || animator.runtimeAnimatorController == null) continue;
            animator.enabled = true;
            animator.speed = 1f;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.updateMode = menu ? AnimatorUpdateMode.UnscaledTime : AnimatorUpdateMode.Normal;
        }

        if (!menu) ApplyMovementState(false);
    }

    private void Update()
    {
        if (menu || owner == null || owner.death) return;

        bool moving;
        var npc = owner as NPCController;
        if (npc != null && npc.agent != null && npc.agent.enabled && npc.agent.isOnNavMesh)
            moving = npc.agent.velocity.sqrMagnitude > 0.02f;
        else
            moving = owner.moveDirection.sqrMagnitude > 0.0001f;

        if (!movementInitialized || moving != lastMoving) ApplyMovementState(moving);
    }

    private void ApplyMovementState(bool moving)
    {
        movementInitialized = true;
        lastMoving = moving;
        for (int i = 0; i < animators.Length; i++)
        {
            var animator = animators[i];
            if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null) continue;

            bool hasWalkParameter = false;
            var parameters = animator.parameters;
            for (int p = 0; p < parameters.Length; p++)
            {
                if (parameters[p].name != "Walk" || parameters[p].type != AnimatorControllerParameterType.Bool) continue;
                animator.SetBool("Walk", moving);
                hasWalkParameter = true;
                break;
            }

            // Directly select the recovered state as well.  This covers controllers
            // whose transition metadata did not survive while leaving controllers
            // with a Walk parameter free to handle attack/get-hit transitions.
            string[] candidates = moving
                ? new[] { "Main.Walk", "Walk" }
                : new[] { "Main.Idle", "Idle" };
            for (int s = 0; s < candidates.Length; s++)
            {
                int hash = Animator.StringToHash(candidates[s]);
                if (!animator.HasState(0, hash)) continue;
                animator.Play(hash, 0, 0f);
                animator.Update(0f);
                break;
            }

            if (!hasWalkParameter && moving) animator.speed = 1f;
        }
    }
}

public static class RecoveredSaveRuntime
{
    private const string Key = "brawl.reconstructed.save.v9";
    private const string EnglishDefaultMigrationKey = "brawl.reconstructed.default-language.en.v4";
    public static YG.SavesYG Saves { get; private set; }
    public static bool NeedsInitialName
    {
        get
        {
            Initialize();
            return string.IsNullOrWhiteSpace(Saves.name) ||
                   string.Equals(Saves.name, "Player", StringComparison.OrdinalIgnoreCase);
        }
    }
    private static bool initialized;

    public static void ResetSession()
    {
        initialized = false;
        Saves = null;
    }

    public static void Initialize()
    {
        if (initialized && Saves != null) return;
        initialized = true;
        Saves = new YG.SavesYG();
        string raw = PlayerPrefs.GetString(Key, string.Empty);
        if (!string.IsNullOrEmpty(raw)) { try { JsonUtility.FromJsonOverwrite(raw, Saves); } catch (Exception e) { Debug.LogWarning(e); } }
        EnsureShape(Saves);
        // The shipped WebGL save is seeded from the host locale and repeatedly restored
        // Russian during startup.  English is the recovered desktop client's default;
        // force it once per launch before any menu component runs.  A player can still
        // switch language during the current session through the normal language UI.
        if (!string.Equals(Saves.savedLanguage, "en", StringComparison.OrdinalIgnoreCase) ||
            !PlayerPrefs.HasKey(EnglishDefaultMigrationKey))
        {
            Saves.savedLanguage = "en";
            PlayerPrefs.SetInt(EnglishDefaultMigrationKey, 1);
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Saves));
            PlayerPrefs.Save();
        }
    }
    public static void Reload()
    {
        initialized=false; Saves=null; Initialize();
    }
    public static void CopyFrom(YG.SavesYG source)
    {
        if(source==null)return; Initialize();
        try { JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(source), Saves); EnsureShape(Saves); } catch(Exception e){Debug.LogWarning(e);}
    }
    public static void Reset()
    {
        initialized=true; Saves=new YG.SavesYG(); EnsureShape(Saves); Save();
    }
    public static void Save()
    {
        Initialize();
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(Saves));
        PlayerPrefs.Save();
    }
    public static long UnixMilliseconds() { return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); }
    public static long UnixSeconds() { return DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }

    public static void EnsureShape(YG.SavesYG s)
    {
        if (s.currencyAmount == null || s.currencyAmount.Length < 3) s.currencyAmount = Resize(s.currencyAmount,3);
        if (s.unlockBrawlers == null || s.unlockBrawlers.Length < 100) s.unlockBrawlers = Resize(s.unlockBrawlers,100);
        if (s.noVisibleBrawlers == null || s.noVisibleBrawlers.Length < 100) s.noVisibleBrawlers = Resize(s.noVisibleBrawlers,100);
        if (s.expBrawlers == null || s.expBrawlers.Length < 100) s.expBrawlers = Resize(s.expBrawlers,100);
        if (s.cupsBrawlers == null || s.cupsBrawlers.Length < 100) s.cupsBrawlers = Resize(s.cupsBrawlers,100);
        if (s.characterUpgradeLevel == null || s.characterUpgradeLevel.Length < 100) s.characterUpgradeLevel = Resize(s.characterUpgradeLevel,100);
        if (s.selectedSkins == null || s.selectedSkins.Length < 100) s.selectedSkins = Resize(s.selectedSkins,100);
        if (s.openedSkins == null || s.openedSkins.Length < 100) s.openedSkins = Resize(s.openedSkins,100,"0");
        if (s.openedBrawlerAvatars == null || s.openedBrawlerAvatars.Length < 100) s.openedBrawlerAvatars = Resize(s.openedBrawlerAvatars,100);
        if (s.openedOtherAvatars == null || s.openedOtherAvatars.Length < 100) s.openedOtherAvatars = Resize(s.openedOtherAvatars,100);
        if (s.gettedRegularRewards == null || s.gettedRegularRewards.Length < 128) s.gettedRegularRewards = Resize(s.gettedRegularRewards,128);
        if (s.gettedPremiumRewards == null || s.gettedPremiumRewards.Length < 128) s.gettedPremiumRewards = Resize(s.gettedPremiumRewards,128);
        if (s.gettedPremiumPlusRewards == null || s.gettedPremiumPlusRewards.Length < 128) s.gettedPremiumPlusRewards = Resize(s.gettedPremiumPlusRewards,128);
        if (s.unclaimedRewardsType == null) s.unclaimedRewardsType = Array.Empty<BoxController.TypeReward>();
        if (s.unclaimedRewardsNum == null) s.unclaimedRewardsNum = Array.Empty<int>();
        if (s.activeDailyQuests == null) s.activeDailyQuests = Array.Empty<Quest>();
        if (s.activeSeasonQuests == null) s.activeSeasonQuests = Array.Empty<Quest>();
        if (s.activeSpecialQuests == null) s.activeSpecialQuests = Array.Empty<Quest>();
        if (s.usedPromocodes == null) s.usedPromocodes = Array.Empty<string>();
        if (s.gamemodeMaps == null || s.gamemodeMaps.Length < 8) s.gamemodeMaps = Resize(s.gamemodeMaps,8);
        if (s.gameModesExp == null || s.gameModesExp.Length < 8) s.gameModesExp = Resize(s.gameModesExp,8);
        if (s.valentinesClaimedBalls == null || s.valentinesClaimedBalls.Length < 16) s.valentinesClaimedBalls = Resize(s.valentinesClaimedBalls,16);
        if (s.gettedEventStars == null || s.gettedEventStars.Length < 128) s.gettedEventStars = Resize(s.gettedEventStars,128);
        if (!s.unlockBrawlers[0]) s.unlockBrawlers[0] = true;
        if (s.maxCoins <= 0) s.maxCoins = 1000000;
        if (s.maxGems <= 0) s.maxGems = 1000000;
        if (string.IsNullOrEmpty(s.savedLanguage)) s.savedLanguage = "en";
    }
    private static T[] Resize<T>(T[] src,int n) { var d=new T[n]; if(src!=null)Array.Copy(src,d,Math.Min(src.Length,n)); return d; }
    private static string[] Resize(string[] src,int n,string fill) { var d=new string[n]; for(int i=0;i<n;i++)d[i]=fill; if(src!=null)Array.Copy(src,d,Math.Min(src.Length,n)); return d; }
}

public static class RecoveredRewardRuntime
{
    public static void Grant(BoxController.TypeReward type, int count, int skin = -1)
    {
        RecoveredSaveRuntime.Initialize(); var s=RecoveredSaveRuntime.Saves; count=Mathf.Max(0,count);
        switch(type)
        {
            case BoxController.TypeReward.Coins: s.currencyAmount[0]+=count; s.countCoins+=count; break;
            case BoxController.TypeReward.Gems: s.currencyAmount[1]+=count; s.countGems+=count; break;
            case BoxController.TypeReward.Exp: s.recievedXP+=count; break;
            case BoxController.TypeReward.KeyResources: s.resKey+=count; break;
            case BoxController.TypeReward.KeySkin: s.skinKey+=count; break;
            case BoxController.TypeReward.KeyBrawler: s.brawlerKey+=count; break;
            case BoxController.TypeReward.PremiumPass: s.hasPremium=true; break;
            case BoxController.TypeReward.PremiumPassPlus: s.hasPremium=true; s.hasPremiumPlus=true; break;
            case BoxController.TypeReward.BoxBrawl: s.countBoxes+=count; break;
            case BoxController.TypeReward.BoxBig: s.countBoxes+=count; break;
            case BoxController.TypeReward.BoxMega: s.countBoxes+=count; break;
            case BoxController.TypeReward.BoxOmega: s.countBoxes+=count; break;
            case BoxController.TypeReward.BlingBox1: case BoxController.TypeReward.BlingBox2: case BoxController.TypeReward.BlingBox3: case BoxController.TypeReward.BlingBox4: case BoxController.TypeReward.BlingBox5: s.countBlingBoxes+=count; break;
            case BoxController.TypeReward.StarrDrop: case BoxController.TypeReward.StarrDropSuperRare: case BoxController.TypeReward.StarrDropEpic: case BoxController.TypeReward.StarrDropMythic: case BoxController.TypeReward.StarrDropLegendary: s.countStarrDrops+=count; break;
            case BoxController.TypeReward.ChaosDrop: s.eventStars+=count; break;
        }
        RecoveredSaveRuntime.Save();
    }
}
