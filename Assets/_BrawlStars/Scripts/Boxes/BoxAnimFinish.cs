// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Boxes/BoxAnimFinish.cs
// Metadata type index: 6982, token: 0x020000E2

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BoxAnimFinish : global::UnityEngine.MonoBehaviour
{
    public BoxController.BoxType boxType; // field token 0x04000714

    public void FinishOpen() { if(BoxController.Instance!=null)BoxController.Instance.GiveRewards(boxType); }

}
