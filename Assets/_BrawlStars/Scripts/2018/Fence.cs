// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Fence.cs
// Metadata type index: 6888, token: 0x02000084

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Fence : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject[] fenceAB; // field token 0x040003F6
    public UnityEngine.GameObject fenceEndInner; // field token 0x040003F7
    public UnityEngine.GameObject fenceEndOuter; // field token 0x040003F8
    public UnityEngine.GameObject fenceInnerCorner; // field token 0x040003F9
    public UnityEngine.GameObject fenceOuterCorner; // field token 0x040003FA
    public bool frw; // field token 0x040003FB
    public bool right; // field token 0x040003FC
    public bool back; // field token 0x040003FD
    public bool left; // field token 0x040003FE

    public void Activate(char fr, char rg, char bc, char lf)
    {
        frw = fr != '0'; right = rg != '0'; back = bc != '0'; left = lf != '0';
        int neighbours = (frw?1:0)+(right?1:0)+(back?1:0)+(left?1:0);
        if (fenceAB != null) for (int i=0;i<fenceAB.Length;i++) if (fenceAB[i]!=null) fenceAB[i].SetActive(i < neighbours);
        bool corner = neighbours == 2 && !((frw && back) || (left && right));
        if (fenceInnerCorner != null) fenceInnerCorner.SetActive(corner);
        if (fenceOuterCorner != null) fenceOuterCorner.SetActive(corner);
        if (fenceEndInner != null) fenceEndInner.SetActive(neighbours == 1);
        if (fenceEndOuter != null) fenceEndOuter.SetActive(neighbours == 1);
    }

}
