// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/AimBallistic.cs
// Metadata type index: 6794, token: 0x02000026

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class AimBallistic : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.Transform ballisticLine; // field token 0x04000112
    public UnityEngine.Transform aimRing; // field token 0x04000113
    public float height; // field token 0x04000114
    public float fixHeight; // field token 0x04000115

    public void SetAim(float distance)
    {
        distance = Mathf.Max(0f, distance);
        if (ballisticLine != null)
        {
            var scale = ballisticLine.localScale; scale.z = distance; ballisticLine.localScale = scale;
            var pos = ballisticLine.localPosition; pos.z = distance * 0.5f; pos.y = height + fixHeight; ballisticLine.localPosition = pos;
        }
        if (aimRing != null)
        {
            var pos = aimRing.localPosition; pos.z = distance; pos.y = height + fixHeight; aimRing.localPosition = pos;
        }
    }

}
