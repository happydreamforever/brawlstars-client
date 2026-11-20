// RECONSTRUCTED PHASE-6 RUNTIME
// This file contains functional glue inferred from the recovered client contracts and scene wiring.
// Constants marked FALLBACK are not claimed to be the original 2018 method-body literals.

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ReconstructedModeRuntime
{
    public const int WipeoutKillTargetFallback = 10;
    public const int BrawlBallScoreTargetFallback = 2;
    public const int KnockoutRoundWinsFallback = 2;
    public const int HotZoneProgressTargetFallback = 100;
    public const int DefaultMatchSecondsFallback = 180;
    public const int GemGrabCountdownSecondsFallback = 15;

    public static bool IsEnemyTeam(PersonController person)
    {
        var npc = person as NPCController;
        return npc != null && npc.enemy;
    }

    public static void SetFill(Transform fill, float normalized)
    {
        if (fill == null) return;
        normalized = Mathf.Clamp01(normalized);
        var scale = fill.localScale;
        scale.x = normalized;
        fill.localScale = scale;
    }

    public static string FormatTimer(int seconds)
    {
        seconds = Mathf.Max(0, seconds);
        return string.Format("{0}:{1:00}", seconds / 60, seconds % 60);
    }

    public static IEnumerator TickTimer(Func<int> getter, Action<int> setter, Action onTick, Action onEnd)
    {
        while (getter() > 0)
        {
            onTick?.Invoke();
            yield return new WaitForSeconds(1f);
            setter(getter() - 1);
        }
        onTick?.Invoke();
        onEnd?.Invoke();
    }

    public static void NotifyLethalHit(PersonController victim, PersonController killer)
    {
        if (victim == null) return;
        bool victimEnemy = IsEnemyTeam(victim);
        bool killerEnemy = killer != null && IsEnemyTeam(killer);

        if (WipeoutController.Instance != null && WipeoutController.Instance.gameObject.activeInHierarchy)
            WipeoutController.Instance.AddKill(killer != null ? killerEnemy : !victimEnemy);

        if (BountyController.Instance != null && BountyController.Instance.gameObject.activeInHierarchy)
        {
            int stars = Mathf.Max(1, victim.bountyStars);
            BountyController.Instance.AddStar(killer != null ? killerEnemy : !victimEnemy, stars);
        }
    }

    public static void NotifyDeath(PersonController victim)
    {
        if (victim == null) return;

        if (GemGrabController.Instance != null && GemGrabController.Instance.gameObject.activeInHierarchy && victim.gemCount > 0)
            GemGrabController.Instance.SpawnGems(victim.transform.position, victim.gemCount);

        if (ShowdownController.Instance != null && ShowdownController.Instance.gameObject.activeInHierarchy)
            ShowdownController.Instance.RemovePlayer(victim);

        if (KnockoutController.Instance != null && KnockoutController.Instance.gameObject.activeInHierarchy)
            KnockoutController.Instance.KillPlayer(victim);
    }

    public static void RespawnAll(bool includePlayer = true)
    {
        var holder = PlayersHolder.Instance;
        if (holder == null) return;
        if (holder.friends != null)
            foreach (var p in holder.friends)
                if (p != null && (includePlayer || !(p is PlayerController))) p.Spawn(true, true);
        if (holder.enemies != null)
            foreach (var p in holder.enemies)
                if (p != null) p.Spawn(true, true);
    }

    public static void PlaceAtTeamSpawn(PersonController p, bool afterDeath)
    {
        if (p == null || MapBuilder.Instance == null) return;
        bool enemy = IsEnemyTeam(p);
        var positions = enemy
            ? (afterDeath ? MapBuilder.Instance.enemySpawnPositionsAfterDie : MapBuilder.Instance.enemySpawnPositions)
            : (afterDeath ? MapBuilder.Instance.playerSpawnPositionsAfterDie : MapBuilder.Instance.playerSpawnPositions);
        if (positions == null || positions.Length == 0)
            positions = enemy ? MapBuilder.Instance.enemySpawnPositions : MapBuilder.Instance.playerSpawnPositions;
        if (positions == null || positions.Length == 0) return;
        p.transform.position = positions[UnityEngine.Random.Range(0, positions.Length)];
    }
}
