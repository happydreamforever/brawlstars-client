// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/CandyEvent/CandiesHolder.cs
// Metadata type index: 6993, token: 0x020000ED

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class CandiesHolder : global::UnityEngine.MonoBehaviour
{
    public CandiesHolder Instance; // field token 0x040007BB
    public object candyPrefabs; // field token 0x040007BC
    public GrassHolder grassHolder; // field token 0x040007BD

    private void Awake() { Instance=this;if(grassHolder==null)grassHolder=FindAnyObjectByType<GrassHolder>(); }
    private void Start() { if(grassHolder==null)grassHolder=FindAnyObjectByType<GrassHolder>(); }
    public void CandyVisible(global::UnityEngine.Vector3 position) { var list=candyPrefabs as System.Collections.IList;if(list==null||list.Count==0)return;var prefab=list[UnityEngine.Random.Range(0,list.Count)] as GameObject;if(prefab==null)return;var go=Instantiate(prefab,position,Quaternion.identity,transform);var candy=go.GetComponent<Candy>();if(candy!=null)candy.VisualActive(); }

}
