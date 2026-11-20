// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/PlayersHolder.cs
// Metadata type index: 6941, token: 0x020000B9

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PlayersHolder : global::UnityEngine.MonoBehaviour
{
    // field PlayersHolder <Instance>k__BackingField (token 0x04000633)
    public NPCController[] enemies; // field token 0x04000634 // TypeTree recovered: vector
    public PersonController[] friends; // field token 0x04000635 // TypeTree recovered: vector
    public CratePowerup[] nonStaticObjects; // field token 0x04000636 // TypeTree recovered: vector

    public static PlayersHolder Instance { get; set; }

    public void AddEnemy(NPCController enemy)
    {
        enemies = ReconstructedCombatRuntime.AddUnique(enemies, enemy);
    }
    public void AddFriend(PersonController friend)
    {
        friends = ReconstructedCombatRuntime.AddUnique(friends, friend);
    }
    public PersonController GetNearPlayer(global::UnityEngine.Vector3 position, object excepts, bool enemy)
    {
        PersonController[] source = enemy ? enemies : friends;
        PersonController best = null;
        float bestDistance = float.PositiveInfinity;
        if (source == null) return null;
        for (int i = 0; i < source.Length; i++)
        {
            var candidate = source[i];
            if (candidate == null || candidate.death || ReferenceEquals(candidate, excepts)) continue;
            float d = (candidate.transform.position - position).sqrMagnitude;
            if (d < bestDistance) { bestDistance = d; best = candidate; }
        }
        return best;
    }
    public CratePowerup GetNearNonStaticObject(global::UnityEngine.Vector3 position, object excepts)
    {
        CratePowerup best = null;
        float bestDistance = float.PositiveInfinity;
        if (nonStaticObjects == null) return null;
        for (int i = 0; i < nonStaticObjects.Length; i++)
        {
            var candidate = nonStaticObjects[i];
            if (candidate == null || ReferenceEquals(candidate, excepts)) continue;
            float d = (candidate.transform.position - position).sqrMagnitude;
            if (d < bestDistance) { bestDistance = d; best = candidate; }
        }
        return best;
    }
    public PersonController GetRandomPlayer(bool enemy, object excepts)
    {
        PersonController[] source = enemy ? enemies : friends;
        if (source == null || source.Length == 0) return null;
        int start = UnityEngine.Random.Range(0, source.Length);
        for (int n = 0; n < source.Length; n++)
        {
            var candidate = source[(start + n) % source.Length];
            if (candidate != null && !candidate.death && !ReferenceEquals(candidate, excepts)) return candidate;
        }
        return null;
    }
    private void Awake()
    {
        Instance = this;
        enemies = enemies ?? Array.Empty<NPCController>();
        friends = friends ?? Array.Empty<PersonController>();
        nonStaticObjects = nonStaticObjects ?? Array.Empty<CratePowerup>();
    }
    // Phase-7 map rebuild helper. Runtime-instantiated NPC/crate references from a previous map
    // must not survive into the next match. The scene-owned PlayerController is retained.
    public void ResetRuntimeRoster(PersonController scenePlayer)
    {
        enemies = Array.Empty<NPCController>();
        friends = scenePlayer != null ? new[] { scenePlayer } : Array.Empty<PersonController>();
        nonStaticObjects = Array.Empty<CratePowerup>();
    }
    public void SetAllPlayersDie()
    {
        if (friends != null) for (int i = 0; i < friends.Length; i++) if (friends[i] != null) friends[i].Die(false, false);
        if (enemies != null) for (int i = 0; i < enemies.Length; i++) if (enemies[i] != null) enemies[i].Die(false, false);
    }
    public void SetAllPlayersStop()
    {
        if (friends != null) for (int i = 0; i < friends.Length; i++) if (friends[i] != null) friends[i].StopWalk();
        if (enemies != null) for (int i = 0; i < enemies.Length; i++) if (enemies[i] != null) enemies[i].StopWalk();
    }

}
