// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, Addressables keys, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/BrawlerPodium.cs
// Metadata type index: 6821, token: 0x0200003E

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class BrawlerPodium : global::UnityEngine.MonoBehaviour
{
    // field object <Instance>k__BackingField (token 0x040001E3)
    public Brawler[] brawlers; // field token 0x040001E4 // TypeTree recovered: Brawler
    public object brawlerPodiumMap; // field token 0x040001E5
    public object brawlersPrefabs; // field token 0x040001E6
    public object loadingNowBrawlers; // field token 0x040001E7
    public object loadedBrawlers; // field token 0x040001E8
    public object actionAfterFirstBrawler; // field token 0x040001E9
    public object actionAfterSpawnNewBrawlers; // field token 0x040001EA
    public object actionLoadingProgressChanged; // field token 0x040001EB
    public object actionLoadingFailed; // field token 0x040001EC
    public bool firstStart; // field token 0x040001ED
    public object activeLoads; // field token 0x040001EE
    public object loadedHandles; // field token 0x040001EF
    public object loadCallbacks; // field token 0x040001F0
    public object queuedGameplayBrawlers; // field token 0x040001F1
    public bool progressWasVisible; // field token 0x040001F2
    public bool firstBrawlerReadyInvoked; // field token 0x040001F3
    public int gameplayBatchTotal; // field token 0x040001F4
    public int gameplayBatchCompleted; // field token 0x040001F5

    // The shipped Menu scene drives RotatingCharacterInMenu through serialized
    // EventTrigger callbacks.  Those callbacks do not all survive the recovered
    // WebGL scene load, so keep the same 0.6 degrees/pixel interaction available
    // directly on the podium as well.
    private const float MenuRotationCoefficient = 0.6f;
    private BrawlersConfig.Brawler displayedBrawler;
    private Transform rotationTarget;
    private Vector3 rotationStartEuler;
    private float rotationStartX;
    private bool rotatingCharacter;

    public BrawlerPodium Instance { get; set; }
    public bool IsLoading { get { return gameplayBatchTotal > gameplayBatchCompleted; } }

    private void Awake() {

        Instance=this;if(brawlers==null)brawlers=Array.Empty<Brawler>();

    }
    private void Start() {
        LoadCurrentBrawler();
    }
    private void Update() {
        if(gameplayBatchTotal>0)ReportProgress(gameplayBatchTotal<=0?1f:(float)gameplayBatchCompleted/gameplayBatchTotal);
        UpdateCharacterRotationInput();
    }
    public void LoadCurrentBrawler() {
        RecoveredSaveRuntime.Initialize();SetBrawler(RecoveredSaveRuntime.Saves.selectedBrawler);ReportProgress(1f);
    }
    public void Spawn(BrawlersConfig.Brawler brawler) {
        var existing=GetBrawler(brawler);if(existing!=null){SetBrawler(brawler);return;}
        var prefab=RecoveredBundleRuntime.LoadBrawlerPrefab(brawler);
        if(prefab!=null){var go=Instantiate(prefab,transform,false);RecoveredBundleRuntime.PrepareBrawlerInstance(go,brawler,SelectedSkin(brawler));RegisterBrawler(brawler,go);SetBrawler(brawler);ReportProgress(1f);}else NotifyLoadingFailed("Brawler address failed: "+BrawlersConfig.GetAddress(brawler));
    }
    private void OnLoaded(BrawlersConfig.Brawler brawler, object handle) {
        var go=handle as GameObject;if(go!=null){RegisterBrawler(brawler,go);CompleteLoadCallbacks(brawler,go);}
    }
    public void EnsureBrawlerLoaded(BrawlersConfig.Brawler brawler, object callback) {
        var go=GetBrawler(brawler);if(go!=null){InvokeCallback(callback,go);return;}
        var prefab=RecoveredBundleRuntime.LoadBrawlerPrefab(brawler);
        if(prefab!=null){var instance=Instantiate(prefab,transform,false);RecoveredBundleRuntime.PrepareBrawlerInstance(instance,brawler,SelectedSkin(brawler));RegisterBrawler(brawler,instance);CompleteLoadCallbacks(brawler,instance);InvokeCallback(callback,instance);}else NotifyLoadingFailed("Brawler load failed: "+brawler);
    }
    private void CompleteLoadCallbacks(BrawlersConfig.Brawler brawler, global::UnityEngine.GameObject instance) {
        InvokeCallback(actionAfterSpawnNewBrawlers,instance);
    }
    public void SetBrawler(BrawlersConfig.Brawler brawler) {
        displayedBrawler=brawler;var go=GetBrawler(brawler);if(go==null){Spawn(brawler);return;}if(brawlers!=null)for(int i=0;i<brawlers.Length;i++)if(brawlers[i].go!=null)brawlers[i].go.SetActive(brawlers[i].brawler==brawler);EnsureVisual(brawler,go);rotationTarget=ResolveRotationTarget();
    }
    public global::UnityEngine.GameObject GetBrawler(BrawlersConfig.Brawler brawler) {
        if(brawlers!=null)for(int i=0;i<brawlers.Length;i++)if(brawlers[i].brawler==brawler&&brawlers[i].go!=null)return brawlers[i].go;return null;
    }
    public void SpawnNewBrawlers(int count) {
        RecoveredSaveRuntime.Initialize();gameplayBatchTotal=Mathf.Max(0,count);gameplayBatchCompleted=0;if(count<=0){ReportProgress(1f);return;}int loaded=0;for(int i=0;i<48&&loaded<count;i++)if(RecoveredSaveRuntime.Saves.unlockBrawlers!=null&&i<RecoveredSaveRuntime.Saves.unlockBrawlers.Length&&RecoveredSaveRuntime.Saves.unlockBrawlers[i]){var b=(BrawlersConfig.Brawler)i;EnsureBrawlerLoaded(b,(Action<GameObject>)(_=>{gameplayBatchCompleted++;ReportProgress((float)gameplayBatchCompleted/gameplayBatchTotal);}));loaded++;}gameplayBatchTotal=loaded;
    }
    private void SpawnNextGameplayBrawler() {
        if(gameplayBatchCompleted>=gameplayBatchTotal)ReportProgress(1f);
    }
    private void CompleteGameplayBatchItem(BrawlersConfig.Brawler brawler, global::UnityEngine.GameObject instance) {
        gameplayBatchCompleted=Mathf.Min(gameplayBatchTotal,gameplayBatchCompleted+1);ReportProgress(gameplayBatchTotal==0?1f:(float)gameplayBatchCompleted/gameplayBatchTotal);
    }
    private void FailGameplayBatchIfNeeded(BrawlersConfig.Brawler brawler) {
        gameplayBatchCompleted=Mathf.Min(gameplayBatchTotal,gameplayBatchCompleted+1);NotifyLoadingFailed("Failed to load "+brawler);
    }
    private void ReportProgress(float progress) {
        progress=Mathf.Clamp01(progress);InvokeCallback(actionLoadingProgressChanged,progress);if(progress>=1f){HideRecoveredLoadingLabels();if(!firstBrawlerReadyInvoked){firstBrawlerReadyInvoked=true;InvokeCallback(actionAfterFirstBrawler,null);}}
    }
    private void NotifyLoadingFailed(string error) {
        Debug.LogError(error);InvokeCallback(actionLoadingFailed,error);
    }
    private void OnDestroy() {
        brawlers=Array.Empty<Brawler>();
    }

    private void RegisterBrawler(BrawlersConfig.Brawler id, GameObject go)
    {
        if (go == null) return;
        for(int i=0;i<brawlers.Length;i++) if(brawlers[i].brawler==id){brawlers[i].go=go;return;}
        var next=new Brawler[brawlers.Length+1];Array.Copy(brawlers,next,brawlers.Length);next[next.Length-1]=new Brawler{brawler=id,go=go};brawlers=next;
    }

    private void EnsureVisual(BrawlersConfig.Brawler id, GameObject holder)
    {
        if (holder == null) return;
        var existingRoot = RecoveredBundleRuntime.FindBrawlerRoot(holder, id);
        if (existingRoot != null)
        {
            existingRoot = RecoveredBundleRuntime.PrepareBrawlerInstance(existingRoot.gameObject, id, SelectedSkin(id));
            NormalizeMenuScale(existingRoot.transform);
            RecoveredBundleRuntime.PlayMenuAnimation(existingRoot);
            return;
        }

        var prefab = RecoveredBundleRuntime.LoadBrawlerPrefab(id);
        if (prefab == null)
        {
            NotifyLoadingFailed("Brawler visual failed: " + BrawlersConfig.GetAddress(id));
            return;
        }

        var instance = Instantiate(prefab, holder.transform, false);
        instance.name = prefab.name + " Visual";
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        // Preserve the prefab-authored scale (Shelly is 0.13, for example).  Resetting
        // this to one makes lobby/gameplay models roughly eight times too large.
        var root = RecoveredBundleRuntime.PrepareBrawlerInstance(instance, id, SelectedSkin(id));
        NormalizeMenuScale(instance.transform);
        RecoveredBundleRuntime.PlayMenuAnimation(root);
    }

    public bool TryBeginCharacterRotation(Vector2 screenPosition)
    {
        if (!IsInCharacterDragArea(screenPosition) || PointerHitsInteractiveUi(screenPosition)) return false;
        BeginCharacterRotation(screenPosition.x);
        return rotatingCharacter;
    }

    public void BeginCharacterRotation(float screenX)
    {
        rotationTarget = ResolveRotationTarget();
        if (rotationTarget == null) return;
        rotationStartX = screenX;
        rotationStartEuler = rotationTarget.localEulerAngles;
        rotatingCharacter = true;
    }

    public void RotateCharacter(float screenX)
    {
        if (!rotatingCharacter || rotationTarget == null) return;
        float delta = screenX - rotationStartX;
        rotationTarget.localEulerAngles = rotationStartEuler + Vector3.up * (delta * MenuRotationCoefficient);
    }

    public void EndCharacterRotation()
    {
        rotatingCharacter = false;
        rotationTarget = null;
    }

    private void UpdateCharacterRotationInput()
    {
        // Touch is handled first so the compatibility mouse event emitted for the
        // same finger cannot begin a second drag.
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began) TryBeginCharacterRotation(touch.position);
            else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                RotateCharacter(touch.position.x);
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                EndCharacterRotation();
            return;
        }

        Vector2 pointer = Input.mousePosition;
        if (Input.GetMouseButtonDown(0)) TryBeginCharacterRotation(pointer);
        if (Input.GetMouseButton(0)) RotateCharacter(pointer.x);
        if (Input.GetMouseButtonUp(0)) EndCharacterRotation();
    }

    private Transform ResolveRotationTarget()
    {
        GameObject holder = GetBrawler(displayedBrawler);
        if (holder == null || !holder.activeInHierarchy) return null;
        BrawlerRootHolder root = RecoveredBundleRuntime.FindBrawlerRoot(holder, displayedBrawler);
        return root != null ? root.transform : holder.transform;
    }

    private static bool IsInCharacterDragArea(Vector2 position)
    {
        if (Screen.width <= 0 || Screen.height <= 0) return false;
        float x = position.x / Screen.width;
        float y = position.y / Screen.height;
        // Matches the open central podium area while keeping the side navigation,
        // event selector and Play button free for their normal clicks.
        return x >= 0.25f && x <= 0.75f && y >= 0.18f && y <= 0.92f;
    }

    private static bool PointerHitsInteractiveUi(Vector2 position)
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null) return false;
        var data = new PointerEventData(eventSystem) { position = position };
        var hits = new List<RaycastResult>();
        eventSystem.RaycastAll(data, hits);
        for (int i = 0; i < hits.Count; i++)
        {
            GameObject hit = hits[i].gameObject;
            if (hit == null) continue;
            Selectable selectable = hit.GetComponentInParent<Selectable>();
            if (selectable != null && selectable.IsActive() && selectable.IsInteractable()) return true;
            if (hit.GetComponentInParent<ScrollRect>() != null) return true;
        }
        return false;
    }

    private static void NormalizeMenuScale(Transform model)
    {
        if (model == null) return;
        // Shipped brawler roots use 0.13 world scale for the one-unit gameplay grid.
        // The separate menu camera sits 46 units from its podium and expects the raw
        // character scale; keeping 0.13 there reduces the model to a few pixels.
        model.localScale = Vector3.one;
    }

    private static int SelectedSkin(BrawlersConfig.Brawler id)
    {
        RecoveredSaveRuntime.Initialize();
        int index = (int)id;
        var selected = RecoveredSaveRuntime.Saves.selectedSkins;
        return selected != null && index >= 0 && index < selected.Length ? Mathf.Max(0, selected[index]) : 0;
    }
    private static void HideRecoveredLoadingLabels()
    {
        var transforms=UnityEngine.Object.FindObjectsByType<Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);
        for(int i=0;i<transforms.Length;i++)
        {
            var current=transforms[i];
            if(current==null||!string.Equals(current.gameObject.name,"Brawlers Download",StringComparison.OrdinalIgnoreCase))continue;
            if(current.parent!=null&&string.Equals(current.parent.gameObject.name,"Brawlers Download",StringComparison.OrdinalIgnoreCase))current=current.parent;
            current.gameObject.SetActive(false);
        }
    }
    private static void InvokeCallback(object callback, object value)
    {
        if(callback is Action a){a();return;}
        if(callback is Action<GameObject> go && value is GameObject g){go(g);return;}
        if(callback is Action<float> f && value is float fv){f(fv);return;}
        if(callback is Action<string> st && value is string sv){st(sv);return;}
    }

    [System.Serializable]
    public struct Brawler
    {
        public BrawlersConfig.Brawler brawler;
        public UnityEngine.GameObject go;
    }
}
