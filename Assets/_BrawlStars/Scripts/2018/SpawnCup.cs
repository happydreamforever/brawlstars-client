// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/SpawnCup.cs
// Metadata type index: 6965, token: 0x020000CF

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class SpawnCup : global::UnityEngine.MonoBehaviour
{
    public int radius; // field token 0x0400069A
    public UnityEngine.UI.Image[] cupsSprites; // field token 0x0400069B // TypeTree recovered: vector
    public TMPro.TextMeshProUGUI cupsText; // field token 0x0400069C
    public UnityEngine.Transform endPos; // field token 0x0400069D

    private void Start()
    {
        RecoveredSaveRuntime.Initialize(); if (cupsText != null) cupsText.text = Mathf.Abs(RecoveredSaveRuntime.Saves.recievedCups).ToString();
        if (cupsSprites != null) for(int i=0;i<cupsSprites.Length;i++) if(cupsSprites[i]!=null){ Vector2 d=UnityEngine.Random.insideUnitCircle*Mathf.Max(0,radius); cupsSprites[i].rectTransform.anchoredPosition+=d; }
    }
}
