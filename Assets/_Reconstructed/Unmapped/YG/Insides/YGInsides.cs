// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7177, token: 0x020001A4

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG.Insides
{
    public partial class YGInsides
    {
        public object gameLabelDoneSaveKey; // field token 0x04000D17
        public object timeShowInterAdv; // field token 0x04000D18
        public object currentRewardID; // field token 0x04000D19
        public object rewardCallback; // field token 0x04000D1A
        public string STORAGE_KEY; // field token 0x04000D1B

        public global::YG.InfoYG infoYG { get; }
        public global::YG.IPlatformsYG2 iPlatform { get; }

        public static void LoggedIn() { RecoveredPlatformRuntime.SetStat("logged_in", true); }
        public static void OnGameLabelSuccess() { RecoveredPlatformRuntime.SetStat("game_label", "success"); }
        public static void OnGameLabelFail() { RecoveredPlatformRuntime.SetStat("game_label", "failed"); }
        public static void OpenInterAdv() { RecoveredPlatformRuntime.SetGameplay(false); }
        public static void CloseInterAdv(string wasShown) { CloseInterAdv(string.Equals(wasShown, "true", StringComparison.OrdinalIgnoreCase) || wasShown == "1"); }
        public static void CloseInterAdv(bool wasShown) { RecoveredPlatformRuntime.SetGameplay(true); RecoveredPlatformRuntime.SetStat("last_interstitial_shown", wasShown); }
        public static void CloseInterAdv() { CloseInterAdv(true); }
        public static void ErrorInterAdv() { RecoveredPlatformRuntime.SetStat("last_interstitial_error", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()); }
        public static void ResetTimerInterAdv() { SetTimerInterAdv(0); }
        public static void SetTimerInterAdv(int value) { UnityEngine.PlayerPrefs.SetInt("yg.interstitial.timer", value); UnityEngine.PlayerPrefs.Save(); }
        public static void SetTimerInterAdv() { SetTimerInterAdv((int)Time.realtimeSinceStartup); }
        public static global::YG.Utils.LB.LBData NoLBData(string nameLB) { return new global::YG.Utils.LB.LBData { technoName = nameLB, entries = "[]", isDefault = true, type = "number", currentPlayer = new global::YG.Utils.LB.LBCurrentPlayerData { rank = 1, score = RecoveredPlatformRuntime.GetLeaderboardScore(nameLB), extraData = string.Empty } }; }
        public static void OnPurchaseSuccess(string id) { RecoveredPlatformRuntime.SetStat("last_purchase", id); }
        public static void OnPurchaseFailed(string id) { RecoveredPlatformRuntime.SetStat("last_purchase_failed", id); }
        public static void ReviewSent(bool feedbackSent) { RecoveredPlatformRuntime.SetStat("review_sent", feedbackSent); }
        public static void OpenRewardedAdv() { RecoveredPlatformRuntime.SetGameplay(false); }
        public static void CloseRewardedAdv() { RecoveredPlatformRuntime.SetGameplay(true); }
        public static void RewardAdv(string id) { RecoveredPlatformRuntime.SetStat("last_rewarded_id", id); }
        public static void RewardAdv() { RewardAdv("default"); }
        private static void OnRewardedSuccess() { RecoveredPlatformRuntime.SetStat("reward_success", true); }
        public static void ErrorRewardedAdv() { RecoveredPlatformRuntime.SetStat("reward_error", true); }
        public static void LoadProgress() { RecoveredSaveRuntime.Initialize(); }
        public static void SaveLocal() { RecoveredSaveRuntime.Save(); }
        public static void LoadLocal() { RecoveredSaveRuntime.Initialize(); }
        public static void SaveCloud(bool ignoreTimer) { RecoveredSaveRuntime.Save(); RecoveredPlatformRuntime.SetStat("cloud_saved", ignoreTimer); }
        public static void LoadCloud() { RecoveredSaveRuntime.Initialize(); }
        public static void SetLoadSaves(string data) { if (!string.IsNullOrEmpty(data)) UnityEngine.PlayerPrefs.SetString("yg.cloud.raw", data); RecoveredSaveRuntime.Initialize(); }
        public static void Message(string message) { Debug.Log("[RecoveredYG] " + message); }
        public static void GetDataInvoke() { RecoveredPlatformRuntime.SetGameReady(); }
        public static void FreeBuffer_js(global::System.IntPtr ptr) { RecoveredPlatformRuntime.Metric("free_buffer", ptr.ToInt64()); }
        public static void FreeBuffer(global::System.IntPtr ptr) { FreeBuffer_js(ptr); }

        public enum DataState
        {
            Exist = 0,
            NotExist = 1,
            Broken = 2
        }
    }
}
