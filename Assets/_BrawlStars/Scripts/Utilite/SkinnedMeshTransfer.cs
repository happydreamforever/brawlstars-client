// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Utilite/SkinnedMeshTransfer.cs
// Metadata type index: 7053, token: 0x02000129

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class SkinnedMeshTransfer : global::UnityEngine.MonoBehaviour
{
    public object sourceSkinnedMeshes; // field token 0x040009F6
    public UnityEngine.Transform targetRoot; // field token 0x040009F7
    public object targetSkinnedMeshes; // field token 0x040009F8

    private void Start() { if(targetRoot==null)return;var src=sourceSkinnedMeshes as System.Collections.IList;var dst=targetSkinnedMeshes as System.Collections.IList;if(src==null||dst==null)return;int n=Mathf.Min(src.Count,dst.Count);for(int i=0;i<n;i++){var a=src[i] as SkinnedMeshRenderer;var b=dst[i] as SkinnedMeshRenderer;if(a==null||b==null)continue;b.sharedMesh=a.sharedMesh;b.sharedMaterials=a.sharedMaterials;b.rootBone=targetRoot;} }

}
