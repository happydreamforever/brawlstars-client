// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7071, token: 0x0200013B

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RedefineYG
{
    public partial class PlayerPrefs
    {
        public static void SetString(string key, string value) { UnityEngine.PlayerPrefs.SetString(key, value ?? string.Empty); }
        public static string GetString(string key) { return UnityEngine.PlayerPrefs.GetString(key, string.Empty); }
        public static string GetString(string key, string defaultValue) { return UnityEngine.PlayerPrefs.GetString(key, defaultValue); }
        public static void SetFloat(string key, float value) { UnityEngine.PlayerPrefs.SetFloat(key, value); }
        public static float GetFloat(string key) { return UnityEngine.PlayerPrefs.GetFloat(key, 0f); }
        public static float GetFloat(string key, float defaultValue) { return UnityEngine.PlayerPrefs.GetFloat(key, defaultValue); }
        public static void SetInt(string key, int value) { UnityEngine.PlayerPrefs.SetInt(key, value); }
        public static int GetInt(string key) { return UnityEngine.PlayerPrefs.GetInt(key, 0); }
        public static int GetInt(string key, int defaultValue) { return UnityEngine.PlayerPrefs.GetInt(key, defaultValue); }
        public static bool HasKey(string key) { return UnityEngine.PlayerPrefs.HasKey(key); }
        public static void DeleteKey(string key) { UnityEngine.PlayerPrefs.DeleteKey(key); }
        public static void DeleteAll() { UnityEngine.PlayerPrefs.DeleteAll(); }
        public static void Save() { UnityEngine.PlayerPrefs.Save(); }
    }
}
