// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/RicochetAim.cs
// Metadata type index: 6955, token: 0x020000C7

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class RicochetAim : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.Transform origAim; // field token 0x0400067C
    public UnityEngine.Transform ricochetAim; // field token 0x0400067D
    public float width; // field token 0x0400067E
    public float rightLeftPos; // field token 0x0400067F

    private void Start() { SetJustAim(0f); }
    public void SetJustAim(float origDistance)
    {
        if (origAim != null) { origAim.gameObject.SetActive(true); var s=origAim.localScale; s.z=Mathf.Max(0f,origDistance); origAim.localScale=s; }
        if (ricochetAim != null) ricochetAim.gameObject.SetActive(false);
    }
    public void SetRicochet(global::UnityEngine.Vector3 ricochetPos, float origDistance, float ricochetDistance)
    {
        SetJustAim(origDistance);
        if (ricochetAim == null) return;
        ricochetAim.gameObject.SetActive(true); ricochetAim.position = ricochetPos;
        var s=ricochetAim.localScale; s.x=Mathf.Max(0.01f,width); s.z=Mathf.Max(0f,ricochetDistance); ricochetAim.localScale=s;
        Vector3 dir = transform.position - ricochetPos; dir.y=0f; if(dir.sqrMagnitude>0.0001f)ricochetAim.rotation=Quaternion.LookRotation(dir.normalized,Vector3.up);
        ricochetAim.Translate(Vector3.right * rightLeftPos, Space.Self);
    }

}
