// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/AttackController.cs
// Metadata type index: 6795, token: 0x02000027

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class AttackController : global::UnityEngine.MonoBehaviour
{
    public AttackEffect[] attackEffects; // field token 0x04000116
    public int numAttacks; // field token 0x04000117
    public PlayerInfo playerInfo; // field token 0x04000118
    public bool canAttack; // field token 0x04000119
    public PersonController owner; // field token 0x0400011A
    public int attacksNow; // field token 0x0400011B
    public float reload; // field token 0x0400011C
    public int index; // field token 0x0400011D

    private void Start()
    {
        owner = owner != null ? owner : GetComponentInParent<PersonController>();
        if (owner != null) playerInfo = owner.playerInfo;
        numAttacks = Mathf.Max(1, numAttacks);
        attacksNow = Mathf.Clamp(attacksNow <= 0 ? numAttacks : attacksNow, 0, numAttacks);
        reload = 0f;
        canAttack = true;
        UpdateUI();
    }
    private void FixedUpdate()
    {
        CheckReload();
    }
    public void FullReload()
    {
        attacksNow = Mathf.Max(1, numAttacks);
        reload = 0f;
        canAttack = true;
        UpdateUI();
    }
    public void CancelAttack()
    {
        canAttack = false;
        reload = 0f;
    }
    public void SetAttackEffects(AttackEffect[] attackEffects, int numAttacks)
    {
        this.attackEffects = attackEffects ?? Array.Empty<AttackEffect>();
        this.numAttacks = Mathf.Max(1, numAttacks);
        FullReload();
    }
    public void SwitchAttackEffects(AttackEffect[] attackEffects, int numAttacks, PersonController newOwner)
    {
        owner = newOwner;
        playerInfo = owner != null ? owner.playerInfo : null;
        SetAttackEffects(attackEffects, numAttacks);
        if (this.attackEffects != null)
            for (int i = 0; i < this.attackEffects.Length; i++)
                if (this.attackEffects[i] != null)
                {
                    this.attackEffects[i].owner = owner;
                    // isActive is runtime-only in the original bundles and therefore
                    // deserializes false unless the reconstructed runtime restores it.
                    this.attackEffects[i].isActive = true;
                    this.attackEffects[i].PrepareTemplates();
                }
    }
    public void SetToEnemyBullet()
    {
        // Enemy visual/projectile selection is owned by AttackEffect; this mirrors the
        // recovered separation between AttackController and AttackEffect.
        if (attackEffects == null) return;
        for (int i = 0; i < attackEffects.Length; i++)
            if (attackEffects[i] != null) attackEffects[i].SetEnemyVisual();
    }
    public void Attack(PersonController owner, float duration, float delay, float distance, int attackDamage, float maxDistance)
    {
        if (!canAttack || attacksNow <= 0 || attackEffects == null || attackEffects.Length == 0) return;
        this.owner = owner != null ? owner : this.owner;
        if (this.owner == null || this.owner.death) return;

        var effect = attackEffects[Mathf.Abs(index) % attackEffects.Length];
        index = (index + 1) % Mathf.Max(1, attackEffects.Length);
        if (effect == null) return;

        attacksNow--;
        reload = 0f;
        canAttack = attacksNow > 0;
        effect.owner = this.owner;
        effect.Attack(this.owner, duration, delay, distance, attackDamage, maxDistance);
        UpdateUI();
    }
    private void UpdateUI()
    {
        if (playerInfo == null || playerInfo.bulletsReload == null) return;
        for (int i = 0; i < playerInfo.bulletsReload.Length; i++)
        {
            var image = playerInfo.bulletsReload[i];
            if (image == null) continue;
            if (i < attacksNow) image.fillAmount = 1f;
            else if (i == attacksNow && attacksNow < numAttacks)
                image.fillAmount = owner != null && owner.attackReload > 0f ? Mathf.Clamp01(reload / owner.attackReload) : 0f;
            else image.fillAmount = 0f;
        }
    }
    private void CheckReload()
    {
        if (attacksNow >= numAttacks) { canAttack = true; reload = 0f; return; }
        float reloadTime = owner != null ? Mathf.Max(0.05f, owner.attackReload) : 1f;
        reload += Time.fixedDeltaTime;
        while (reload >= reloadTime && attacksNow < numAttacks)
        {
            reload -= reloadTime;
            attacksNow++;
        }
        canAttack = attacksNow > 0;
        UpdateUI();
    }
    public bool IsBallistic()
    {
        if (attackEffects == null || attackEffects.Length == 0) return false;
        var effect = attackEffects[Mathf.Abs(index) % attackEffects.Length];
        if (effect == null) return false;
        return effect.attackType == AttackEffect.AttackType.Ballistic ||
               effect.attackType == AttackEffect.AttackType.GromBallistic ||
               effect.attackType == AttackEffect.AttackType.BallisticNoRotate;
    }

}
