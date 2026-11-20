// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/FogDeath.cs
// Metadata type index: 6891, token: 0x02000086

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class FogDeath : global::UnityEngine.MonoBehaviour
{
    public object Instance; // field token 0x0400040E
    public UnityEngine.GameObject fogPrefab; // field token 0x0400040F
    public global::UnityEngine.ParticleSystem topFog; // field token 0x04000410
    public global::UnityEngine.ParticleSystem backFog; // field token 0x04000411
    public global::UnityEngine.ParticleSystem leftFog; // field token 0x04000412
    public global::UnityEngine.ParticleSystem rightFog; // field token 0x04000413
    public object personsInFire; // field token 0x04000414
    public object objectsInFire; // field token 0x04000415
    public DG.Tweening.Tween tween; // field token 0x04000416
    public global::UnityEngine.BoxCollider safeCollider; // field token 0x04000417
    public int x; // field token 0x04000418
    public int y; // field token 0x04000419
    public DG.Tweening.Tween fogTween; // field token 0x0400041A

    private readonly HashSet<PersonController> runtimeOutside = new HashSet<PersonController>();
    private float nextFogTick;
    private Vector3 initialColliderSize;

    private void Awake() { Instance=this;if(safeCollider==null)safeCollider=GetComponent<BoxCollider>();if(safeCollider!=null)initialColliderSize=safeCollider.size;SetFogDefaultState(); }
    private void FixedUpdate()
    {
        if(Time.time<nextFogTick)return;nextFogTick=Time.time+0.5f;var copy=new List<PersonController>(runtimeOutside);for(int i=0;i<copy.Count;i++){var p=copy[i];if(p==null||p.death){runtimeOutside.Remove(p);continue;}int dmg=Mathf.Max(50,Mathf.RoundToInt(Mathf.Max(1,p.startHP)*0.08f));p.GetHit(dmg,null,false);}
    }
    private void OnTriggerExit(global::UnityEngine.Collider other) { var p=RecoveredConcreteRuntime.PersonFromCollider(other);if(p!=null)runtimeOutside.Add(p); }
    private void OnTriggerEnter(global::UnityEngine.Collider other) { var p=RecoveredConcreteRuntime.PersonFromCollider(other);if(p!=null)runtimeOutside.Remove(p); }
    public void SetFog(int x, int y)
    {
        this.x=Mathf.Max(1,x);this.y=Mathf.Max(1,y);if(safeCollider!=null){initialColliderSize=new Vector3(this.x,Mathf.Max(1f,safeCollider.size.y),this.y);safeCollider.size=initialColliderSize;safeCollider.enabled=true;}SetFogDefaultState();
    }
    private void SetFogDefaultState() { SetFogState(0);runtimeOutside.Clear();nextFogTick=Time.time+0.5f; }
    private void SetFogState(int state)
    {
        bool active=state>=0;if(topFog!=null){if(active&&!topFog.isPlaying)topFog.Play();else if(!active)topFog.Stop();}if(backFog!=null){if(active&&!backFog.isPlaying)backFog.Play();else if(!active)backFog.Stop();}if(leftFog!=null){if(active&&!leftFog.isPlaying)leftFog.Play();else if(!active)leftFog.Stop();}if(rightFog!=null){if(active&&!rightFog.isPlaying)rightFog.Play();else if(!active)rightFog.Stop();}
    }
    private void ZoneDescrease(int stage)
    {
        if(safeCollider==null)return;float factor=Mathf.Clamp01(1f-Mathf.Max(0,stage)*0.12f);factor=Mathf.Max(0.12f,factor);Vector3 target=initialColliderSize;target.x*=factor;target.z*=factor;safeCollider.size=target;
    }
    public void ClearFog() { runtimeOutside.Clear();if(safeCollider!=null)safeCollider.enabled=false;SetFogState(-1); }
    private void OnDestroy() { runtimeOutside.Clear();if(ReferenceEquals(Instance,this))Instance=null; }
}
