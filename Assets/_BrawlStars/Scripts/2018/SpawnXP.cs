// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/SpawnXP.cs
// Metadata type index: 6968, token: 0x020000D2

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class SpawnXP : global::UnityEngine.MonoBehaviour
{
    public int radius; // field token 0x040006A3
    public UnityEngine.UI.Image[] xpSprites; // field token 0x040006A4 // TypeTree recovered: vector
    public TMPro.TextMeshProUGUI xpText; // field token 0x040006A5
    public UnityEngine.Transform endPos; // field token 0x040006A6

    private void Start()
    {
        RecoveredSaveRuntime.Initialize(); if (xpText != null) xpText.text = Mathf.Abs(RecoveredSaveRuntime.Saves.recievedXP).ToString();
        if (xpSprites != null) for(int i=0;i<xpSprites.Length;i++) if(xpSprites[i]!=null){ Vector2 d=UnityEngine.Random.insideUnitCircle*Mathf.Max(0,radius); xpSprites[i].rectTransform.anchoredPosition+=d; }
    }
}
