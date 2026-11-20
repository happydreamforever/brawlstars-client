// FUNCTIONAL RECONSTRUCTION SUPPORT — not original source.
// Contracts are recovered from the shipped Unity 6000.3.9f1 client metadata/TypeTrees.
// Behavior here is a conservative implementation intended to make the recovered gameplay scripts runnable.

using System;
using System.Collections.Generic;
using UnityEngine;

public static class ReconstructedCombatRuntime
{
    public static bool IsEnemy(PersonController a, PersonController b)
    {
        if (a == null || b == null || a == b) return false;

        var an = a as NPCController;
        var bn = b as NPCController;

        // The shipped NPCController exposes a serialized `enemy` flag. The local player
        // belongs to the friendly side; NPCs with enemy=true are opponents.
        bool aEnemy = an != null && an.enemy;
        bool bEnemy = bn != null && bn.enemy;
        return aEnemy != bEnemy;
    }

    public static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }

    public static Vector3 SafeDirection(Vector3 v, Vector3 fallback)
    {
        v = Flat(v);
        if (v.sqrMagnitude < 0.0001f) v = Flat(fallback);
        return v.sqrMagnitude < 0.0001f ? Vector3.forward : v.normalized;
    }

    public static Quaternion LookRotationFlat(Vector3 direction)
    {
        direction = SafeDirection(direction, Vector3.forward);
        return Quaternion.LookRotation(direction, Vector3.up);
    }

    public static int ScaleDamage(int baseDamage, float coefficient)
    {
        return Mathf.Max(0, Mathf.RoundToInt(baseDamage * Mathf.Max(0f, coefficient)));
    }

    public static T[] AddUnique<T>(T[] source, T value) where T : class
    {
        if (value == null) return source ?? Array.Empty<T>();
        if (source == null || source.Length == 0) return new[] { value };
        for (int i = 0; i < source.Length; i++) if (ReferenceEquals(source[i], value)) return source;
        var result = new T[source.Length + 1];
        Array.Copy(source, result, source.Length);
        result[result.Length - 1] = value;
        return result;
    }

    public static T[] Remove<T>(T[] source, T value) where T : class
    {
        if (source == null || source.Length == 0) return Array.Empty<T>();
        var list = new List<T>(source.Length);
        for (int i = 0; i < source.Length; i++)
            if (source[i] != null && !ReferenceEquals(source[i], value)) list.Add(source[i]);
        return list.ToArray();
    }
}
