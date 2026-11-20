// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/PersonController.cs
// Metadata type index: 6937, token: 0x020000B1

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PersonController : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.Transform visual; // field token 0x04000596
    public UnityEngine.Rigidbody rb; // field token 0x04000597
    public AttackController attackController; // field token 0x04000598
    public object brawler; // field token 0x04000599
    public UnityEngine.GameObject healEffect; // field token 0x0400059A
    public PlayerInfo playerInfo; // field token 0x0400059B
    public int level; // field token 0x0400059C
    public float heightUI; // field token 0x0400059D
    public int startHP; // field token 0x0400059E
    public float speed; // field token 0x0400059F
    public UnityEngine.Animator animator; // field token 0x040005A0
    public UnityEngine.Collider coll; // field token 0x040005A1
    public UnityEngine.Vector3 offsetAttackQuanterion; // field token 0x040005A2
    public UnityEngine.Animations.RotationConstraint spineRotationConstraint; // field token 0x040005A3
    public UnityEngine.Transform spineRoot; // field token 0x040005A4
    public float attackReload; // field token 0x040005A5
    public float attackDelayBeforeShot; // field token 0x040005A6
    public float attackDelayBetweenShots; // field token 0x040005A7
    public bool attackFixWeight; // field token 0x040005A8
    public int attackDamage; // field token 0x040005A9
    public float bulletSpeed; // field token 0x040005AA
    public float attackDuration; // field token 0x040005AB
    public float attackDistance; // field token 0x040005AC
    public float backRotateDuration; // field token 0x040005AD
    public UnityEngine.GameObject deathEffect; // field token 0x040005AE
    public bool moveActivate; // field token 0x040005AF
    public UnityEngine.Vector3 aimDirection; // field token 0x040005B0
    public UnityEngine.Vector3 moveDirection; // field token 0x040005B1
    public int hp; // field token 0x040005B2
    public bool death; // field token 0x040005B3
    public bool canHide; // field token 0x040005B4
    public bool inGrass; // field token 0x040005B5
    public DG.Tweening.Tween hideTween; // field token 0x040005B6
    public float superChargeFromHit; // field token 0x040005B7
    public float superChargeFromSuperHit; // field token 0x040005B8
    public float superDistance; // field token 0x040005B9
    public bool superAimFixWeight; // field token 0x040005BA
    public float superReady; // field token 0x040005BB
    public float superDelayBeforeShot; // field token 0x040005BC
    public float superAttackDuration; // field token 0x040005BD
    public float superBulletSpeed; // field token 0x040005BE
    public SuperController superController; // field token 0x040005BF
    public bool superPreparing; // field token 0x040005C0
    public bool superStopFromWalls; // field token 0x040005C1
    public bool aimFixed; // field token 0x040005C2
    public bool superMyself; // field token 0x040005C3
    public bool superMyselfAttackNow; // field token 0x040005C4
    public UnityEngine.GameObject shieldGameObject; // field token 0x040005C5
    public bool shield; // field token 0x040005C6
    public DG.Tweening.Tween healTween; // field token 0x040005C7
    public BrawlersConfig.BrawlerStruct brawlerStruct; // field token 0x040005C8
    public SkinObjects[] skins; // field token 0x040005C9
    public int skin; // field token 0x040005CA
    public int gemCount; // field token 0x040005CB
    public int showdownBoostCount; // field token 0x040005CC
    public UnityEngine.GameObject superReadyRing; // field token 0x040005CD
    public UnityEngine.GameObject superActiveRing; // field token 0x040005CE
    public float timeDashNow; // field token 0x040005CF
    public bool readyDoubleDash; // field token 0x040005D0
    public float timeChargeDistanceNow; // field token 0x040005D1
    public bool push; // field token 0x040005D2
    public UnityEngine.Vector3 pushDirection; // field token 0x040005D3
    public float pushDistance; // field token 0x040005D4
    public float pushDuration; // field token 0x040005D5
    public bool dashForward; // field token 0x040005D6
    public BrawlerRootHolder rootHolder; // field token 0x040005D7
    public int currentMegBaseHP; // field token 0x040005D8
    public int currentMegBaseAttackDamage; // field token 0x040005D9
    public bool hasBall; // field token 0x040005DA
    public object actionOnDie; // field token 0x040005DB
    public float attackDistanceStart; // field token 0x040005DC
    public DG.Tweening.Tween currentTween; // field token 0x040005DD
    public DG.Tweening.Tween spineRotateTween; // field token 0x040005DE
    public DG.Tweening.Tween attackTween; // field token 0x040005DF
    public DG.Tweening.Tween lastAttackTween; // field token 0x040005E0
    public bool delayBeforeAttacks; // field token 0x040005E1
    public int delayedAttacks; // field token 0x040005E2
    public DG.Tweening.Tween spawnAfterDieDelay; // field token 0x040005E3
    public UnityEngine.GameObject poisonEffect; // field token 0x040005E4
    public bool isPoison; // field token 0x040005E5
    public float poisonDuration; // field token 0x040005E6
    public int poisonDamage; // field token 0x040005E7
    public DG.Tweening.Tween poisonTween; // field token 0x040005E8
    public float startSpeed; // field token 0x040005E9
    public bool revival; // field token 0x040005EA
    public DG.Tweening.Tween reviveTween; // field token 0x040005EB
    public UnityEngine.Animator revivalMark; // field token 0x040005EC
    public int bountyStars; // field token 0x040005ED

    // Runtime-only state used to restore exactly the renderers that were visible
    // before death.  Re-enabling every renderer would also reveal alternate skins,
    // weapons and projectile templates contained in the recovered prefab.
    private readonly List<Renderer> runtimeDeathRenderers = new List<Renderer>();
    private Coroutine runtimeRespawn;

    public virtual void Awake()
    {
        rb = rb != null ? rb : GetComponent<Rigidbody>();
        coll = coll != null ? coll : GetComponent<Collider>();
        animator = animator != null ? animator : GetComponentInChildren<Animator>();
        attackController = attackController != null ? attackController : GetComponent<AttackController>();
        rootHolder = rootHolder != null ? rootHolder : GetComponentInChildren<BrawlerRootHolder>(true);
        if (rootHolder != null)
        {
            if (animator == null) animator = rootHolder.animator;
            superController = superController != null ? superController : rootHolder.superController;
            offsetAttackQuanterion = rootHolder.offsetAttackQuanterion;
            if (rootHolder.spineRoot != null) spineRoot = rootHolder.spineRoot;
            if (rootHolder.attackEffects != null && attackController != null)
                attackController.SwitchAttackEffects(rootHolder.attackEffects, rootHolder.numAttacks, this);
        }

        if (startHP <= 0 && brawlerStruct.hp > 0) startHP = brawlerStruct.hp;
        if (speed <= 0f && brawlerStruct.speed > 0f) speed = brawlerStruct.speed;
        if (attackDamage <= 0 && brawlerStruct.attackDamage > 0) attackDamage = brawlerStruct.attackDamage;
        if (attackReload <= 0f && brawlerStruct.attackReload > 0f) attackReload = brawlerStruct.attackReload;
        if (attackDistance <= 0f && brawlerStruct.attackDistance > 0f) attackDistance = brawlerStruct.attackDistance;
        if (attackDuration <= 0f && brawlerStruct.attackDuration > 0f) attackDuration = brawlerStruct.attackDuration;
        if (bulletSpeed <= 0f && brawlerStruct.bulletSpeed > 0f) bulletSpeed = brawlerStruct.bulletSpeed;

        hp = startHP > 0 ? startHP : Mathf.Max(1, hp);
        startSpeed = speed;
        attackDistanceStart = attackDistance;
        moveActivate = true;
        death = false;
        canHide = true;
        ResetSuperCharge();
        UpdateHpUI();
    }
    public virtual void Update()
    {
        SetPositionPlayerInfo();
        if (superReadyRing != null) superReadyRing.SetActive(superReady >= 1f && !death);
        if (superActiveRing != null) superActiveRing.SetActive(superPreparing && !death);
    }
    public virtual void FixedUpdate()
    {
        if (death) return;
        if (push)
        {
            float pushSpeedNow = pushDuration > 0f ? pushDistance / pushDuration : pushDistance;
            Vector3 delta = ReconstructedCombatRuntime.SafeDirection(pushDirection, transform.forward) * pushSpeedNow * Time.fixedDeltaTime;
            if (rb != null) rb.MovePosition(rb.position + delta); else transform.position += delta;
            pushDistance = Mathf.Max(0f, pushDistance - delta.magnitude);
            if (pushDistance <= 0.001f) { push = false; moveActivate = true; }
            return;
        }
        Walk(moveActivate && moveDirection.sqrMagnitude > 0.0001f);
    }
    private void SetAimLength(float distance)
    {
        attackDistance = Mathf.Max(0f, distance);
    }
    public void EndDash()
    {
        dashForward = false;
        push = false;
        moveActivate = true;
    }
    protected virtual void Walk(bool withMove)
    {
        if (!withMove || death || !moveActivate)
        {
            SetAnimatorBool("Walk", false);
            return;
        }
        Vector3 dir = ReconstructedCombatRuntime.SafeDirection(moveDirection, Vector3.zero);
        if (moveDirection.sqrMagnitude < 0.0001f) return;
        Vector3 delta = dir * NormalizeMovementSpeed(speed) * Time.fixedDeltaTime;
        if (rb != null) rb.MovePosition(rb.position + delta); else transform.position += delta;
        if (visual != null && dir.sqrMagnitude > 0.0001f)
            visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(dir, Vector3.up), 14f * Time.fixedDeltaTime);
        SetAnimatorBool("Walk", true);
    }

    // The shipped client stores movement as Brawl map units (roughly 300 units per
    // recovered one-tile grid cell).  Feeding values such as Shelly's 770 directly
    // into Unity metres/second moves a character across the whole map in one tick.
    public static float NormalizeMovementSpeed(float configuredSpeed)
    {
        float value = Mathf.Max(0f, configuredSpeed);
        return value > 50f ? value / 300f : value;
    }
    public void StopWalk()
    {
        moveDirection = Vector3.zero;
        SetAnimatorBool("Walk", false);
        if (rb != null) rb.linearVelocity = Vector3.zero;
    }
    protected void Attack(global::UnityEngine.Quaternion aimRotation, bool checkComplete, float ballisticDistance, bool npc, bool super, object severalAttack)
    {
        if (death) return;
        Vector3 direction = aimRotation * Vector3.forward;
        aimDirection = ReconstructedCombatRuntime.SafeDirection(direction, transform.forward);
        if (visual != null) visual.rotation = Quaternion.LookRotation(aimDirection, Vector3.up);

        if (super)
        {
            if (superReady < 1f) return;
            SuperActivate(ballisticDistance > 0f ? ballisticDistance : superDistance);
            return;
        }

        if (attackController == null) return;
        float range = ballisticDistance > 0f ? Mathf.Min(ballisticDistance, attackDistance) : attackDistance;
        float projectileDuration = ResolveProjectileDuration(range, bulletSpeed, attackDuration);
        attackController.Attack(this, projectileDuration, attackDelayBeforeShot, range, attackDamage, attackDistance);
        SetAnimatorTrigger("Attack");
    }
    protected virtual void OnSuperPreparationStarted()
    {
        superPreparing = true;
        if (superActiveRing != null) superActiveRing.SetActive(true);
    }
    protected void SetPositionPlayerInfo()
    {
        if (playerInfo == null || playerInfo.canvas == null) return;
        Vector3 p = transform.position + Vector3.up * Mathf.Max(0f, heightUI);
        playerInfo.canvas.transform.position = p;
    }
    public virtual void GetHit(int damage, PersonController killer, bool super)
    {
        if (death || shield || damage <= 0) return;
        hp = Mathf.Max(0, hp - damage);
        if (playerInfo != null) playerInfo.GetHit(damage);
        UpdateHpUI();
        SetAnimatorTrigger("GetHit");
        if (hp <= 0)
        {
            ReconstructedModeRuntime.NotifyLethalHit(this, killer);
            Die(true, true);
        }
    }
    public void Heal()
    {
        Heal(Mathf.Max(0, startHP - hp));
    }
    public void Heal(int power)
    {
        if (death || power <= 0) return;
        hp = Mathf.Clamp(hp + power, 0, Mathf.Max(1, startHP));
        if (healEffect != null)
        {
            var fx = Instantiate(healEffect, transform.position, Quaternion.identity, transform);
            Destroy(fx, 2f);
        }
        UpdateHpUI();
    }
    protected void UpdateHpUI()
    {
        if (playerInfo == null) return;
        float normalized = startHP > 0 ? Mathf.Clamp01((float)hp / startHP) : 0f;
        if (playerInfo.hp != null) playerInfo.hp.fillAmount = normalized;
        if (playerInfo.hpBack != null) playerInfo.hpBack.fillAmount = normalized;
        if (playerInfo.hpText != null) playerInfo.hpText.text = Mathf.Max(0, hp).ToString();
    }
    public virtual void Die(bool withSound, bool inGameplay)
    {
        if (death) return;
        death = true;
        moveActivate = false;
        StopWalk();
        hp = 0;
        UpdateHpUI();
        if (coll != null) coll.enabled = false;
        if (attackController != null) attackController.CancelAttack();
        SetAnimatorTrigger("Die");
        if (deathEffect != null)
        {
            var fx = Instantiate(deathEffect, transform.position, transform.rotation);
            Destroy(fx, 3f);
        }
        ReconstructedModeRuntime.NotifyDeath(this);
        LoseGems();
        SetCombatPresentation(false);

        if (runtimeRespawn != null) StopCoroutine(runtimeRespawn);
        if (inGameplay && ShouldRespawnAfterDeath())
            runtimeRespawn = StartCoroutine(RespawnAfterDeath());
    }
    public void ReviveInPlace()
    {
        if (runtimeRespawn != null) { StopCoroutine(runtimeRespawn); runtimeRespawn = null; }
        death = false;
        hp = Mathf.Max(1, startHP);
        moveActivate = true;
        if (coll != null) coll.enabled = true;
        SetCombatPresentation(true);
        UpdateHpUI();
        SetAnimatorTrigger("Spawn");
    }
    public virtual void Spawn(bool afterDie, bool changePlace)
    {
        if (runtimeRespawn != null) { StopCoroutine(runtimeRespawn); runtimeRespawn = null; }
        death = false;
        hp = Mathf.Max(1, startHP);
        moveActivate = true;
        push = false;
        dashForward = false;
        isPoison = false;
        if (coll != null) coll.enabled = true;
        SetCombatPresentation(true);
        if (changePlace) ReconstructedModeRuntime.PlaceAtTeamSpawn(this, afterDie);
        if (attackController != null) attackController.FullReload();
        UpdateHpUI();
        SetAnimatorTrigger("Spawn");
    }

    private void SetCombatPresentation(bool visible)
    {
        Transform source = rootHolder != null ? rootHolder.transform : visual != null ? visual : transform;
        if (!visible)
        {
            runtimeDeathRenderers.Clear();
            var renderers = source.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                var renderer = renderers[i];
                if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
                runtimeDeathRenderers.Add(renderer);
                renderer.enabled = false;
            }
            if (playerInfo != null) playerInfo.gameObject.SetActive(false);
            return;
        }

        for (int i = 0; i < runtimeDeathRenderers.Count; i++)
            if (runtimeDeathRenderers[i] != null) runtimeDeathRenderers[i].enabled = true;
        runtimeDeathRenderers.Clear();
        if (playerInfo != null) playerInfo.gameObject.SetActive(true);
    }

    private bool ShouldRespawnAfterDeath()
    {
        var gameplay = GameplayManager.Instance;
        if (gameplay == null || gameplay.endGame) return false;
        return gameplay.ActiveMode != GameMode.Showdown && gameplay.ActiveMode != GameMode.Knockout;
    }

    private IEnumerator RespawnAfterDeath()
    {
        yield return new WaitForSeconds(3f);
        runtimeRespawn = null;
        if (GameplayManager.Instance == null || GameplayManager.Instance.endGame) yield break;
        Spawn(true, true);
    }
    public void AddGem()
    {
        gemCount++;
        if (playerInfo != null) playerInfo.SetGemCount(gemCount);
    }
    public void AddShowdownBoost()
    {
        showdownBoostCount++;
        if (playerInfo != null) playerInfo.SetShowdownCount(showdownBoostCount);
        // The serialized brawler data exposes HP/damage as the combat scaling axes.
        int hpGain = Mathf.Max(1, Mathf.RoundToInt(startHP * 0.10f));
        startHP += hpGain;
        hp += hpGain;
        attackDamage += Mathf.Max(1, Mathf.RoundToInt(attackDamage * 0.10f));
        UpdateHpUI();
    }
    public void LoseGems()
    {
        gemCount = 0;
        if (playerInfo != null) playerInfo.SetGemCount(0);
    }
    public virtual void AddSuperCharge(float charge)
    {
        if (charge <= 0f || death) return;
        superReady = Mathf.Clamp01(superReady + charge);
        if (superReady >= 1f) SuperReady();
        if (playerInfo != null && playerInfo.fillCharge != null) playerInfo.fillCharge.fillAmount = superReady;
    }
    public virtual void SuperReady()
    {
        superReady = 1f;
        if (superReadyRing != null) superReadyRing.SetActive(true);
        if (playerInfo != null && playerInfo.filledCharge != null) playerInfo.filledCharge.SetActive(true);
    }
    public virtual void SuperActivate(float distance)
    {
        if (death || superReady < 1f || superController == null) return;
        superPreparing = false;
        superReady = 0f;
        if (superReadyRing != null) superReadyRing.SetActive(false);
        if (playerInfo != null)
        {
            if (playerInfo.fillCharge != null) playerInfo.fillCharge.fillAmount = 0f;
            if (playerInfo.filledCharge != null) playerInfo.filledCharge.SetActive(false);
        }
        superController.ActivateSuper(this, brawlerStruct, distance > 0f ? distance : superDistance);
        SetAnimatorTrigger("Super");
    }

    public void ResetSuperCharge()
    {
        superReady = 0f;
        superPreparing = false;
        if (superReadyRing != null) superReadyRing.SetActive(false);
        if (superActiveRing != null) superActiveRing.SetActive(false);
        if (playerInfo != null)
        {
            if (playerInfo.fillCharge != null) playerInfo.fillCharge.fillAmount = 0f;
            if (playerInfo.filledCharge != null) playerInfo.filledCharge.SetActive(false);
        }
        var player = this as PlayerController;
        if (player != null)
        {
            if (player.superFill != null) player.superFill.fillAmount = 0f;
            if (player.deactiveSuper != null) player.deactiveSuper.SetActive(true);
        }
    }

    public static float ResolveProjectileDuration(float distance, float configuredBulletSpeed, float fallbackDuration)
    {
        // Brawler config speeds use the same ~300 client-units-per-map-unit scale as
        // movement.  attackDuration is the character animation duration, not the time
        // a projectile should take to cross the complete range.
        float worldSpeed = NormalizeMovementSpeed(configuredBulletSpeed);
        if (worldSpeed <= 0.01f) return Mathf.Max(0.03f, fallbackDuration);
        return Mathf.Clamp(Mathf.Max(0.01f, distance) / worldSpeed, 0.06f, 4f);
    }
    public void Push(global::UnityEngine.Vector3 direction, float distance, float duration)
    {
        if (death || distance <= 0f) return;
        pushDirection = ReconstructedCombatRuntime.SafeDirection(direction, transform.forward);
        pushDistance = distance;
        pushDuration = Mathf.Max(0.02f, duration);
        push = true;
        moveActivate = false;
    }
    public global::UnityEngine.Animator GetAnimator() { return animator; }
    public void ApplyMegForm(MegModeController.FormSettings form) { float ratio=startHP>0?Mathf.Clamp01((float)hp/startHP):1f; if(form.hp>0){startHP=form.hp;hp=Mathf.Max(1,Mathf.RoundToInt(startHP*ratio));} if(form.speed>0)speed=form.speed;if(form.attackDamage>0)attackDamage=form.attackDamage;if(form.attackDistance>0)attackDistance=form.attackDistance;if(form.attackReload>0)attackReload=form.attackReload;if(form.attackDuration>0)attackDuration=form.attackDuration;if(form.bulletSpeed>0)bulletSpeed=form.bulletSpeed;attackDelayBeforeShot=form.attackDelayBeforeShot;attackDelayBetweenShots=form.attackDelayBetweenShots;superDistance=form.superDistance;superAttackDuration=form.superDuration;superDelayBeforeShot=form.superDelayBeforeShot;superChargeFromHit=form.superChargeFromHit;superChargeFromSuperHit=form.superChargeFromSuperHit;heightUI=form.heightUI;if(form.animator!=null)animator=form.animator;if(form.spineAim!=null)spineRoot=form.spineAim;if(form.attackEffects!=null&&attackController!=null)attackController.SwitchAttackEffects(form.attackEffects,Mathf.Max(1,form.numAttacks),this);startSpeed=speed;UpdateHpUI(); }
    protected void SetAnimatorBool(string parameter, bool value)
    {
        if (animator == null || string.IsNullOrEmpty(parameter)) return;
        for (int i = 0; i < animator.parameterCount; i++)
            if (animator.parameters[i].name == parameter && animator.parameters[i].type == AnimatorControllerParameterType.Bool)
            { animator.SetBool(parameter, value); return; }
    }
    protected void SetAnimatorTrigger(string parameter)
    {
        if (animator == null || string.IsNullOrEmpty(parameter)) return;
        for (int i = 0; i < animator.parameterCount; i++)
            if (animator.parameters[i].name == parameter && animator.parameters[i].type == AnimatorControllerParameterType.Trigger)
            { animator.SetTrigger(parameter); return; }
    }
    private bool HasAnimatorTrigger(string parameter)
    {
        if (animator == null || string.IsNullOrEmpty(parameter)) return false;
        for (int i = 0; i < animator.parameterCount; i++)
            if (animator.parameters[i].name == parameter && animator.parameters[i].type == AnimatorControllerParameterType.Trigger) return true;
        return false;
    }
    public bool Dash(global::UnityEngine.Vector3 direction, float distance, float duration)
    {
        if (death || dashForward || distance <= 0f) return false;
        dashForward = true;
        Push(direction, distance, duration);
        return true;
    }
    public void Poison(int damage, float duration, PersonController killer, bool first)
    {
        if (death || damage <= 0 || duration <= 0f) return;
        if (poisonTween != null) poisonTween.Kill();
        StartCoroutine(PoisonRoutine(damage, duration, killer));
    }

    private IEnumerator PoisonRoutine(int damage, float duration, PersonController killer)
    {
        isPoison = true;
        poisonDamage = damage;
        poisonDuration = duration;
        if (poisonEffect != null) poisonEffect.SetActive(true);
        float elapsed = 0f;
        while (!death && elapsed < duration)
        {
            yield return new WaitForSeconds(1f);
            elapsed += 1f;
            GetHit(damage, killer, false);
        }
        isPoison = false;
        if (poisonEffect != null) poisonEffect.SetActive(false);
    }
    private void SetColorMaterial(global::UnityEngine.Color color) { var renderers=GetComponentsInChildren<Renderer>(true);for(int i=0;i<renderers.Length;i++){var mats=renderers[i].materials;for(int j=0;j<mats.Length;j++){var m=mats[j];if(m==null)continue;if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);else if(m.HasProperty("_Color"))m.color=color;}} }
    public virtual void Freeze(float power)
    {
        if (startSpeed <= 0f) startSpeed = speed;
        speed = Mathf.Max(0f, startSpeed * (1f - Mathf.Clamp01(power)));
    }
    public virtual void EndFreeze() { speed = startSpeed > 0f ? startSpeed : speed; }
    public global::UnityEngine.Transform GetVisual() { return visual != null ? visual : transform; }
    public virtual void SetNewDistance(float newDistance) { SetAimLength(newDistance); }
    public void SetDefaultDistance() { SetAimLength(attackDistanceStart > 0f ? attackDistanceStart : brawlerStruct.attackDistance); }
    private void OnTriggerEnter(global::UnityEngine.Collider other) { if(other==null||death)return;var gem=other.GetComponent<GemController>();if(gem!=null&&!gem.get){gem.get=true;AddGem();gem.gameObject.SetActive(false);if(GemGrabController.Instance!=null)GemGrabController.Instance.UpdateGemCounts();return;}var boost=other.GetComponent<ShowdownBoostController>();if(boost!=null&&!boost.get){boost.get=true;AddShowdownBoost();boost.gameObject.SetActive(false);return;} }
    public void GetRevivalMark(global::UnityEngine.Animator revivalMark)
    {
        this.revivalMark = revivalMark;
        revival = revivalMark != null;
    }
    public void EndRevive() { revival = false; revivalMark = null; }
    public void BlueStarInBounty() { AddStarInBounty(true);if(BountyController.Instance!=null)BountyController.Instance.SetBlueStar(ReconstructedModeRuntime.IsEnemyTeam(this)); }
    public void AddStarInBounty(bool blueStar) { bountyStars=Mathf.Clamp(bountyStars+1,0,7);if(playerInfo!=null){if(playerInfo.starsBounty!=null)for(int i=0;i<playerInfo.starsBounty.Length;i++)if(playerInfo.starsBounty[i]!=null)playerInfo.starsBounty[i].SetActive(i<bountyStars&&!blueStar);if(playerInfo.blueStarsBounty!=null)for(int i=0;i<playerInfo.blueStarsBounty.Length;i++)if(playerInfo.blueStarsBounty[i]!=null)playerInfo.blueStarsBounty[i].SetActive(i<bountyStars&&blueStar);} }
    public void StartStarsInBounty() { bountyStars=2;if(playerInfo!=null){if(playerInfo.starsBounty!=null)for(int i=0;i<playerInfo.starsBounty.Length;i++)if(playerInfo.starsBounty[i]!=null)playerInfo.starsBounty[i].SetActive(i<bountyStars);if(playerInfo.blueStarsBounty!=null)for(int i=0;i<playerInfo.blueStarsBounty.Length;i++)if(playerInfo.blueStarsBounty[i]!=null)playerInfo.blueStarsBounty[i].SetActive(false);} }
}
