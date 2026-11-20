// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/QuestSizeAdapter.cs
// Metadata type index: 6953, token: 0x020000C5

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class QuestSizeAdapter : global::UnityEngine.MonoBehaviour
{
    public float screenCoef; // field token 0x04000673
    public float screenCoefMax; // field token 0x04000674
    public float screenCoefMaxScale; // field token 0x04000675

    private void FixedUpdate()
    {
        float ratio = Screen.height > 0 ? (float)Screen.width / Screen.height : 1f;
        float scale = Mathf.Clamp(ratio * Mathf.Max(0.01f, screenCoef), 0.5f, screenCoefMaxScale > 0f ? screenCoefMaxScale : 2f);
        if (screenCoefMax > 0f && ratio >= screenCoefMax) scale = screenCoefMaxScale > 0f ? screenCoefMaxScale : scale;
        transform.localScale = Vector3.one * scale;
    }

}
