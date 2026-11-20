// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/ShopNavigationText.cs
// Metadata type index: 6958, token: 0x020000CA

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ShopNavigationText : global::UnityEngine.MonoBehaviour
{
    public TMPro.TextMeshProUGUI text; // field token 0x04000686
    public global::UnityEngine.Color activeColor; // field token 0x04000687
    public global::UnityEngine.Color deactiveColor; // field token 0x04000688
    public UnityEngine.Transform shopContent; // field token 0x04000689
    public UnityEngine.Transform startBlockActive; // field token 0x0400068A
    public UnityEngine.Transform endBlockActive; // field token 0x0400068B
    public UnityEngine.Transform targetBlock; // field token 0x0400068C
    public bool active; // field token 0x0400068D

    private void FixedUpdate()
    {
        if (shopContent == null || startBlockActive == null || endBlockActive == null || targetBlock == null) return;
        float x = targetBlock.position.x;
        bool inside = x >= Mathf.Min(startBlockActive.position.x,endBlockActive.position.x) && x <= Mathf.Max(startBlockActive.position.x,endBlockActive.position.x);
        if (inside != active) { if (inside) Active(); else Deactive(); }
    }
    public void SetTarget() { if (targetBlock != null && shopContent != null) shopContent.position -= (targetBlock.position - transform.position); }
    private void Active() { active = true; if (text != null) text.color = activeColor; transform.localScale = Vector3.one * 1.05f; }
    private void Deactive() { active = false; if (text != null) text.color = deactiveColor; transform.localScale = Vector3.one; }

}
