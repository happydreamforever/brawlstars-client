// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/BackScullsCanvas.cs
// Metadata type index: 6811, token: 0x02000037

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BackScullsCanvas : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.RectTransform back; // field token 0x04000196
    public float speedVert; // field token 0x04000197
    public float speedHor; // field token 0x04000198
    public int tickWhenReset; // field token 0x04000199
    public int tick; // field token 0x0400019A

    private void FixedUpdate()
    {
        if (back == null) return;
        Vector2 p = back.anchoredPosition;
        p.x += speedHor * Time.fixedDeltaTime; p.y += speedVert * Time.fixedDeltaTime;
        back.anchoredPosition = p;
        tick++;
        if (tickWhenReset > 0 && tick >= tickWhenReset) { tick = 0; back.anchoredPosition = Vector2.zero; }
    }

}
