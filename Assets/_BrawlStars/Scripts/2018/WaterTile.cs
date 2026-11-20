// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/WaterTile.cs
// Metadata type index: 6974, token: 0x020000DA

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class WaterTile : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject bot; // field token 0x040006D5
    public UnityEngine.GameObject botC1; // field token 0x040006D6
    public UnityEngine.GameObject botC2; // field token 0x040006D7
    public UnityEngine.GameObject botC12; // field token 0x040006D8
    public UnityEngine.GameObject botEnd; // field token 0x040006D9
    public UnityEngine.GameObject botLeft; // field token 0x040006DA
    public UnityEngine.GameObject botLeftC2; // field token 0x040006DB
    public UnityEngine.GameObject c1; // field token 0x040006DC
    public UnityEngine.GameObject c12; // field token 0x040006DD
    public UnityEngine.GameObject c13; // field token 0x040006DE
    public UnityEngine.GameObject c123; // field token 0x040006DF
    public UnityEngine.GameObject c1234; // field token 0x040006E0
    public UnityEngine.GameObject mid; // field token 0x040006E1
    public UnityEngine.GameObject single; // field token 0x040006E2
    public UnityEngine.GameObject topBot; // field token 0x040006E3

    public void SetVisual(bool c1v, bool top, bool c2v, bool right, bool c3v, bool botv, bool c4v, bool left)
    {
        GameObject[] all={this.bot,botC1,botC2,botC12,botEnd,botLeft,botLeftC2,this.c1,c12,c13,c123,c1234,mid,single,topBot};
        for(int i=0;i<all.Length;i++)if(all[i]!=null)all[i].SetActive(false);
        int edges=(top?1:0)+(right?1:0)+(botv?1:0)+(left?1:0); int corners=(c1v?1:0)+(c2v?1:0)+(c3v?1:0)+(c4v?1:0);
        GameObject pick = edges==0 && corners==0 ? single : edges>=4 ? mid : corners>=4 ? c1234 : corners==3 ? c123 : (c1v&&c2v?c12:(c1v&&c3v?c13:(botv&&left?botLeft:(botv&&c2v?botC2:(botv&&c1v?botC1:(botv&&c1v&&c2v?botC12:(botv?this.bot:topBot)))))));
        if(pick!=null)pick.SetActive(true);
    }

}
