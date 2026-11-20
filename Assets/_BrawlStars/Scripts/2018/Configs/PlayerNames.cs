// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Configs/PlayerNames.cs
// Metadata type index: 6874, token: 0x02000076

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PlayerNames : global::UnityEngine.ScriptableObject
{
    public string[] names; // field token 0x040003BF

    public string GetRandomName() { return names != null && names.Length > 0 ? names[UnityEngine.Random.Range(0, names.Length)] : "Player"; }

}
