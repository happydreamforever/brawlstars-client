// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/NPCController.cs
// Metadata type index: 6932, token: 0x020000AE

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class NPCController : PersonController
{
    public UnityEngine.AI.NavMeshAgent agent; // field token 0x04000574
    public bool enemy; // field token 0x04000575
    public bool spawnedNPC; // field token 0x04000576
    public BrawlerRootHolder spawnedNPCRoot; // field token 0x04000577
    public PlayerInfo spawnedNPCPlayerInfo; // field token 0x04000578
    public UnityEngine.GameObject spawnedNPCPlayerDeathEffect; // field token 0x04000579
    public float spawnedNPCAttackDistance; // field token 0x0400057A
    public float spawnedNPCAttackReload; // field token 0x0400057B
    public bool isBallisticBrawler; // field token 0x0400057C
    public PersonController brawlerTarget; // field token 0x0400057D
    public float followDistance; // field token 0x0400057E
    public int samplePointsCount; // field token 0x0400057F
    public NPCController.Action currentAction; // field token 0x04000580
    public UnityEngine.Vector3 targetPlace; // field token 0x04000581
    public UnityEngine.GameObject targetGameObject; // field token 0x04000582
    public CratePowerup targetCrate; // field token 0x04000583

    private readonly List<Renderer> runtimeHiddenRenderers = new List<Renderer>();

    public override void Awake()
    {
        base.Awake();
        agent = agent != null ? agent : GetComponent<UnityEngine.AI.NavMeshAgent>();
        SetAgentSpeed();
    }
    private void Start()
    {
        if (PlayersHolder.Instance != null)
        {
            if (enemy) PlayersHolder.Instance.AddEnemy(this);
            else PlayersHolder.Instance.AddFriend(this);
        }
        currentAction = Action.ChooseRandomBrawler;
        ChooseTarget();
    }
    private void SetAgentSpeed()
    {
        if (agent == null) return;
        float worldSpeed = NormalizeMovementSpeed(speed);
        agent.speed = worldSpeed;
        agent.angularSpeed = 720f;
        agent.acceleration = Mathf.Max(8f, worldSpeed * 4f);
        agent.stoppingDistance = Mathf.Max(0.15f, attackDistance * 0.75f);
        agent.updateRotation = false;
    }
    private bool AgentReady
    {
        get
        {
            return agent != null && agent.enabled && agent.gameObject.activeInHierarchy && agent.isOnNavMesh;
        }
    }
    public override void Die(bool withSound, bool inGameplay)
    {
        if (AgentReady) agent.isStopped = true;
        base.Die(withSound, inGameplay);
    }
    public override void Spawn(bool afterDie, bool changePlace)
    {
        base.Spawn(afterDie, changePlace);
        if (AgentReady)
        {
            agent.isStopped = false;
            SetAgentSpeed();
        }
        ChooseTarget();
    }
    public new void StopWalk()
    {
        base.StopWalk();
        if (AgentReady) agent.isStopped = true;
    }
    public override void GetHit(int damage, PersonController killer, bool super)
    {
        base.GetHit(damage, killer, super);
        if (!death && killer != null && ReconstructedCombatRuntime.IsEnemy(this, killer))
            brawlerTarget = killer;
    }
    protected override void Walk(bool withMove)
    {
        if (death) { SetAnimatorBool("Walk", false); return; }
        if (!AgentReady)
        {
            base.Walk(withMove || moveDirection.sqrMagnitude > 0.0001f);
            return;
        }
        if (!withMove) { agent.isStopped = true; SetAnimatorBool("Walk", false); return; }
        agent.isStopped = false;
        SetAgentSpeed();
        if (agent.velocity.sqrMagnitude > 0.02f)
        {
            moveDirection = agent.velocity.normalized;
            SetAnimatorBool("Walk", true);
            if (visual != null)
                visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(moveDirection, Vector3.up), 10f * Time.fixedDeltaTime);
        }
        else SetAnimatorBool("Walk", false);
    }
    private void OnTriggerStay(global::UnityEngine.Collider other) { if(other==null)return;var grass=other.GetComponentInParent<DestroyableObjects>();if(grass!=null){inGrass=true;if(canHide)HideVisual();} }
    private void OnTriggerExit(global::UnityEngine.Collider other) { if(other==null)return;var grass=other.GetComponentInParent<DestroyableObjects>();if(grass!=null){inGrass=false;AppearVisual();} }
    private void HideVisual()
    {
        if (!canHide || visual == null || runtimeHiddenRenderers.Count > 0) return;
        var rs = visual.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < rs.Length; i++)
        {
            if (rs[i] == null || !rs[i].enabled) continue;
            runtimeHiddenRenderers.Add(rs[i]);
            rs[i].enabled = false;
        }
    }
    public void AppearVisual()
    {
        for (int i = 0; i < runtimeHiddenRenderers.Count; i++)
            if (runtimeHiddenRenderers[i] != null) runtimeHiddenRenderers[i].enabled = true;
        runtimeHiddenRenderers.Clear();
    }
    public override void FixedUpdate()
    {
        if (death) return;
        if (push) { base.FixedUpdate(); return; }

        GameMode mode = GameplayManager.Instance != null ? GameplayManager.Instance.ActiveMode : GameMode.Any;
        if (mode == GameMode.BrawlBall && BrawlBallController.Instance != null)
        {
            if (hasBall || (BallController.Instance != null && BallController.Instance.lastThrower == this)) ToGoal();
            else ToBall();
            Walk(AgentReady && agent.hasPath);
            return;
        }
        if (mode == GameMode.Heist && HeistController.Instance != null)
        {
            DestroyHeist();
            Walk(AgentReady && agent.hasPath);
            return;
        }
        if (mode == GameMode.HotZone && HotZoneController.Instance != null)
        {
            CaptureZone();
            Walk(AgentReady && agent.hasPath);
            return;
        }
        if (mode == GameMode.GemGrab && GemGrabController.Instance != null)
        {
            ChooseGemPlace();
            if (targetGameObject != null)
            {
                RunToTargetGameObject();
                Walk(AgentReady && agent.hasPath);
                return;
            }
        }
        if (mode == GameMode.Showdown && ShowdownController.Instance != null)
        {
            ChooseCrate();
            if (targetCrate != null && !targetCrate.death)
            {
                float crateDistance = Vector3.Distance(transform.position, targetCrate.transform.position);
                if (crateDistance <= Mathf.Max(.6f, attackDistance * .9f)) AttackTarget(targetCrate.transform.position);
                else { targetPlace = targetCrate.transform.position; RunToTargetPlace(); }
                Walk(AgentReady && agent.hasPath);
                return;
            }
        }

        if (brawlerTarget == null || brawlerTarget.death || !ReconstructedCombatRuntime.IsEnemy(this, brawlerTarget))
            ChooseTarget();

        if (brawlerTarget != null)
        {
            float d = Vector3.Distance(transform.position, brawlerTarget.transform.position);
            if (d <= Mathf.Max(0.5f, attackDistance * 0.92f))
            {
                if (AgentReady) agent.isStopped = true;
                AttackBrawler(brawlerTarget);
            }
            else FollowBrawler();
        }
        else if (!AgentReady || !agent.hasPath) ChooseRandomPlace();
        Walk(AgentReady && agent.hasPath);
    }

    private void ChooseTarget()
    {
        ChooseRandomBrawler();
    }
    private void ChooseRandomBrawler()
    {
        if (PlayersHolder.Instance == null) { brawlerTarget = null; return; }
        // enemy NPCs target friends; friendly NPCs target enemies.
        brawlerTarget = PlayersHolder.Instance.GetNearPlayer(transform.position, this, !enemy);
        currentAction = brawlerTarget != null ? Action.FollowBrawler : Action.ChooseRandomPlace;
    }
    private void FollowBrawler()
    {
        if (brawlerTarget == null) return;
        currentAction = Action.FollowBrawler;
        targetPlace = brawlerTarget.transform.position;
        if (AgentReady)
        {
            agent.isStopped = false;
            agent.stoppingDistance = Mathf.Max(0.3f, attackDistance * 0.75f);
            agent.SetDestination(targetPlace);
        }
        else
        {
            moveDirection = ReconstructedCombatRuntime.SafeDirection(targetPlace - transform.position, transform.forward);
        }
    }
    private void ChooseRandomPlace()
    {
        currentAction = Action.ChooseRandomPlace;
        Vector2 circle = UnityEngine.Random.insideUnitCircle * Mathf.Max(2f, followDistance > 0f ? followDistance : 6f);
        targetPlace = transform.position + new Vector3(circle.x, 0f, circle.y);
        if (AgentReady)
        {
            UnityEngine.AI.NavMeshHit hit;
            if (UnityEngine.AI.NavMesh.SamplePosition(targetPlace, out hit, Mathf.Max(2f, followDistance), UnityEngine.AI.NavMesh.AllAreas))
            {
                targetPlace = hit.position;
                agent.SetDestination(targetPlace);
                currentAction = Action.RunToTarget;
            }
        }
    }
    private void ChooseGemPlace()
    {
        if (GemGrabController.Instance == null) { targetGameObject = null; return; }
        targetGameObject = GemGrabController.Instance.GetNearestGem(transform.position);
        if (targetGameObject != null) currentAction = Action.RunToTargetGameObject;
    }
    private void RunToTargetPlace()
    {
        if (AgentReady) agent.SetDestination(targetPlace);
    }
    private void RunToTargetGameObject()
    {
        if (targetGameObject == null) { ChooseTarget(); return; }
        targetPlace = targetGameObject.transform.position;
        RunToTargetPlace();
    }
    private bool TryFindBestAttackPosition(global::UnityEngine.Vector3 target, object result) { if(agent==null||!agent.enabled||!agent.isOnNavMesh)return false;float radius=Mathf.Max(1f,attackDistance*.75f);int samples=Mathf.Max(4,samplePointsCount);Vector3 best=transform.position;float bestScore=float.PositiveInfinity;for(int i=0;i<samples;i++){float a=(Mathf.PI*2f*i)/samples;Vector3 candidate=target+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*radius;UnityEngine.AI.NavMeshHit hit;if(!UnityEngine.AI.NavMesh.SamplePosition(candidate,out hit,1.5f,UnityEngine.AI.NavMesh.AllAreas))continue;float score=GetPathDistance(hit.position);if(score<bestScore){bestScore=score;best=hit.position;}}if(float.IsInfinity(bestScore))return false;targetPlace=best;if(agent.isOnNavMesh)agent.SetDestination(best);return true; }
    private float GetPathDistance(global::UnityEngine.Vector3 target)
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return Vector3.Distance(transform.position, target);
        var path = new UnityEngine.AI.NavMeshPath();
        if (!agent.CalculatePath(target, path) || path.corners == null || path.corners.Length < 2)
            return Vector3.Distance(transform.position, target);
        float total = 0f;
        for (int i = 1; i < path.corners.Length; i++) total += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        return total;
    }
    private void AttackBrawler(PersonController brawler)
    {
        if (brawler == null || brawler.death || attackController == null) return;
        Vector3 dir = ReconstructedCombatRuntime.SafeDirection(brawler.transform.position - transform.position, transform.forward);
        aimDirection = dir;
        Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
        float targetDistance = Vector3.Distance(transform.position, brawler.transform.position);
        Attack(rot, true, targetDistance, true, false, null);
    }
    private bool HasArrivedToDestination()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return Vector3.Distance(transform.position, targetPlace) < 0.4f;
        return !agent.pathPending && agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.25f);
    }
    private void CheckNearOpponent() { ChooseTarget(); }
    private void AttackTarget(global::UnityEngine.Vector3 target)
    {
        Vector3 dir = ReconstructedCombatRuntime.SafeDirection(target - transform.position, transform.forward);
        Attack(Quaternion.LookRotation(dir, Vector3.up), true, Vector3.Distance(transform.position, target), true, false, null);
    }
    public override void Freeze(float power)
    {
        base.Freeze(power);
        SetAgentSpeed();
    }
    public override void EndFreeze()
    {
        base.EndFreeze();
        SetAgentSpeed();
    }
    private void ChooseCrate()
    {
        if (PlayersHolder.Instance == null) { targetCrate = null; return; }
        targetCrate = PlayersHolder.Instance.GetNearNonStaticObject(transform.position, null);
        if (targetCrate != null && targetCrate.death) targetCrate = null;
        currentAction = targetCrate != null ? Action.DestroyCrate : Action.ChooseRandomBrawler;
    }
    private void DestroyHeist()
    {
        if (HeistController.Instance == null) { ChooseTarget(); return; }
        CratePowerup safe = enemy ? HeistController.Instance.friendSafe : HeistController.Instance.enemySafe;
        if (safe == null || safe.death) { ChooseTarget(); return; }
        currentAction = Action.DestroyHeist;
        targetCrate = safe;
        float d = Vector3.Distance(transform.position, safe.transform.position);
        if (d <= Mathf.Max(.75f, attackDistance * .92f))
        {
            if (AgentReady) agent.isStopped = true;
            AttackTarget(safe.transform.position);
        }
        else { targetPlace = safe.transform.position; RunToTargetPlace(); }
    }
    private void CaptureZone()
    {
        if (HotZoneController.Instance == null) { ChooseTarget(); return; }
        currentAction = Action.CaptureZone;
        if (targetPlace == Vector3.zero || HasArrivedToDestination())
            targetPlace = HotZoneController.Instance.GetRandomPointOnZone(enemy, Mathf.Max(4, samplePointsCount));
        RunToTargetPlace();
        var opponent = PlayersHolder.Instance != null ? PlayersHolder.Instance.GetNearPlayer(transform.position, this, !enemy) : null;
        if (opponent != null && Vector3.Distance(transform.position, opponent.transform.position) <= attackDistance)
            AttackBrawler(opponent);
    }
    public override void SetNewDistance(float newDistance)
    {
        base.SetNewDistance(newDistance);
        if (agent != null) agent.stoppingDistance = Mathf.Max(0.2f, newDistance * 0.75f);
    }
    public void HasBall()
    {
        hasBall = true;
        currentAction = Action.ToGoal;
    }
    private void ToBall()
    {
        var ball = BallController.Instance;
        if (ball == null) { ChooseTarget(); return; }
        if (ball.playerHasBall && ball.lastThrower != null)
        {
            if (ball.lastThrower == this) { hasBall = true; ToGoal(); return; }
            if (ReconstructedCombatRuntime.IsEnemy(this, ball.lastThrower))
            {
                brawlerTarget = ball.lastThrower;
                AttackBrawler(brawlerTarget);
                return;
            }
        }
        currentAction = Action.ToBall;
        targetPlace = ball.transform.position;
        RunToTargetPlace();
    }
    private void ToGoal()
    {
        var mode = BrawlBallController.Instance;
        var ball = BallController.Instance;
        if (mode == null || ball == null) { hasBall = false; return; }
        GameObject gate = enemy ? mode.friendGate : mode.enemyGate;
        if (gate == null) { ChooseRandomPlace(); return; }
        currentAction = Action.ToGoal;
        targetPlace = gate.transform.position;
        float d = Vector3.Distance(transform.position, targetPlace);
        if (d <= 1.35f)
        {
            ball.Goal(this, !enemy);
            hasBall = false;
            return;
        }
        RunToTargetPlace();
    }
    private void ChooseBrawlerInBounty() { ChooseRandomBrawler(); currentAction = Action.ChooseBrawlerInBounty; }
    private void ToBlueStar() { ChooseBrawlerInBounty(); }

    public enum Action
    {
        Null = 0,
        ChooseRandomBrawler = 1,
        FollowBrawler = 2,
        ChooseRandomPlace = 3,
        RunToTarget = 4,
        ChooseGemPlace = 5,
        RunToTargetGameObject = 6,
        ChooseCrate = 7,
        DestroyCrate = 8,
        DestroyHeist = 9,
        CaptureZone = 10,
        ToBall = 11,
        ToGoal = 12,
        ToBlueStar = 13,
        ChooseBrawlerInBounty = 14
    }
}
