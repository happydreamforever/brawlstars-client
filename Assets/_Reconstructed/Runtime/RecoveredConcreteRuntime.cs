// PHASE 10 — concrete behavior helpers used by reconstructed method bodies.
// These helpers are intentionally operation-specific; they do not dispatch on recovered method names.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public static class RecoveredConcreteRuntime
{
    public static PersonController PersonFromCollider(Collider c)
    {
        if (c == null) return null;
        var p = c.GetComponent<PersonController>();
        if (p == null) p = c.GetComponentInParent<PersonController>();
        return p;
    }

    public static bool IsOpponent(PersonController a, PersonController b)
    {
        return ReconstructedCombatRuntime.IsEnemy(a, b);
    }

    public static List<PersonController> PersonsInRadius(Vector3 center, float radius)
    {
        var result = new List<PersonController>();
        float r2 = Mathf.Max(0f, radius) * Mathf.Max(0f, radius);
        var all = UnityEngine.Object.FindObjectsByType<PersonController>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            var p = all[i];
            if (p == null || p.death) continue;
            Vector3 d = p.transform.position - center; d.y = 0f;
            if (d.sqrMagnitude <= r2) result.Add(p);
        }
        return result;
    }

    public static int DamageArea(PersonController owner, Vector3 center, float radius, int damage, bool countAsSuper = true)
    {
        int hit = 0;
        var persons = PersonsInRadius(center, radius);
        for (int i = 0; i < persons.Count; i++)
        {
            var p = persons[i];
            if (p == owner || !IsOpponent(owner, p)) continue;
            p.GetHit(Mathf.Max(0, damage), owner, countAsSuper);
            hit++;
        }
        return hit;
    }

    public static int HealArea(PersonController owner, Vector3 center, float radius, int amount)
    {
        int hit = 0;
        var persons = PersonsInRadius(center, radius);
        for (int i = 0; i < persons.Count; i++)
        {
            var p = persons[i];
            if (p == null) continue;
            if (owner != null && p != owner && IsOpponent(owner, p)) continue;
            p.Heal(Mathf.Max(0, amount));
            hit++;
        }
        return hit;
    }

    public static void PushFrom(PersonController target, Vector3 center, float distance, float duration)
    {
        if (target == null) return;
        Vector3 dir = target.transform.position - center; dir.y = 0f;
        target.Push(ReconstructedCombatRuntime.SafeDirection(dir, target.transform.forward), Mathf.Max(0f, distance), Mathf.Max(0.01f, duration));
    }

    public static void PullTo(PersonController target, Vector3 center, float distance, float duration)
    {
        if (target == null) return;
        Vector3 dir = center - target.transform.position; dir.y = 0f;
        target.Push(ReconstructedCombatRuntime.SafeDirection(dir, -target.transform.forward), Mathf.Max(0f, distance), Mathf.Max(0.01f, duration));
    }

    public static void SetGameObjects(GameObject[] values, int activeIndex)
    {
        if (values == null) return;
        for (int i = 0; i < values.Length; i++) if (values[i] != null) values[i].SetActive(i == activeIndex);
    }

    public static void SetGameObjects(GameObject[] values, bool active)
    {
        if (values == null) return;
        for (int i = 0; i < values.Length; i++) if (values[i] != null) values[i].SetActive(active);
    }

    public static void SetImageColor(Image[] values, Color color)
    {
        if (values == null) return;
        for (int i = 0; i < values.Length; i++) if (values[i] != null) values[i].color = color;
    }

    public static void SetRendererColor(GameObject root, Color color)
    {
        if (root == null) return;
        var rs = root.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < rs.Length; i++)
        {
            var mats = rs[i].materials;
            for (int j = 0; j < mats.Length; j++) if (mats[j] != null && mats[j].HasProperty("_Color")) mats[j].color = color;
        }
    }

    public static bool HasAnimatorParameter(Animator animator, string parameter, AnimatorControllerParameterType? type = null)
    {
        if (animator == null || string.IsNullOrEmpty(parameter)) return false;
        var ps = animator.parameters;
        for (int i = 0; i < ps.Length; i++)
            if (ps[i].name == parameter && (!type.HasValue || ps[i].type == type.Value)) return true;
        return false;
    }

    public static void SetAnimatorBool(Animator animator, string parameter, bool value)
    {
        if (HasAnimatorParameter(animator, parameter, AnimatorControllerParameterType.Bool)) animator.SetBool(parameter, value);
    }

    public static void SetAnimatorTrigger(Animator animator, string parameter)
    {
        if (HasAnimatorParameter(animator, parameter, AnimatorControllerParameterType.Trigger)) animator.SetTrigger(parameter);
    }

    public static void PlayAnimatorState(Animator animator, string state)
    {
        if (animator == null || string.IsNullOrEmpty(state)) return;
        int h = Animator.StringToHash(state);
        if (animator.HasState(0, h)) animator.Play(h, 0, 0f);
    }

    public static void InvokeEvent(object evt, params object[] args)
    {
        if (evt == null) return;
        try
        {
            if (evt is Delegate d) { d.DynamicInvoke(args); return; }
            var methods = evt.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            for (int i = 0; i < methods.Length; i++)
            {
                var m = methods[i];
                if (m.Name != "Invoke") continue;
                var ps = m.GetParameters();
                if (ps.Length != args.Length) continue;
                m.Invoke(evt, args); return;
            }
        }
        catch (Exception e) { Debug.LogWarning("Recovered event invocation failed: " + e.Message); }
    }

    public static bool IListContains(object collection, object value)
    {
        var list = collection as IList;
        if (list == null) return false;
        for (int i = 0; i < list.Count; i++) if (ReferenceEquals(list[i], value) || Equals(list[i], value)) return true;
        return false;
    }

    public static void IListAddUnique(object collection, object value)
    {
        var list = collection as IList;
        if (list == null || value == null || list.IsFixedSize || list.IsReadOnly) return;
        if (!IListContains(list, value)) list.Add(value);
    }

    public static void IListRemove(object collection, object value)
    {
        var list = collection as IList;
        if (list == null || list.IsFixedSize || list.IsReadOnly) return;
        if (IListContains(list, value)) list.Remove(value);
    }

    public static T Nearest<T>(IEnumerable<T> values, Vector3 position) where T : Component
    {
        T best = null; float bestSq = float.PositiveInfinity;
        if (values == null) return null;
        foreach (var value in values)
        {
            if (value == null) continue;
            Vector3 d = value.transform.position - position; d.y = 0f;
            float sq = d.sqrMagnitude;
            if (sq < bestSq) { bestSq = sq; best = value; }
        }
        return best;
    }

    public static string FormatDurationSeconds(long seconds)
    {
        seconds = Math.Max(0L, seconds);
        long h = seconds / 3600L; long m = (seconds / 60L) % 60L; long s = seconds % 60L;
        return h > 0 ? string.Format("{0}:{1:00}:{2:00}", h, m, s) : string.Format("{0}:{1:00}", m, s);
    }

    public static int ClampIndex(int value, int length)
    {
        if (length <= 0) return -1;
        return Mathf.Clamp(value, 0, length - 1);
    }

    public static void DestroyChildren(Transform root)
    {
        if (root == null) return;
        for (int i = root.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(root.GetChild(i).gameObject);
    }

    public static bool IsUiPointerDown()
    {
        return Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
    }
}

