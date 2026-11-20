// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Bullet.cs
// Metadata type index: 6828, token: 0x02000045

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Bullet : global::UnityEngine.MonoBehaviour
{
    public PersonController owner; // field token 0x04000217
    public UnityEngine.GameObject destroyEffect; // field token 0x04000218
    public UnityEngine.GameObject visual; // field token 0x04000219
    public bool hasDamage; // field token 0x0400021A
    public bool changeDamage; // field token 0x0400021B
    public float damageCoef; // field token 0x0400021C
    public bool dieAfterHitPlayer; // field token 0x0400021D
    public bool dieAfterHitWall; // field token 0x0400021E
    public bool toNextEnemy; // field token 0x0400021F
    public int maxNumEnemies; // field token 0x04000220
    public FireFloor fireFloor; // field token 0x04000221
    public GravityWell gravityWell; // field token 0x04000222
    public float fireFloorDamageDowngradeCoef; // field token 0x04000223
    public float fireFloorDuration; // field token 0x04000224
    public Explosion explosion; // field token 0x04000225
    public float yRotationAngle; // field token 0x04000226
    public bool ricochet; // field token 0x04000227
    public bool damageOnRange; // field token 0x04000228
    public bool damageOnRangeMinIsMaxDam; // field token 0x04000229
    public float minDamage; // field token 0x0400022A
    public bool toNullScale; // field token 0x0400022B
    public bool accelerate; // field token 0x0400022C
    public bool super; // field token 0x0400022D
    public bool push; // field token 0x0400022E
    public float pushDistance; // field token 0x0400022F
    public float pushDuration; // field token 0x04000230
    public Bullet[] bulletsAfterDestroy; // field token 0x04000231 // TypeTree recovered: vector
    public bool rotationWithAngle; // field token 0x04000232
    public float angleBetweenBullets; // field token 0x04000233
    public bool worldRotationLikeGrom; // field token 0x04000234
    public bool onlyAfterHit; // field token 0x04000235
    public bool onlyWithoutHit; // field token 0x04000236
    public float damageCoefBullets; // field token 0x04000237
    public float distanceBullets; // field token 0x04000238
    public float durationBullets; // field token 0x04000239
    public NPCController spawnNPC; // field token 0x0400023A
    public int npcHp; // field token 0x0400023B
    public int npcSpeed; // field token 0x0400023C
    public float npcDamageDistance; // field token 0x0400023D
    public bool isHeal; // field token 0x0400023E
    public bool isHealOwner; // field token 0x0400023F
    public int healOnLevel1; // field token 0x04000240
    public bool isPoison; // field token 0x04000241
    public int poisonDamage; // field token 0x04000242
    public float poisonDuration; // field token 0x04000243
    public bool isPercentDamage; // field token 0x04000244
    public float percentDamage; // field token 0x04000245
    public bool revival; // field token 0x04000246
    public UnityEngine.Animator revivalMark; // field token 0x04000247
    public int damage; // field token 0x04000248
    public UnityEngine.Collider _collider; // field token 0x04000249
    public DG.Tweening.Tween tween; // field token 0x0400024A
    public DG.Tweening.Tween tweenRotating; // field token 0x0400024B
    public UnityEngine.Transform parent; // field token 0x0400024C
    public int nowHittedEnemies; // field token 0x0400024D
    public float distance; // field token 0x0400024E
    public float duration; // field token 0x0400024F
    public UnityEngine.Vector3 startPosition; // field token 0x04000250
    public UnityEngine.Vector3 startLocalPosition; // field token 0x04000251
    public UnityEngine.Vector3 startScale; // field token 0x04000252
    public float pushOut; // field token 0x04000253
    public bool hasHit; // field token 0x04000254
    public object hittedGameObjects; // field token 0x04000255
    public Bullet[] otherBulletsInOneHitGroup; // field token 0x04000256 // TypeTree recovered: vector

    // Functional reconstruction runtime state (not serialized original fields).
    private readonly HashSet<int> _runtimeHitIds = new HashSet<int>();
    private Coroutine _runtimeTravel;
    private Vector3 _runtimeDirection;
    private bool _runtimeBallistic;
    private bool _runtimeGromBallistic;
    private bool _runtimeBallisticNoRotate;

    private void Start()
    {
        _collider = _collider != null ? _collider : GetComponent<Collider>();
        parent = transform.parent;
        startPosition = transform.position;
        startLocalPosition = transform.localPosition;
        startScale = transform.localScale;
        if (_collider != null) _collider.isTrigger = true;
    }
    public void Attack(PersonController owner, float distance, float dur, int damage, bool ballistic, bool isRicochet, bool isRotating, bool gromBallistic, bool ballisticNoRotate)
    {
        gameObject.SetActive(true);
        if (visual != null)
        {
            // Projectile visuals are serialized disabled because the objects inside
            // each brawler bundle are templates.  Activate the complete path on the
            // clone; enabling only the leaf does nothing when one of its parents is
            // still inactive.
            Transform cursor = visual.transform;
            while (cursor != null)
            {
                cursor.gameObject.SetActive(true);
                if (cursor == transform) break;
                cursor = cursor.parent;
            }
            var visualRenderers = visual.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < visualRenderers.Length; i++)
                if (visualRenderers[i] != null) visualRenderers[i].enabled = true;
            var particles = visual.GetComponentsInChildren<ParticleSystem>(true);
            for (int i = 0; i < particles.Length; i++)
                if (particles[i] != null) particles[i].Play(true);
        }
        _collider = _collider != null ? _collider : GetComponent<Collider>();
        if (_collider != null)
        {
            _collider.enabled = true;
            _collider.isTrigger = true;
        }
        this.owner = owner;
        this.distance = Mathf.Max(0.01f, distance);
        duration = Mathf.Max(0.03f, dur);
        this.damage = damage;
        ricochet = isRicochet || ricochet;
        _runtimeBallistic = ballistic;
        _runtimeGromBallistic = gromBallistic;
        _runtimeBallisticNoRotate = ballisticNoRotate;
        _runtimeDirection = ReconstructedCombatRuntime.SafeDirection(transform.forward, owner != null ? owner.aimDirection : Vector3.forward);
        startPosition = transform.position;
        startLocalPosition = transform.localPosition;
        startScale = transform.localScale;
        hasHit = false;
        nowHittedEnemies = 0;
        _runtimeHitIds.Clear();
        if (_runtimeTravel != null) StopCoroutine(_runtimeTravel);
        _runtimeTravel = StartCoroutine(Travel());
    }

    private IEnumerator Travel()
    {
        float elapsed = 0f;
        Vector3 origin = startPosition;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float travelT = accelerate ? t * t : t;
            Vector3 p = origin + _runtimeDirection * (distance * travelT);
            if (_runtimeBallistic)
            {
                float arc = Mathf.Sin(t * Mathf.PI) * Mathf.Max(0.35f, distance * (_runtimeGromBallistic ? 0.22f : 0.12f));
                p.y += arc;
            }
            transform.position = p;
            if (!_runtimeBallisticNoRotate && _runtimeDirection.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(_runtimeDirection, Vector3.up);
            if (toNullScale) transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }
        Die();
    }
    private void OnTriggerEnter(global::UnityEngine.Collider other)
    {
        if (other == null || hasHit && dieAfterHitPlayer) return;
        var target = other.GetComponentInParent<PersonController>();
        if (target != null)
        {
            if (target == owner || target.death) return;
            int id = target.GetInstanceID();
            if (_runtimeHitIds.Contains(id)) return;

            bool enemyTarget = owner == null || ReconstructedCombatRuntime.IsEnemy(owner, target);
            bool canAffect = isHeal ? !enemyTarget : enemyTarget;
            if (!canAffect) return;

            _runtimeHitIds.Add(id);
            nowHittedEnemies++;
            hasHit = true;

            if (isHeal)
            {
                int amount = healOnLevel1 > 0 ? healOnLevel1 : Mathf.Max(1, damage);
                target.Heal(amount);
            }
            else if (hasDamage)
            {
                int finalDamage = changeDamage ? ReconstructedCombatRuntime.ScaleDamage(damage, damageCoef) : damage;
                if (isPercentDamage) finalDamage = Mathf.Max(finalDamage, Mathf.RoundToInt(target.startHP * Mathf.Max(0f, percentDamage)));
                if (damageOnRange && distance > 0f)
                {
                    float travelled = Vector3.Distance(startPosition, transform.position);
                    float k = Mathf.Clamp01(travelled / distance);
                    if (damageOnRangeMinIsMaxDam) k = 1f - k;
                    finalDamage = Mathf.RoundToInt(Mathf.Lerp(minDamage, finalDamage, k));
                }
                target.GetHit(Mathf.Max(0, finalDamage), owner, super);
                if (push && pushDistance > 0f) target.Push(_runtimeDirection, pushDistance, Mathf.Max(0.05f, pushDuration));
                if (isPoison && poisonDamage > 0) target.Poison(poisonDamage, poisonDuration, owner, true);
                if (revival && revivalMark != null) target.GetRevivalMark(revivalMark);
                if (owner != null) owner.AddSuperCharge(super ? owner.superChargeFromSuperHit : owner.superChargeFromHit);
            }

            if (maxNumEnemies > 0 && nowHittedEnemies >= maxNumEnemies) { Die(); return; }
            if (dieAfterHitPlayer) { Die(); return; }
        }
        else if (dieAfterHitWall && !other.isTrigger)
        {
            Die();
        }
    }
    private void Die()
    {
        if (!gameObject.activeInHierarchy) return;
        if (_runtimeTravel != null) { StopCoroutine(_runtimeTravel); _runtimeTravel = null; }
        DestroyEffectActivate();

        bool spawnChildren = !onlyAfterHit || hasHit;
        if (onlyWithoutHit && hasHit) spawnChildren = false;
        if (spawnChildren && bulletsAfterDestroy != null)
        {
            float center = (bulletsAfterDestroy.Length - 1) * 0.5f;
            for (int i = 0; i < bulletsAfterDestroy.Length; i++)
            {
                var prefab = bulletsAfterDestroy[i];
                if (prefab == null) continue;
                Quaternion rot = transform.rotation * Quaternion.Euler(0f, (i - center) * angleBetweenBullets, 0f);
                var child = Instantiate(prefab, transform.position, rot);
                child.damageCoef *= damageCoefBullets <= 0f ? 1f : damageCoefBullets;
                child.Attack(owner,
                    distanceBullets > 0f ? distanceBullets : distance,
                    durationBullets > 0f ? durationBullets : duration,
                    ReconstructedCombatRuntime.ScaleDamage(damage, child.damageCoef),
                    false, child.ricochet, rotationWithAngle, worldRotationLikeGrom, false);
            }
        }

        if (spawnNPC != null)
        {
            var npc = Instantiate(spawnNPC, transform.position, transform.rotation);
            npc.spawnedNPC = true;
            npc.enemy = owner is NPCController n && n.enemy;
            if (npcHp > 0) npc.startHP = npc.hp = npcHp;
            if (npcSpeed > 0) npc.speed = npcSpeed;
            if (npcDamageDistance > 0f) npc.attackDistance = npcDamageDistance;
        }

        Destroy(gameObject);
    }
    private void DestroyEffectActivate()
    {
        if (destroyEffect != null)
        {
            var fx = Instantiate(destroyEffect, transform.position, transform.rotation);
            fx.SetActive(true);
            Destroy(fx, 3f);
        }
        if (explosion != null) explosion.gameObject.SetActive(true);
        if (fireFloor != null) fireFloor.gameObject.SetActive(true);
        if (gravityWell != null) gravityWell.gameObject.SetActive(true);
    }
}
