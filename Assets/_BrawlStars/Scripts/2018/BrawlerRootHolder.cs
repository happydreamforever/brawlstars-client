// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/BrawlerRootHolder.cs
// Metadata type index: 6822, token: 0x02000042

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BrawlerRootHolder : global::UnityEngine.MonoBehaviour
{
    public BrawlersConfig.Brawler brawler; // field token 0x040001FC
    public UnityEngine.Vector3 offsetAttackQuanterion; // field token 0x040001FD
    public UnityEngine.Animations.RotationConstraint[] spineRotationConstraint; // field token 0x040001FE // TypeTree recovered: vector
    public UnityEngine.Transform spineRoot; // field token 0x040001FF
    public UnityEngine.Animator animator; // field token 0x04000200
    public SuperController superController; // field token 0x04000201
    public int numAttacks; // field token 0x04000202
    public AttackEffect[] attackEffects; // field token 0x04000203
    public UnityEngine.SkinnedMeshRenderer[] skinnedMeshRenderers; // field token 0x04000204
    public UnityEngine.MeshRenderer[] meshRenderers; // field token 0x04000205
    public SkinObjects[] skins; // field token 0x04000206
    public float timeDash; // field token 0x04000207
    public float timeIncreaseDistance; // field token 0x04000208
    public float increaseDistance; // field token 0x04000209
    public bool walkOnWater; // field token 0x0400020A
    public string OutlineMaskShaderName; // field token 0x0400020B
    public string OutlineFillShaderName; // field token 0x0400020C

    public void SetSkin(int i)
    {
        if (skins == null || skins.Length == 0) return;
        i = Mathf.Clamp(i, 0, skins.Length - 1);
        Transform selectedRoot = skins[i].root;
        for (int n = 0; n < skins.Length; n++)
        {
            var item = skins[n];
            if (item.skin != null && item.skin.activeSelf != (n == i)) item.skin.SetActive(n == i);

            // The shipped prefab contains one aiming constraint per skin.  Leaving
            // all of them enabled makes several skin-specific offsets fight over the
            // same spine and pulls arms/legs away from the animated body.
            if (spineRotationConstraint != null && n < spineRotationConstraint.Length)
            {
                var constraint = spineRotationConstraint[n];
                if (constraint != null)
                {
                    bool selectedConstraint = n == i;
                    constraint.enabled = selectedConstraint;
                    constraint.constraintActive = selectedConstraint;
                }
            }

            // Most costumes share a skeleton.  A few (for example Colt/Bull SSC
            // skins) carry an additional skeleton beside it; keep only the selected
            // independent root alive so its loose bones cannot render/animate too.
            Transform candidateRoot = item.root;
            if (candidateRoot != null && candidateRoot != selectedRoot &&
                (selectedRoot == null || !selectedRoot.IsChildOf(candidateRoot)))
                candidateRoot.gameObject.SetActive(false);
        }
        if (selectedRoot != null) selectedRoot.gameObject.SetActive(true);
        var selected = skins[i];
        if (selected.animatorController != null && animator != null && animator.runtimeAnimatorController != selected.animatorController)
            animator.runtimeAnimatorController = selected.animatorController;
        if (selected.avatar != null && animator != null && animator.avatar != selected.avatar)
            animator.avatar = selected.avatar;
        if (selected.material != null)
        {
            if (skinnedMeshRenderers != null) for (int n = 0; n < skinnedMeshRenderers.Length; n++) if (skinnedMeshRenderers[n] != null) skinnedMeshRenderers[n].material = selected.material;
            if (meshRenderers != null) for (int n = 0; n < meshRenderers.Length; n++) if (meshRenderers[n] != null) meshRenderers[n].material = selected.material;
        }
    }
    private static bool TryGetAlpha(global::UnityEngine.Material mat, object alpha)
    {
        return mat != null && (mat.HasProperty("_BaseColor") || mat.HasProperty("_Color"));
    }
    public void NoSkin()
    {
        if (skins == null) return;
        for (int i = 0; i < skins.Length; i++) if (skins[i].skin != null) skins[i].skin.SetActive(false);
    }
    private void OnEnable()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (attackEffects != null) for (int i = 0; i < attackEffects.Length; i++) if (attackEffects[i] != null) attackEffects[i].isActive = true;
    }

}
