// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/BrawlersLoadingIndicator.cs
// Metadata type index: 6824, token: 0x02000044

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BrawlersLoadingIndicator : global::UnityEngine.MonoBehaviour
{
    public BrawlersLoadingIndicator Instance; // field token 0x04000213
    public UnityEngine.GameObject progressGameObject; // field token 0x04000214
    public UnityEngine.Transform fill; // field token 0x04000215
    public TMPro.TextMeshProUGUI progressText; // field token 0x04000216

    private void Awake() { Instance = this; }
    private void Start() { SetLoading(0f); }
    public void SetLoading(float progress)
    {
        progress = Mathf.Clamp01(progress);
        if (progressGameObject != null) progressGameObject.SetActive(progress < 0.999f);
        if (fill != null) { var s = fill.localScale; s.x = progress; fill.localScale = s; }
        if (progressText != null) progressText.text = Mathf.RoundToInt(progress * 100f) + "%";
    }
    private void OnDestroy() { if (Instance == this) Instance = null; }

}