namespace YG
{
    // Client-side platform fallback used when the original browser SDK bridge is unavailable
    // (for example while running the recovered project inside the Unity Editor).
    public static class RecoveredPlatformRuntime
    {
        private const string StatsKey = "brawl.reconstructed.yg.stats";
        private const string PlayerIdKey = "brawl.reconstructed.yg.player_id";
        private static readonly Dictionary<string,int> Leaderboards = new Dictionary<string,int>(StringComparer.Ordinal);
        private static readonly Dictionary<string,string> Stats = new Dictionary<string,string>(StringComparer.Ordinal);
        public static bool BannerVisible { get; private set; }
        public static bool GamePlaying { get; private set; }
        public static bool GameReady { get; private set; }
        public static bool AnyAdVisible { get; private set; }
        public static bool SkipNextInterstitial { get; set; }
        public static string LastMetric { get; private set; }

        public static string PlayerName { get { RecoveredSaveRuntime.Initialize(); return string.IsNullOrEmpty(RecoveredSaveRuntime.Saves.name) ? "Player" : RecoveredSaveRuntime.Saves.name; } }
        public static string PlayerId
        {
            get
            {
                string id = PlayerPrefs.GetString(PlayerIdKey, string.Empty);
                if (!string.IsNullOrEmpty(id)) return id;
                id = Guid.NewGuid().ToString("N");
                PlayerPrefs.SetString(PlayerIdKey, id); PlayerPrefs.Save();
                return id;
            }
        }
        public static bool Authorized { get { return true; } }
        public static string Domain
        {
            get
            {
                if (Application.isEditor) return "editor";
                string value = Application.absoluteURL;
                if (!string.IsNullOrEmpty(value)) { Uri uri; if (Uri.TryCreate(value, UriKind.Absolute, out uri) && !string.IsNullOrEmpty(uri.Host)) return uri.Host; }
                return Application.platform.ToString();
            }
        }
        public static void SetBannerVisible(bool visible) { BannerVisible = visible; }
        public static void SetGameReady() { GameReady = true; }
        public static void SetGameplay(bool playing) { GamePlaying = playing; if (playing) GameReady = true; }
        public static void SetFullscreen(bool fullscreen) { Screen.fullScreen = fullscreen; }
        public static void CopyToClipboard(string text) { GUIUtility.systemCopyBuffer = text ?? string.Empty; }
        public static string ReadClipboard() { return GUIUtility.systemCopyBuffer ?? string.Empty; }
        public static void ShowInterstitial(object onOpen, object onClose, object onError)
        {
            if (SkipNextInterstitial) { SkipNextInterstitial = false; RecoveredConcreteRuntime.InvokeEvent(onClose, false); return; }
            AnyAdVisible = true; RecoveredConcreteRuntime.InvokeEvent(onOpen); AnyAdVisible = false; RecoveredConcreteRuntime.InvokeEvent(onClose, false);
        }
        public static void ShowRewarded(string id, object onOpen, object onReward, object onClose, object onError)
        {
            AnyAdVisible = true; RecoveredConcreteRuntime.InvokeEvent(onOpen); AnyAdVisible = false; RecoveredConcreteRuntime.InvokeEvent(onClose);
        }
        public static void SetLeaderboard(string name, int score)
        {
            if (string.IsNullOrEmpty(name)) name = "default";
            int old; if (!Leaderboards.TryGetValue(name, out old) || score > old) Leaderboards[name] = score;
            PlayerPrefs.SetInt("brawl.reconstructed.lb." + name, Leaderboards[name]); PlayerPrefs.Save();
        }
        public static int GetLeaderboardScore(string name)
        {
            if (string.IsNullOrEmpty(name)) name = "default";
            int v; if (Leaderboards.TryGetValue(name, out v)) return v;
            v = PlayerPrefs.GetInt("brawl.reconstructed.lb." + name, 0); Leaderboards[name] = v; return v;
        }
        public static void SetStat(string name, object value)
        {
            if (string.IsNullOrEmpty(name)) return;
            Stats[name] = value == null ? string.Empty : Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
            PlayerPrefs.SetString(StatsKey + "." + name, Stats[name]); PlayerPrefs.Save();
        }
        public static string GetStat(string name, string fallback = "")
        {
            if (string.IsNullOrEmpty(name)) return fallback;
            string v; if (Stats.TryGetValue(name, out v)) return v;
            v = PlayerPrefs.GetString(StatsKey + "." + name, fallback); Stats[name] = v; return v;
        }
        public static void DeleteStats()
        {
            foreach (var k in new List<string>(Stats.Keys)) PlayerPrefs.DeleteKey(StatsKey + "." + k);
            Stats.Clear(); PlayerPrefs.Save();
        }
        public static void Metric(string name, object data = null)
        {
            LastMetric = string.IsNullOrEmpty(name) ? "event" : name;
            Debug.Log("[RecoveredYG] metric " + LastMetric + (data == null ? string.Empty : " " + data));
        }
        public static void OpenUrl(string url) { if (!string.IsNullOrEmpty(url)) Application.OpenURL(url); }
        public static string Language
        {
            get { return "en"; }
            set { RecoveredSaveRuntime.Initialize(); RecoveredSaveRuntime.Saves.savedLanguage = "en"; RecoveredSaveRuntime.Save(); }
        }
    }
}
