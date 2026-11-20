// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7118, token: 0x02000167

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class EventsYG2 : global::UnityEngine.MonoBehaviour
    {
        public object m_Delegates; // field token 0x04000BA5

        public object delegates { get; set; }
        public object triggers { get; set; }

        private void Execute(global::YG.EventsYG2.EventYG2Type id)
        {
            var list = delegates as System.Collections.IEnumerable;
            if (list == null) list = m_Delegates as System.Collections.IEnumerable;
            if (list == null) return;
            foreach (var item in list)
            {
                var e = item as Entry;
                if (e != null && e.eventID == id) RecoveredConcreteRuntime.InvokeEvent(e.callback);
            }
        }
        private void OnEnable() { Execute(EventYG2Type.GetSDKData); }
        private void OnDisable() { RecoveredPlatformRuntime.SetGameplay(false); }
        public void _GameReadyAPI() { YG2.GameReadyAPI(); }
        public void _GameplayStart() { YG2.GameplayStart(true); }
        public void _GameplayStop() { YG2.GameplayStop(true); }
        public void _HappyTime() { RecoveredPlatformRuntime.Metric("happy_time"); }
        public void _PauseGame(bool pause) { YG2.PauseGame(pause); }
        public void _PauseGameNoEditEventSystem(bool pause) { YG2.PauseGameNoEditEventSystem(pause); }
        private void OnGetSDKData() { Execute(EventYG2Type.GetSDKData); }
        private void OnPauseGame(bool pause) { Execute(pause ? EventYG2Type.PauseStopGame : EventYG2Type.PauseResumeGame); }
        public void _InterstitialAdvShow() { YG2.InterstitialAdvShow(); }
        public void _ResetTimerInterAdv() { RecoveredPlatformRuntime.SkipNextInterstitial = false; }
        public void _FirstInterAdvShow_optionalPlatform() { YG2.InterstitialAdvShow(); }
        public void _OtherInterAdvShow_optionalPlatform() { YG2.InterstitialAdvShow(); }
        public void _LoadInterAdv_optionalPlatform() { RecoveredPlatformRuntime.Metric("interstitial_preload"); }
        private void OnOpenInterAdv() { Execute(EventYG2Type.OpenInterAdv); }
        private void OnCloseInterAdv() { Execute(EventYG2Type.CloseInterAdv); }
        private void OnErrorInterAdv() { Execute(EventYG2Type.ErrorInterAdv); }
        public void _RewardedAdvShow(string id) { YG2.RewardedAdvShow(id); }
        public void _LoadRewardedAdv_optionalPlatform() { RecoveredPlatformRuntime.Metric("rewarded_preload"); }
        private void OnOpenRewardedAdv() { Execute(EventYG2Type.OpenRewardedAdv); }
        private void OnCloseRewaededAdv() { Execute(EventYG2Type.CloseRewaededAdv); }
        private void OnRewardAdv(string id) { RecoveredPlatformRuntime.SetStat("last_rewarded_id", id); Execute(EventYG2Type.RewardAdv); }
        private void OnErrorRewardedAdv() { Execute(EventYG2Type.ErrorRewardedAdv); }
        public void _StickyAdActivity(bool activity) { YG2.StickyAdActivity(activity); }
        public void _GetAuth() { YG2.GetAuth(); Execute(RecoveredPlatformRuntime.Authorized ? EventYG2Type.AuthTrue : EventYG2Type.AuthFalse); }
        public void _OpenAuthDialog() { YG2.OpenAuthDialog(); }
        public void _GetEnvirData() { YG2.GetEnvirData(); }
        public void _BuyPayments(string id) { YG2.BuyPayments(id); }
        public void _ConsumePurchases() { YG2.ConsumePurchases(); }
        private void OnPurchaseSuccess(string id) { RecoveredPlatformRuntime.SetStat("last_purchase", id); Execute(EventYG2Type.PurchaseSuccess); }
        private void OnPurchaseFailed(string id) { RecoveredPlatformRuntime.SetStat("last_purchase_failed", id); Execute(EventYG2Type.PurchaseFailed); }
        public void _SetDefaultSaves() { PlayerPrefs.DeleteKey("brawl.reconstructed.save"); RecoveredSaveRuntime.Initialize(); }
        public void _SaveProgress() { RecoveredSaveRuntime.Save(); }
        public void _LoadProgress() { RecoveredSaveRuntime.Initialize(); }
        public void _SetFullscreen(bool fullscreen) { YG2.SetFullscreen(fullscreen); }
        public void _OnURLDefineDomain(string url) { YG2.OnURLDefineDomain(url); }
        public void _OnURL(string url) { YG2.OnURL(url); }
        public void _OnDeveloperURL() { RecoveredPlatformRuntime.Metric("developer_url"); }
        public void _OnGameURL(int appID) { RecoveredPlatformRuntime.Metric("game_url", appID); }
        public void _ReviewShow() { YG2.ReviewShow(); Execute(EventYG2Type.ReviewSuccess); }
        private void OnReviewSent(bool complete) { Execute(complete ? EventYG2Type.ReviewSuccess : EventYG2Type.ReviewFailed); }
        public void _GameLabelShowDialog() { YG2.GameLabelShowDialog(); }
        private void OnGameLabelSuccess() { Execute(EventYG2Type.GameLabelSuccess); }
        private void OnGameLabelFail() { Execute(EventYG2Type.GameLabelFail); }


        public enum EventYG2Type
        {
            GetSDKData = 0,
            PauseStopGame = 1,
            PauseResumeGame = 2,
            OpenInterAdv = 3,
            CloseInterAdv = 4,
            ErrorInterAdv = 5,
            OpenRewardedAdv = 6,
            CloseRewaededAdv = 7,
            RewardAdv = 8,
            ErrorRewardedAdv = 9,
            AuthTrue = 10,
            AuthFalse = 11,
            PurchaseSuccess = 12,
            PurchaseFailed = 13,
            ReviewSuccess = 14,
            ReviewFailed = 15,
            GameLabelSuccess = 16,
            GameLabelFail = 17
        }

        public class TriggerEvent
        {
        }

        public class Entry
        {
            public global::YG.EventsYG2.EventYG2Type eventID;
            public global::YG.EventsYG2.TriggerEvent callback;
        }
    }
}
