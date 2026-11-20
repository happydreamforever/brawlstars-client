// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/AttackEffect.cs
// Metadata type index: 6800, token: 0x02000028

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class AttackEffect : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject attackEffect; // field token 0x0400011E
    public UnityEngine.GameObject[] bullets; // field token 0x0400011F
    public UnityEngine.GameObject[] enemyBullets; // field token 0x04000120
    public AttackEffect.AttackType attackType; // field token 0x04000121
    public float delayBetweenBullets; // field token 0x04000122
    public float startXOffsetBulletSpawn; // field token 0x04000123
    public float betweenBulletsOffset; // field token 0x04000124
    public float addDelay; // field token 0x04000125
    public float angleBetweenBullets; // field token 0x04000126
    public float ballisticBulletPositionOffset; // field token 0x04000127
    public float ballisticBulletAngle; // field token 0x04000128
    public PersonController owner; // field token 0x04000129
    public bool isRotating; // field token 0x0400012A
    public bool isHeal; // field token 0x0400012B
    public bool isPushForward; // field token 0x0400012C
    public float pushDistance; // field token 0x0400012D
    public float pushSpeed; // field token 0x0400012E
    public bool overridedStasts; // field token 0x0400012F
    public float damageOverride; // field token 0x04000130
    public UnityEngine.AudioClip shotSoundOverride; // field token 0x04000131
    public MaisieShockwave maisieShockwave; // field token 0x04000132
    public JackySuper jackySuper; // field token 0x04000133
    public DougShockwave dougShockwave; // field token 0x04000134
    public bool isActive; // field token 0x04000135

    private bool templatesPrepared;

    public void PrepareTemplates()
    {
        if (templatesPrepared) return;
        templatesPrepared = true;
        HideNestedTemplates(bullets);
        HideNestedTemplates(enemyBullets);
        if (attackEffect != null && attackEffect.transform.IsChildOf(transform))
            attackEffect.SetActive(false);
    }

    private void HideNestedTemplates(GameObject[] source)
    {
        if (source == null) return;
        for (int i = 0; i < source.Length; i++)
        {
            var template = source[i];
            if (template != null && template.transform.IsChildOf(transform))
                template.SetActive(false);
        }
    }

    public void SetEnemyVisual()
    {
        // Enemy projectile prefabs are a separately serialized array in the shipped client.
        // This method is invoked while preparing an enemy attack effect, so make that visual
        // selection persistent for subsequent shots while retaining the original array itself.
        if (enemyBullets != null && enemyBullets.Length > 0)
            bullets = enemyBullets;
    }
    public void Attack(PersonController owner, float duration, float delay, float distance, int damage, float maxDistance)
    {
        PrepareTemplates();
        if (!isActive) return;
        this.owner = owner != null ? owner : this.owner;
        if (this.owner == null || this.owner.death) return;

        // Several shipped brawlers keep their AttackEffect component on an inactive
        // muzzle/template object.  An inactive MonoBehaviour cannot own a coroutine,
        // but its transform and serialized projectile references are still the exact
        // attack data we need.  Run the routine on the active person in that case.
        var routine = FireRoutine(duration, delay,
            Mathf.Min(distance, maxDistance > 0f ? maxDistance : distance), damage);
        if (isActiveAndEnabled && gameObject.activeInHierarchy) StartCoroutine(routine);
        else this.owner.StartCoroutine(routine);
    }

    private IEnumerator FireRoutine(float duration, float delay, float distance, int damage)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay + Mathf.Max(0f, addDelay));

        if (attackEffect != null)
        {
            var fx = Instantiate(attackEffect, owner.transform.position, owner.transform.rotation, owner.transform);
            fx.transform.localScale = attackEffect.transform.lossyScale;
            fx.SetActive(true);
            if (duration > 0f) Destroy(fx, duration + 1f);
        }

        if (isPushForward && pushDistance > 0f)
            owner.Push(owner.aimDirection, pushDistance, pushSpeed > 0f ? pushDistance / pushSpeed : 0.2f);

        // Jacky and Doug intentionally do not serialize conventional bullet
        // prefabs: their basic attacks are radial shockwaves.  Preserve that exact
        // distinction while still routing them through the common attack pipeline.
        if (attackType == AttackType.JackyAttack)
        {
            RecoveredConcreteRuntime.DamageArea(owner, owner.transform.position,
                Mathf.Max(0.5f, distance), Mathf.Max(0, damage), false);
            yield break;
        }
        if (attackType == AttackType.DougAttack && dougShockwave != null)
        {
            dougShockwave.Activate(owner, Mathf.Max(0, damage), Mathf.Max(0.5f, distance));
            yield break;
        }
        if (attackType == AttackType.JackySuper && jackySuper != null)
        {
            jackySuper.Activate(owner, Mathf.Max(0, damage), Mathf.Max(0.5f, distance));
            yield break;
        }
        if (attackType == AttackType.MaisieSuper && maisieShockwave != null)
        {
            maisieShockwave.Activate(owner, Mathf.Max(0, damage), Mathf.Max(0.5f, distance));
            yield break;
        }

        GameObject[] source = ChooseProjectileSet();
        if (source == null || source.Length == 0)
        {
            // Some recovered attack types (Jacky/Doug/Maisie) are effect-only and do not
            // necessarily carry conventional bullet prefabs.
            yield break;
        }

        bool spread = IsSpreadType(attackType);
        bool ballistic = attackType == AttackType.Ballistic || attackType == AttackType.GromBallistic || attackType == AttackType.BallisticNoRotate;
        bool grom = attackType == AttackType.GromBallistic;
        bool ballisticNoRotate = attackType == AttackType.BallisticNoRotate;

        float center = (source.Length - 1) * 0.5f;
        for (int i = 0; i < source.Length; i++)
        {
            var prefab = source[i];
            if (prefab == null) continue;
            float angle = spread ? (i - center) * angleBetweenBullets : 0f;
            SpawnProjectile(prefab, angle, duration, distance, damage, ballistic, grom, ballisticNoRotate);
            if (delayBetweenBullets > 0f && !spread) yield return new WaitForSeconds(delayBetweenBullets);
        }
    }

    private GameObject[] ChooseProjectileSet()
    {
        var npc = owner as NPCController;
        bool useEnemy = npc != null && npc.enemy && enemyBullets != null && enemyBullets.Length > 0;
        return useEnemy ? enemyBullets : bullets;
    }

    private static bool IsSpreadType(AttackType type)
    {
        return type == AttackType.SectorShelly || type == AttackType.SectorBull ||
               type == AttackType.SectorPoco || type == AttackType.SectorRosa ||
               type == AttackType.SectorDarryl || type == AttackType.SectorGriff ||
               type == AttackType.GaleStyle || type == AttackType.RuffsStyle;
    }

    private void SpawnProjectile(GameObject prefab, float yAngle, float duration, float distance, int damage, bool ballistic, bool grom, bool ballisticNoRotate)
    {
        Vector3 forward = ReconstructedCombatRuntime.SafeDirection(owner.aimDirection, owner.transform.forward);
        Quaternion rotation = Quaternion.LookRotation(forward, Vector3.up) * Quaternion.Euler(0f, yAngle + ballisticBulletAngle, 0f);
        Vector3 right = rotation * Vector3.right;
        // These projectile references are nested beneath Main Rig/Spine Root in the
        // shipped character prefab.  Spawn at that recovered muzzle anchor rather
        // than at the person's feet, where the map would hide the projectile.
        Vector3 spawn = transform.position + rotation * Vector3.forward * Mathf.Max(0f, ballisticBulletPositionOffset);
        if (startXOffsetBulletSpawn != 0f) spawn += right * startXOffsetBulletSpawn;

        Vector3 recoveredWorldScale = prefab.transform.lossyScale;
        var go = Instantiate(prefab, spawn, rotation);
        go.transform.localScale = recoveredWorldScale;
        var bullet = go.GetComponent<Bullet>();
        if (bullet == null) bullet = go.GetComponentInChildren<Bullet>(true);
        if (bullet == null) { Destroy(go); return; }
        go.SetActive(true);

        int finalDamage = overridedStasts ? Mathf.RoundToInt(damageOverride) : damage;
        if (isHeal) { bullet.isHeal = true; bullet.isHealOwner = false; }
        bullet.Attack(owner, distance, Mathf.Max(0.03f, duration), finalDamage, ballistic, bullet.ricochet, isRotating, grom, ballisticNoRotate);
    }


    public enum AttackType
    {
        SectorShelly = 0,
        Line = 1,
        ColtStyle = 2,
        SectorBull = 3,
        Ballistic = 4,
        BoStyle = 5,
        SectorPoco = 6,
        SectorRosa = 7,
        RicoStyle = 8,
        SectorDarryl = 9,
        _8BitStyle = 10,
        NoMove = 11,
        BoStyleOneSound = 12,
        GromBallistic = 13,
        RuffsStyle = 14,
        GaleStyle = 15,
        ColtStyleOneSound = 16,
        SectorGriff = 17,
        BallisticNoRotate = 18,
        OtisStyle = 19,
        TaraSuper = 20,
        MaisieSuper = 21,
        MegMechStyle = 22,
        StuStyle = 23,
        JackyAttack = 24,
        JackySuper = 25,
        DougAttack = 26
    }
}
