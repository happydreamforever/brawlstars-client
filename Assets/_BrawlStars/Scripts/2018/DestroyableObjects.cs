// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/DestroyableObjects.cs
// Metadata type index: 6885, token: 0x02000081

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class DestroyableObjects : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.Collider collider_; // field token 0x040003E5
    public bool isFaded; // field token 0x040003E6
    public bool noChangeActiveGO; // field token 0x040003E7
    public UnityEngine.GameObject[] variantsVisual; // field token 0x040003E8
    public UnityEngine.GameObject[] variantsFadeVisual; // field token 0x040003E9
    public UnityEngine.GameObject destroy; // field token 0x040003EA
    // field bool <IsDestroyed>k__BackingField (token 0x040003EB)

    public bool IsDestroyed { get; set; }

    private void Start()
    {
        if (collider_ == null) collider_ = GetComponent<Collider>();
        IsDestroyed = false; isFaded = false;
        if (variantsVisual != null && variantsVisual.Length > 0)
        {
            int selected = UnityEngine.Random.Range(0, variantsVisual.Length);
            for (int i=0;i<variantsVisual.Length;i++) if (variantsVisual[i]!=null) variantsVisual[i].SetActive(i==selected);
        }
        if (variantsFadeVisual != null) for(int i=0;i<variantsFadeVisual.Length;i++) if(variantsFadeVisual[i]!=null) variantsFadeVisual[i].SetActive(false);
        if (destroy != null) destroy.SetActive(false);
    }
    public void Destroy()
    {
        if (IsDestroyed) return; IsDestroyed = true;
        if (collider_ != null) collider_.enabled = false;
        if (variantsVisual != null) for(int i=0;i<variantsVisual.Length;i++) if(variantsVisual[i]!=null) variantsVisual[i].SetActive(false);
        if (variantsFadeVisual != null) for(int i=0;i<variantsFadeVisual.Length;i++) if(variantsFadeVisual[i]!=null) variantsFadeVisual[i].SetActive(false);
        if (destroy != null) destroy.SetActive(true);
        var holder = FindFirstObjectByType<GrassHolder>(); if (holder != null) holder.GrassDestroyed(this);
        if (!noChangeActiveGO) gameObject.SetActive(false);
    }
    public void Fade()
    {
        if (IsDestroyed || isFaded) return; isFaded = true;
        if (variantsVisual != null) for(int i=0;i<variantsVisual.Length;i++) if(variantsVisual[i]!=null) variantsVisual[i].SetActive(false);
        if (variantsFadeVisual != null) for(int i=0;i<variantsFadeVisual.Length;i++) if(variantsFadeVisual[i]!=null) variantsFadeVisual[i].SetActive(true);
    }
    public void NotFade()
    {
        if (IsDestroyed || !isFaded) return; isFaded = false;
        if (variantsFadeVisual != null) for(int i=0;i<variantsFadeVisual.Length;i++) if(variantsFadeVisual[i]!=null) variantsFadeVisual[i].SetActive(false);
        if (variantsVisual != null && variantsVisual.Length > 0)
        {
            bool any=false; for(int i=0;i<variantsVisual.Length;i++) if(variantsVisual[i]!=null&&variantsVisual[i].activeSelf) any=true;
            if(!any&&variantsVisual[0]!=null) variantsVisual[0].SetActive(true);
        }
    }
    private void OnTriggerStay(global::UnityEngine.Collider other)
    {
        var p=RecoveredConcreteRuntime.PersonFromCollider(other); if(p==null || p.death) return;
        var holder=FindFirstObjectByType<GrassHolder>(); if(holder!=null) holder.PlayerInsideGrass(this,p.transform.position);
    }
    private void OnTriggerExit(global::UnityEngine.Collider other)
    {
        var p=RecoveredConcreteRuntime.PersonFromCollider(other); if(p==null) return;
        var holder=FindFirstObjectByType<GrassHolder>(); if(holder!=null) holder.PlayerExitedGrass(this);
    }

}
