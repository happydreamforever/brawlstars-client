// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/GrassHolder.cs
// Metadata type index: 6905, token: 0x02000095

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GrassHolder : global::UnityEngine.MonoBehaviour
{
    public object Instance; // field token 0x04000499
    public DestroyableObjects[] grasses; // field token 0x0400049A // TypeTree recovered: vector
    public float revealRadius; // field token 0x0400049B
    public object grassByCell; // field token 0x0400049C
    public object playerContacts; // field token 0x0400049D
    public object revealedGrasses; // field token 0x0400049E
    public object desiredRevealedGrasses; // field token 0x0400049F
    public object grassesToRestore; // field token 0x040004A0
    public UnityEngine.Vector3 playerPosition; // field token 0x040004A1
    public DestroyableObjects currentCenterGrass; // field token 0x040004A2
    public bool visibilityDirty; // field token 0x040004A3

    private readonly Dictionary<Vector2Int, DestroyableObjects> runtimeGrassByCell = new Dictionary<Vector2Int, DestroyableObjects>();
    private readonly HashSet<DestroyableObjects> runtimePlayerContacts = new HashSet<DestroyableObjects>();
    private readonly HashSet<DestroyableObjects> runtimeRevealed = new HashSet<DestroyableObjects>();

    private void Awake() { Instance=this; AddGrasses(); }
    private void LateUpdate()
    {
        if(!visibilityDirty)return; visibilityDirty=false;
        var center=FindNearestPlayerContact(); if(center!=null)RevealAround(center); else RestoreRevealedGrass();
    }
    public void AddGrasses()
    {
        runtimeGrassByCell.Clear();
        if(grasses==null||grasses.Length==0)grasses=FindObjectsByType<DestroyableObjects>(FindObjectsSortMode.None);
        if(grasses==null)return;
        for(int i=0;i<grasses.Length;i++){var g=grasses[i];if(g==null||g.IsDestroyed)continue;runtimeGrassByCell[PositionToCell(g.transform.position)]=g;}
    }
    public void PlayerInsideGrass(DestroyableObjects grass, global::UnityEngine.Vector3 position)
    {
        if(grass==null||grass.IsDestroyed)return;runtimePlayerContacts.Add(grass);playerPosition=position;currentCenterGrass=grass;visibilityDirty=true;
    }
    public void PlayerExitedGrass(DestroyableObjects grass) { if(grass!=null)runtimePlayerContacts.Remove(grass);if(currentCenterGrass==grass)currentCenterGrass=null;visibilityDirty=true; }
    public void GrassDestroyed(DestroyableObjects grass)
    {
        if(grass==null)return;runtimePlayerContacts.Remove(grass);runtimeRevealed.Remove(grass);runtimeGrassByCell.Remove(PositionToCell(grass.transform.position));if(currentCenterGrass==grass)currentCenterGrass=null;visibilityDirty=true;
    }
    public void FadeGrass(global::UnityEngine.Vector3 position) { playerPosition=position;var g=FindNearestGrass(position);if(g!=null){currentCenterGrass=g;RevealAround(g);} }
    public void NotFadeGrass() { runtimePlayerContacts.Clear();currentCenterGrass=null;RestoreRevealedGrass(); }
    private DestroyableObjects FindNearestPlayerContact() { return RecoveredConcreteRuntime.Nearest(runtimePlayerContacts,playerPosition); }
    private DestroyableObjects FindNearestGrass(global::UnityEngine.Vector3 position)
    {
        DestroyableObjects direct; if(runtimeGrassByCell.TryGetValue(PositionToCell(position),out direct)&&direct!=null&&!direct.IsDestroyed)return direct;return RecoveredConcreteRuntime.Nearest(runtimeGrassByCell.Values,position);
    }
    private void RevealAround(DestroyableObjects centerGrass)
    {
        if(centerGrass==null)return;float r=Mathf.Max(0.5f,revealRadius),r2=r*r;var keep=new HashSet<DestroyableObjects>();
        foreach(var kv in runtimeGrassByCell){var g=kv.Value;if(g==null||g.IsDestroyed)continue;Vector3 d=g.transform.position-centerGrass.transform.position;d.y=0f;if(d.sqrMagnitude<=r2){g.Fade();keep.Add(g);}}
        foreach(var g in runtimeRevealed)if(g!=null&&!keep.Contains(g))g.NotFade();runtimeRevealed.Clear();foreach(var g in keep)runtimeRevealed.Add(g);
    }
    private void RestoreRevealedGrass() { foreach(var g in runtimeRevealed)if(g!=null&&!g.IsDestroyed)g.NotFade();runtimeRevealed.Clear(); }
    private static global::UnityEngine.Vector2Int PositionToCell(global::UnityEngine.Vector3 position) { return new Vector2Int(Mathf.RoundToInt(position.x),Mathf.RoundToInt(position.z)); }

}
