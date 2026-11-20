// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Configs/StarrDropConfig.cs
// Metadata type index: 6880, token: 0x0200007A

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class StarrDropConfig : global::UnityEngine.ScriptableObject
{
    public StarrDropConfig.StarrDrop[] starrDrops; // field token 0x040003D4



    [System.Serializable]
    public struct StarrDrop
    {
        public float chance;
        public StarrDropConfig.Reward[] rewards;
    }

    [System.Serializable]
    public struct Reward
    {
        public BoxController.TypeReward reward;
        public int countReward;
        public float chance;
    }
}
