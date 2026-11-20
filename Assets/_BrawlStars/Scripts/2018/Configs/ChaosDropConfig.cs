// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Configs/ChaosDropConfig.cs
// Metadata type index: 6866, token: 0x0200006C

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ChaosDropConfig : global::UnityEngine.ScriptableObject
{
    public ChaosDrop[] chaosDrops; // field token 0x04000393 // TypeTree recovered: ChaosDrop



    [System.Serializable]
    public struct ChaosDrop
    {
        public float chance;
        public object rewards;
    }

    [System.Serializable]
    public struct Reward
    {
        public BoxController.TypeReward reward;
        public int countReward;
        public float chance;
    }
}
