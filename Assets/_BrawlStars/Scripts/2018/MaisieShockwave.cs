// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/MaisieShockwave.cs
// Metadata type index: 6923, token: 0x020000A6

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class MaisieShockwave : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject visual; // field token 0x04000528
    public UnityEngine.GameObject visualEnemy; // field token 0x04000529
    public float pushDistance; // field token 0x0400052A
    public float pushDuration; // field token 0x0400052B
    public float delay; // field token 0x0400052C

    private void OnEnable() { if (visual != null) visual.SetActive(false); if (visualEnemy != null) visualEnemy.SetActive(false); }
    public void Activate(PersonController owner, int damage, float radius)
    {
        bool enemy=owner is NPCController && ((NPCController)owner).enemy; if(visual!=null)visual.SetActive(!enemy);if(visualEnemy!=null)visualEnemy.SetActive(enemy);
        StartCoroutine(Shock(owner,damage,radius));
    }
    private IEnumerator Shock(PersonController owner,int damage,float radius)
    {
        if(delay>0f)yield return new WaitForSeconds(delay);
        var persons=RecoveredConcreteRuntime.PersonsInRadius(transform.position,radius);
        for(int i=0;i<persons.Count;i++){var p=persons[i];if(p==null||p==owner||!IsOpponent(owner,p))continue;p.GetHit(Mathf.Max(0,damage),owner,true);RecoveredConcreteRuntime.PushFrom(p,transform.position,pushDistance,pushDuration);}
        yield return new WaitForSeconds(0.25f); if(visual!=null)visual.SetActive(false);if(visualEnemy!=null)visualEnemy.SetActive(false);
    }
    private static bool IsOpponent(PersonController owner, PersonController target) { return RecoveredConcreteRuntime.IsOpponent(owner,target); }

}
