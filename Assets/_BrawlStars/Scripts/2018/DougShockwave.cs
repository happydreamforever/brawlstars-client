// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/DougShockwave.cs
// Metadata type index: 6886, token: 0x02000082

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class DougShockwave : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject visual; // field token 0x040003EC
    public UnityEngine.GameObject enemyVisual; // field token 0x040003ED
    public float pushDistance; // field token 0x040003EE
    public float pushDuration; // field token 0x040003EF
    public int healPercent; // field token 0x040003F0
    public int flatHeal; // field token 0x040003F1

    public void Activate(PersonController owner, int damage, float radius)
    {
        if(visual!=null)visual.SetActive(true); if(enemyVisual!=null)enemyVisual.SetActive(owner is NPCController && ((NPCController)owner).enemy);
        var persons=RecoveredConcreteRuntime.PersonsInRadius(transform.position,radius);
        for(int i=0;i<persons.Count;i++)
        {
            var p=persons[i]; if(p==null||p==owner)continue;
            if(IsOpponent(owner,p)){p.GetHit(Mathf.Max(0,damage),owner,true);RecoveredConcreteRuntime.PushFrom(p,transform.position,pushDistance,pushDuration);}
            else {int heal=Mathf.Max(flatHeal,Mathf.RoundToInt(Mathf.Max(1,p.startHP)*Mathf.Max(0,healPercent)/100f));p.Heal(heal);}
        }
    }
    private static bool IsOpponent(PersonController owner, PersonController target) { return RecoveredConcreteRuntime.IsOpponent(owner,target); }

}
