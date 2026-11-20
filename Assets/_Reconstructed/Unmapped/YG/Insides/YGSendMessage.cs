// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7175, token: 0x020001A2

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG.Insides
{
    public partial class YGSendMessage : global::UnityEngine.MonoBehaviour
    {
        public global::YG.PlatformYG2.JsonAuth jsonAuth; // field token 0x04000D0C

        public void SetAuth(string data) { try { jsonAuth = JsonUtility.FromJson<global::YG.PlatformYG2.JsonAuth>(data); } catch { jsonAuth = new global::YG.PlatformYG2.JsonAuth(); } LoggedIn(); }
        public void LoggedIn() { YGInsides.LoggedIn(); }
        public void SetEnvirData(string data) { RecoveredPlatformRuntime.SetStat("environment_json", data); }
        public void OnGameLabelSuccess() { YGInsides.OnGameLabelSuccess(); }
        public void OnGameLabelFail() { YGInsides.OnGameLabelFail(); }
        public void OpenInterAdv() { YGInsides.OpenInterAdv(); }
        public void CloseInterAdv(string wasShown) { YGInsides.CloseInterAdv(wasShown); }
        public void CloseInterAdv() { YGInsides.CloseInterAdv(); }
        public void ResetTimerInterAdv() { YGInsides.ResetTimerInterAdv(); }
        public void ErrorInterAdv() { YGInsides.ErrorInterAdv(); }
        public void LeaderboardEntries(string data) { RecoveredPlatformRuntime.SetStat("leaderboard_json", data); }
        public void PaymentsEntries(string data) { RecoveredPlatformRuntime.SetStat("payments_json", data); }
        public void OnPurchaseSuccess(string id) { YGInsides.OnPurchaseSuccess(id); }
        public void OnPurchaseFailed(string id) { YGInsides.OnPurchaseFailed(id); }
        public void ReceiveStats(string json) { RecoveredPlatformRuntime.SetStat("stats_json", json); }
        public void ReviewSent(string feedbackSent) { YGInsides.ReviewSent(string.Equals(feedbackSent, "true", StringComparison.OrdinalIgnoreCase) || feedbackSent == "1"); }
        public void OpenRewardedAdv() { YGInsides.OpenRewardedAdv(); }
        public void CloseRewardedAdv() { YGInsides.CloseRewardedAdv(); }
        public void RewardAdv(string id) { YGInsides.RewardAdv(id); }
        public void ErrorRewardedAdv() { YGInsides.ErrorRewardedAdv(); }
        public void SetLoadSaves(string data) { YGInsides.SetLoadSaves(data); }
        public void InitSDKComplete() { RecoveredPlatformRuntime.SetGameReady(); }
        public void SetPauseGame(string pause) { YG2.PauseGame(string.Equals(pause, "true", StringComparison.OrdinalIgnoreCase) || pause == "1"); }
        public void SetFocusWindowGame(string visible) { YG2.SetFocusWindowGame(string.Equals(visible, "true", StringComparison.OrdinalIgnoreCase) || visible == "1"); }
        private void Start() { RecoveredSaveRuntime.Initialize(); }
        public void GetDataInvoke() { YGInsides.GetDataInvoke(); }


        public class JsonPayments
        {
            public string[] id;
            public string[] title;
            public string[] description;
            public string[] imageURI;
            public string[] price;
            public string[] priceValue;
            public string[] priceCurrencyCode;
            public string[] currencyImageURL;
            public bool[] consumed;
            public string language;
        }
    }
}
