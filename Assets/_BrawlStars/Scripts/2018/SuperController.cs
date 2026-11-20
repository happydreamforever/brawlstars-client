// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/SuperController.cs
// Metadata type index: 6972, token: 0x020000D7

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class SuperController : global::UnityEngine.MonoBehaviour
{
    public bool shot; // field token 0x040006C0
    public AttackEffect attackEffect; // field token 0x040006C1
    public bool heal; // field token 0x040006C2
    public int healHP; // field token 0x040006C3
    public bool includeBrawlerLevel; // field token 0x040006C4
    public bool dash; // field token 0x040006C5
    public FireFloor dashTrail; // field token 0x040006C6
    public float dashTrailLifetime; // field token 0x040006C7
    public float dashTrailSpacing; // field token 0x040006C8
    public UnityEngine.AudioClip dashSound; // field token 0x040006C9
    public UnityEngine.GameObject superDash; // field token 0x040006CA
    public int startDamage; // field token 0x040006CB

    public bool UsesForwardDash { get { return dash; } }

    public void ActivateSuper(PersonController personController, BrawlersConfig.BrawlerStruct brawlerStruct, float distance)
    {
        if (personController == null || personController.death) return;
        if (heal)
        {
            int amount = healHP;
            if (includeBrawlerLevel) amount += Mathf.Max(0, personController.level - 1) * Mathf.Max(1, healHP / 10);
            personController.Heal(Mathf.Max(1, amount));
        }
        if (shot && attackEffect != null)
        {
            attackEffect.owner = personController;
            int damage = brawlerStruct.superDamage > 0 ? brawlerStruct.superDamage : Mathf.Max(1, startDamage);
            float range = distance > 0f ? distance : brawlerStruct.superDistance;
            float travelDuration = PersonController.ResolveProjectileDuration(range,
                brawlerStruct.superBulletSpeed > 0f ? brawlerStruct.superBulletSpeed : personController.superBulletSpeed,
                brawlerStruct.superDuration > 0f ? brawlerStruct.superDuration : personController.superAttackDuration);
            attackEffect.isActive = true;
            attackEffect.PrepareTemplates();
            attackEffect.Attack(personController,
                travelDuration,
                brawlerStruct.superDelayBeforeShot,
                range,
                damage,
                brawlerStruct.superDistance > 0f ? brawlerStruct.superDistance : distance);
        }
        if (dash) StartCoroutine(ActivateDash(personController, brawlerStruct));
    }
    private global::System.Collections.IEnumerator ActivateDash(PersonController personController, BrawlersConfig.BrawlerStruct brawlerStruct)
    {
        float distance = brawlerStruct.superDistance > 0f ? brawlerStruct.superDistance : personController.superDistance;
        float duration = brawlerStruct.superDuration > 0f ? brawlerStruct.superDuration : Mathf.Max(0.15f, personController.superAttackDuration);
        Vector3 direction = ReconstructedCombatRuntime.SafeDirection(personController.aimDirection, personController.transform.forward);
        personController.Dash(direction, distance, duration);
        if (superDash != null) superDash.SetActive(true);
        if (dashTrail != null)
        {
            float spacing = Mathf.Max(0.05f, dashTrailSpacing);
            float elapsed = 0f;
            Vector3 last = personController.transform.position;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                if (Vector3.Distance(last, personController.transform.position) >= spacing)
                {
                    SpawnDashTrail(personController, personController.transform.position, Mathf.Max(1, startDamage));
                    last = personController.transform.position;
                }
                yield return null;
            }
        }
        else yield return new WaitForSeconds(duration);
        personController.EndDash();
        if (superDash != null) superDash.SetActive(false);
    }
    private void SpawnDashTrail(PersonController owner, global::UnityEngine.Vector3 position, int burnDamage)
    {
        if (dashTrail == null) return;
        var trail = Instantiate(dashTrail, position, Quaternion.identity);
        trail.gameObject.SetActive(true);
        Destroy(trail.gameObject, dashTrailLifetime > 0f ? dashTrailLifetime : 2f);
    }
}
