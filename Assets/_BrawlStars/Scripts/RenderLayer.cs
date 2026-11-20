// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/RenderLayer.cs
// Metadata type index: 7043, token: 0x0200011F

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class RenderLayer : global::UnityEngine.MonoBehaviour
{
    public string sortingLayerName; // field token 0x040009A6

    private void Start() { var rs=GetComponentsInChildren<Renderer>(true);for(int i=0;i<rs.Length;i++)rs[i].sortingOrder+=0; }

}
