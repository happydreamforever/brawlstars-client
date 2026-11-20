// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/GravityWell.cs
// Metadata type index: 6908, token: 0x02000096

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GravityWell : global::UnityEngine.MonoBehaviour
{
    public float pullRadius; // field token 0x040004A4
    public float pullDuration; // field token 0x040004A5
    public float pullDistance; // field token 0x040004A6
    public float explosionRadius; // field token 0x040004A7
    public float explosionPushDistance; // field token 0x040004A8
    public float explosionPushDuration; // field token 0x040004A9
    public float visualLifetime; // field token 0x040004AA
    public UnityEngine.GameObject pullVisual; // field token 0x040004AB
    public UnityEngine.GameObject explosionVisual; // field token 0x040004AC
    public UnityEngine.Transform originalParent; // field token 0x040004AD
    public global::UnityEngine.Coroutine routine; // field token 0x040004AE

    public void Activate(PersonController owner, int damage, global::UnityEngine.Transform returnParent)
    {
        originalParent=returnParent!=null?returnParent:transform.parent; if(routine!=null)StopCoroutine(routine); routine=StartCoroutine(ActivateRoutine(owner,damage));
    }
    private global::System.Collections.IEnumerator ActivateRoutine(PersonController owner, int damage)
    {
        if(pullVisual!=null)pullVisual.SetActive(true); float elapsed=0f;
        while(elapsed<Mathf.Max(0.05f,pullDuration)){PullTargets(owner);elapsed+=Time.deltaTime;yield return null;}
        if(pullVisual!=null)pullVisual.SetActive(false); Explode(owner,damage);
        if(explosionVisual!=null){explosionVisual.SetActive(true);yield return new WaitForSeconds(Mathf.Max(0.05f,visualLifetime));explosionVisual.SetActive(false);}
        if(originalParent!=null)transform.SetParent(originalParent,true); routine=null;
    }
    private void PullTargets(PersonController owner)
    {
        var targets=RecoveredConcreteRuntime.PersonsInRadius(transform.position,pullRadius);float step=Mathf.Max(0f,pullDistance)*Time.deltaTime/Mathf.Max(0.05f,pullDuration);
        for(int i=0;i<targets.Count;i++){var p=targets[i];if(p==owner||!IsEnemy(owner,p))continue;RecoveredConcreteRuntime.PullTo(p,transform.position,step,Time.deltaTime);}
    }
    private void Explode(PersonController owner, int damage)
    {
        var targets=RecoveredConcreteRuntime.PersonsInRadius(transform.position,explosionRadius);
        for(int i=0;i<targets.Count;i++){var p=targets[i];if(p==owner||!IsEnemy(owner,p))continue;p.GetHit(Mathf.Max(0,damage),owner,true);RecoveredConcreteRuntime.PushFrom(p,transform.position,explosionPushDistance,explosionPushDuration);}
    }
    private object GetTargets(PersonController owner, float radius) { var all=RecoveredConcreteRuntime.PersonsInRadius(transform.position,radius); all.RemoveAll(p=>p==owner||!IsEnemy(owner,p)); return all; }
    private static bool IsEnemy(PersonController owner, PersonController target) { return RecoveredConcreteRuntime.IsOpponent(owner,target); }

}
