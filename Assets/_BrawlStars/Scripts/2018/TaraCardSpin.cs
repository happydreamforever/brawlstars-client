// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/TaraCardSpin.cs
// Metadata type index: 6973, token: 0x020000D9

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class TaraCardSpin : global::UnityEngine.MonoBehaviour
{
    public float degreesPerSecond; // field token 0x040006D4

    private void FixedUpdate() { transform.Rotate(0f, degreesPerSecond * Time.fixedDeltaTime, 0f, Space.Self); }

}
