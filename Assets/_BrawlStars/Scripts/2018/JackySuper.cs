// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/JackySuper.cs
// Metadata type index: 6914, token: 0x0200009C

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class JackySuper : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject visual; // field token 0x040004E9
    public float pullRadius; // field token 0x040004EA
    public float pullDuration; // field token 0x040004EB
    public float pullDistance; // field token 0x040004EC
    public UnityEngine.AudioClip activationSound; // field token 0x040004ED

    public void Activate(PersonController owner, int damage, float radius) { StartCoroutine(ActivateRoutine(owner,damage,radius)); }
    private global::System.Collections.IEnumerator ActivateRoutine(PersonController owner, int damage, float radius)
    {
        if(visual!=null)visual.SetActive(true); if(activationSound!=null)AudioSource.PlayClipAtPoint(activationSound,transform.position);
        float elapsed=0f,duration=Mathf.Max(0.05f,pullDuration);while(elapsed<duration){PullTargets(owner,radius);elapsed+=Time.deltaTime;yield return null;}
        DamageTargets(owner,damage,radius);if(visual!=null)visual.SetActive(false);
    }
    private void PullTargets(PersonController owner, float radius)
    {
        var targets=RecoveredConcreteRuntime.PersonsInRadius(transform.position,Mathf.Max(radius,pullRadius));float step=Mathf.Max(0f,pullDistance)*Time.deltaTime/Mathf.Max(0.05f,pullDuration);
        for(int i=0;i<targets.Count;i++){var p=targets[i];if(p==owner||!IsOpponent(owner,p))continue;RecoveredConcreteRuntime.PullTo(p,transform.position,step,Time.deltaTime);}
    }
    private void DamageTargets(PersonController owner, int damage, float radius) { RecoveredConcreteRuntime.DamageArea(owner,transform.position,radius,damage,true); }
    private object GetTargets(PersonController owner, float radius) { var all=RecoveredConcreteRuntime.PersonsInRadius(transform.position,radius);all.RemoveAll(p=>p==owner||!IsOpponent(owner,p));return all; }
    private static bool IsOpponent(PersonController owner, PersonController target) { return RecoveredConcreteRuntime.IsOpponent(owner,target); }

}
