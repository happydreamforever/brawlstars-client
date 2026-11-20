// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 6875, token: 0x02000077

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public partial struct Quest
{
    public string name; // field token 0x040003C0
    public bool newPanel; // field token 0x040003C1
    public bool special; // field token 0x040003C2
    public QuestType questType; // field token 0x040003C3
    public float progressFrom0To1; // field token 0x040003C4
    public float currentProgress; // field token 0x040003C5
    public float increaseProgress; // field token 0x040003C6
    public int questAim; // field token 0x040003C7
    public int expReward; // field token 0x040003C8
    public bool hasBrawlerCondition; // field token 0x040003C9
    public BrawlersConfig.Brawler brawler; // field token 0x040003CA
    public bool hasGameModeCondition; // field token 0x040003CB
    public GameMode gameMode; // field token 0x040003CC

    public Quest NotNew() { Quest q=this; q.newPanel=false; return q; }
}
