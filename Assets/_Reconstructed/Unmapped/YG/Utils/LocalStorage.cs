// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7164, token: 0x02000198

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG.Utils
{
    public partial class LocalStorage
    {
        public static void SetKey_LocalStorage_js(string key, string value) { UnityEngine.PlayerPrefs.SetString("yg.local." + key, value ?? string.Empty); UnityEngine.PlayerPrefs.Save(); }
        public static void SetKey(string key, string value) { SetKey_LocalStorage_js(key, value); }
        public static string GetKey_LocalStorage_js(string key) { return UnityEngine.PlayerPrefs.GetString("yg.local." + key, string.Empty); }
        public static string GetKey(string key, object defaultValue) { return UnityEngine.PlayerPrefs.GetString("yg.local." + key, defaultValue == null ? string.Empty : Convert.ToString(defaultValue)); }
        private static int HasKey_LocalStorage_js(string key) { return UnityEngine.PlayerPrefs.HasKey("yg.local." + key) ? 1 : 0; }
        public static bool HasKey(string key) { return HasKey_LocalStorage_js(key) != 0; }
        public static void DeleteKey_LocalStorage_js(string key) { UnityEngine.PlayerPrefs.DeleteKey("yg.local." + key); UnityEngine.PlayerPrefs.Save(); }
        public static void DeleteKey(string key) { DeleteKey_LocalStorage_js(key); }
        public static void ClearAllKeys_LocalStorage_js() { UnityEngine.PlayerPrefs.DeleteAll(); UnityEngine.PlayerPrefs.Save(); }
        public static void DeleteAll() { ClearAllKeys_LocalStorage_js(); }
    }
}
