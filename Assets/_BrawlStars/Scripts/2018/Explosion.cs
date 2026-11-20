// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Explosion.cs
// Metadata type index: 6887, token: 0x02000083

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Explosion : global::UnityEngine.MonoBehaviour
{
    public PersonController owner; // field token 0x040003F2 // TypeTree recovered: PPtr<$PersonController>
    public int damage; // field token 0x040003F3
    public UnityEngine.Collider colliderr; // field token 0x040003F4
    public AttackEffect attackEffect; // field token 0x040003F5

    private void OnEnable() { if (colliderr == null) colliderr = GetComponent<Collider>(); if (colliderr != null) colliderr.enabled = true; }
    private void OnTriggerEnter(global::UnityEngine.Collider other)
    {
        var p=RecoveredConcreteRuntime.PersonFromCollider(other); if(p==null||p==owner||!RecoveredConcreteRuntime.IsOpponent(owner,p))return;
        p.GetHit(Mathf.Max(0,damage),owner,true); if(colliderr!=null)colliderr.enabled=false;
    }
}
