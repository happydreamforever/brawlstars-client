// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/PlayerInfo.cs
// Metadata type index: 6940, token: 0x020000B7

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PlayerInfo : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.Canvas canvas; // field token 0x0400061A
    public UnityEngine.UI.Image[] bulletsReload; // field token 0x0400061B // TypeTree recovered: vector
    public UnityEngine.UI.Image[] bulletsCharge; // field token 0x0400061C // TypeTree recovered: vector
    public UnityEngine.UI.Image hp; // field token 0x0400061D
    public UnityEngine.UI.Image hpBack; // field token 0x0400061E
    public TMPro.TextMeshProUGUI namee; // field token 0x0400061F
    public TMPro.TextMeshProUGUI hpText; // field token 0x04000620
    public TMPro.TextMeshProUGUI hitText1; // field token 0x04000621
    public TMPro.TextMeshProUGUI hitText2; // field token 0x04000622
    public TMPro.TextMeshProUGUI hitText3; // field token 0x04000623
    public UnityEngine.GameObject gemCounterIcon; // field token 0x04000624
    public TMPro.TextMeshProUGUI gemcCuntText; // field token 0x04000625
    public UnityEngine.GameObject showdownCounterIcon; // field token 0x04000626
    public TMPro.TextMeshProUGUI showdownCountText; // field token 0x04000627
    public UnityEngine.UI.Image fillCharge; // field token 0x04000628
    public UnityEngine.GameObject filledCharge; // field token 0x04000629
    public UnityEngine.GameObject chargeDistance; // field token 0x0400062A
    public UnityEngine.UI.Image fillChargeDistance; // field token 0x0400062B
    public UnityEngine.GameObject filledChargeDistance; // field token 0x0400062C
    public UnityEngine.GameObject[] starsBounty; // field token 0x0400062D // TypeTree recovered: vector
    public UnityEngine.GameObject[] blueStarsBounty; // field token 0x0400062E // TypeTree recovered: vector
    public int num; // field token 0x0400062F
    public int hit; // field token 0x04000630
    public DG.Tweening.Tween tween; // field token 0x04000631

    private void Awake()
    {
        if (canvas != null && Camera.main != null) canvas.worldCamera = Camera.main;
        SetGemCount(0);
        SetShowdownCount(0);
    }
    public void SetName(string name) { if (namee != null) namee.text = name ?? string.Empty; }
    public void GetHit(int hitCount)
    {
        hit = hitCount;
        Effect(hitCount);
    }
    public void Effect(int hitCount)
    {
        TMPro.TextMeshProUGUI target = hitText1;
        if (num % 3 == 1 && hitText2 != null) target = hitText2;
        else if (num % 3 == 2 && hitText3 != null) target = hitText3;
        num++;
        if (target != null)
        {
            target.text = "-" + Mathf.Abs(hitCount).ToString();
            target.gameObject.SetActive(true);
        }
    }
    public void SetGemCount(int count)
    {
        if (gemCounterIcon != null) gemCounterIcon.SetActive(count > 0);
        if (gemcCuntText != null) gemcCuntText.text = Mathf.Max(0, count).ToString();
    }
    public void SetShowdownCount(int count)
    {
        if (showdownCounterIcon != null) showdownCounterIcon.SetActive(count > 0);
        if (showdownCountText != null) showdownCountText.text = Mathf.Max(0, count).ToString();
    }
}
