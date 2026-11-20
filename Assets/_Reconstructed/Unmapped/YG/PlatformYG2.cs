// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7089, token: 0x02000149

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class PlatformYG2
    {
        public object clipboardCallbackAction; // field token 0x04000A81

        private static string InitPlayer_js() { return JsonUtility.ToJson(new JsonAuth { playerAuth = "true", playerName = RecoveredPlatformRuntime.PlayerName, playerId = RecoveredPlatformRuntime.PlayerId, playerPhoto = string.Empty, payingStatus = "unknown" }); }
        public void InitAuth() { GetAuth(); }
        public static void RequestAuth_js() { RecoveredPlatformRuntime.Metric("auth_request"); }
        public void GetAuth() { YG2.GetAuth(); }
        private static void OpenAuthDialog_js() { RecoveredPlatformRuntime.Metric("auth_dialog"); }
        public void OpenAuthDialog() { YG2.OpenAuthDialog(); }
        private static void SetClipboardText_js(string text) { RecoveredPlatformRuntime.CopyToClipboard(text); }
        public void SetClipboardText(string text) { RecoveredPlatformRuntime.CopyToClipboard(text); }
        private static void GetClipboardTextAsync_js(global::System.IntPtr callbackPointer) { RecoveredPlatformRuntime.Metric("clipboard_read", callbackPointer.ToInt64()); }
        private static void FreeClipboardText_js(global::System.IntPtr textPointer) { RecoveredPlatformRuntime.Metric("clipboard_release", textPointer.ToInt64()); }
        public void GetClipboardTextAsync(object callback) { RecoveredConcreteRuntime.InvokeEvent(callback, RecoveredPlatformRuntime.ReadClipboard()); }
        private void StaticClipboardCallback(int textPointer) { RecoveredConcreteRuntime.InvokeEvent(clipboardCallbackAction, RecoveredPlatformRuntime.ReadClipboard()); }
        private static string InitEnvironmentData_js() { return "{\\\"language\\\":\\\"" + RecoveredPlatformRuntime.Language + "\\\",\\\"domain\\\":\\\"" + RecoveredPlatformRuntime.Domain + "\\\"}"; }
        public void InitEnirData() { GetEnvirData(); }
        private static string RequestingEnvironmentData_js() { return InitEnvironmentData_js(); }
        public void GetEnvirData() { YG2.GetEnvirData(); }
        private static long SetFullscreen_js(bool fullscreen) { RecoveredPlatformRuntime.SetFullscreen(fullscreen); return fullscreen ? 1L : 0L; }
        public void SetFullscreen(bool fullscreen) { RecoveredPlatformRuntime.SetFullscreen(fullscreen); }
        private static bool IsFullscreen_js() { return Screen.fullScreen; }
        public bool IsFullscreen() { return Screen.fullScreen; }
        private static string InitGameLabe_js() { return "{\\\"available\\\":false}"; }
        public void GameLabelInit() { RecoveredPlatformRuntime.Metric("game_label_init"); }
        private static void GameLabelShowDialog_js() { RecoveredPlatformRuntime.Metric("game_label_show"); }
        public void GameLabelShowDialog() { YG2.GameLabelShowDialog(); }
        private static void InterstitialAdvShow_js() { RecoveredPlatformRuntime.ShowInterstitial(null, null, null); }
        public void InterstitialAdvShow() { YG2.InterstitialAdvShow(); }
        private static void SetLB_js(string nameLB, int score, string extraData) { RecoveredPlatformRuntime.SetLeaderboard(nameLB, score); }
        public void SetLeaderboard(string nameLB, int score, string extraData) { RecoveredPlatformRuntime.SetLeaderboard(nameLB, score); }
        private static void GetLB_js(string nameLB, int quantityTop, int quantityAround, string photoSizeLB, bool auth) { RecoveredPlatformRuntime.Metric("leaderboard_get", nameLB); }
        public void GetLeaderboard(string nameLB, int quantityTop, int quantityAround, string photoSizeLB) { RecoveredPlatformRuntime.Metric("leaderboard_get", nameLB); }
        private static string GetAllGames_js() { return "{\\\"appID\\\":[],\\\"title\\\":[],\\\"url\\\":[],\\\"coverURL\\\":[],\\\"iconURL\\\":[],\\\"developerURL\\\":\\\"\\\"}"; }
        public void GetAllGamesInit() { RecoveredPlatformRuntime.Metric("all_games_init"); }
        public void OnURLDefineDomain(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        private static string InitPayments_js() { return "{\\\"purchases\\\":[]}"; }
        public void InitPayments() { RecoveredPlatformRuntime.Metric("payments_init"); }
        private static void BuyPayments_js(string id) { Debug.Log("[RecoveredYG] purchase unavailable: " + id); }
        public void BuyPayments(string id) { YG2.BuyPayments(id); }
        private static void ConsumePurchases_js(bool onPurchaseSuccess) { RecoveredPlatformRuntime.Metric("consume_purchases", onPurchaseSuccess); }
        public void ConsumePurchases(bool onPurchaseSuccess) { YG2.ConsumePurchases(onPurchaseSuccess); }
        private static void ConsumePurchase_js(string id, bool onPurchaseSuccess) { RecoveredPlatformRuntime.Metric("consume_purchase", id); }
        public void ConsumePurchaseByID(string id, bool onPurchaseSuccess) { RecoveredPlatformRuntime.Metric("consume_purchase", id); }
        private static string InitStats_js() { return "{}"; }
        public void InitStats() { RecoveredPlatformRuntime.Metric("stats_init"); }
        private static void GetStats_js() { RecoveredPlatformRuntime.Metric("stats_load"); }
        public void LoadStats() { RecoveredPlatformRuntime.Metric("stats_load"); }
        private static void SetStats_js(string jsonStats) { RecoveredPlatformRuntime.SetStat("json", jsonStats); }
        public void SetStats(object stats) { RecoveredPlatformRuntime.SetStat("stats", stats); }
        private static string InitReview_js() { return "{\\\"canReview\\\":false}"; }
        public void InitReview() { RecoveredPlatformRuntime.Metric("review_init"); }
        private static void Review_js() { RecoveredPlatformRuntime.Metric("review_show"); }
        public void ReviewShow() { YG2.ReviewShow(); }
        private static void RewardedAdvShow_js(string id) { RecoveredPlatformRuntime.ShowRewarded(id, null, null, null, null); }
        public void RewardedAdvShow(string id) { YG2.RewardedAdvShow(id); }
        private static global::System.IntPtr ServerTime_js() { return global::System.IntPtr.Zero; }
        public long ServerTime() { return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); }
        private static void StickyAdActivity_js(bool activity) { RecoveredPlatformRuntime.SetBannerVisible(activity); }
        public void StickyAdActivity(bool activity) { YG2.StickyAdActivity(activity); }
        private static string InitCloud_js() { return "{}"; }
        private static string LoadCloud_js() { RecoveredSaveRuntime.Initialize(); return JsonUtility.ToJson(RecoveredSaveRuntime.Saves); }
        public void LoadCloud() { RecoveredSaveRuntime.Initialize(); }
        private static void SaveCloud_js(string jsonData, bool flush) { RecoveredPlatformRuntime.SetStat("cloud_json", jsonData); if (flush) PlayerPrefs.Save(); }
        public void SaveCloud() { RecoveredSaveRuntime.Save(); }
        private static bool IsInitSDK_js() { return true; }
        public void InitAwake() { RecoveredSaveRuntime.Initialize(); }
        private static void InitGame_js() { RecoveredPlatformRuntime.SetGameReady(); }
        public void InitComplete() { RecoveredPlatformRuntime.SetGameReady(); }
        private static void GameReadyAPI_js() { RecoveredPlatformRuntime.SetGameReady(); }
        public void GameReadyAPI() { YG2.GameReadyAPI(); }
        private static void GameplayStart_js() { RecoveredPlatformRuntime.SetGameplay(true); }
        public void GameplayStart() { YG2.GameplayStart(true); }
        private static void GameplayStop_js() { RecoveredPlatformRuntime.SetGameplay(false); }
        public void GameplayStop() { YG2.GameplayStop(true); }
        private static void LogStyledMessage(string message) { Debug.Log("[RecoveredYG] " + message); }
        public void Message(string message) { LogStyledMessage(message); }


        public class JsonAuth
        {
            public string playerAuth;
            public string playerName;
            public string playerId;
            public string playerPhoto;
            public string payingStatus;
        }

        public class ClipboardCallback
        {
        }

        public class JsonLB
        {
            public string technoName;
            public bool isDefault;
            public bool isInvertSortOrder;
            public int decimalOffset;
            public string type;
            public string entries;
            public int[] ranks;
            public string[] photos;
            public string[] names;
            public int[] scores;
            public string[] uniqueIDs;
            public string[] extraDataArray;
        }

        public class JsonAllGames
        {
            public int[] appID;
            public string[] title;
            public string[] url;
            public string[] coverURL;
            public string[] iconURL;
            public string developerURL;
        }
    }
}
