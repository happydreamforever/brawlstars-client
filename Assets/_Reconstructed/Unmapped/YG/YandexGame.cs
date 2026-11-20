// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7161, token: 0x02000193

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class YandexGame : global::UnityEngine.MonoBehaviour
    {
        public bool singleton; // field token 0x04000CC1
        public object ResolvedAuthorization; // field token 0x04000CC2
        public object RejectedAuthorization; // field token 0x04000CC3
        public object OpenFullscreenAd; // field token 0x04000CC4
        public object CloseFullscreenAd; // field token 0x04000CC5
        public object ErrorFullscreenAd; // field token 0x04000CC6
        public object OpenVideoAd; // field token 0x04000CC7
        public object CloseVideoAd; // field token 0x04000CC8
        public object RewardVideoAd; // field token 0x04000CC9
        public object ErrorVideoAd; // field token 0x04000CCA
        public object PurchaseSuccess; // field token 0x04000CCB
        public object PurchaseFailed; // field token 0x04000CCC
        public object PromptDo; // field token 0x04000CCD
        public object PromptFail; // field token 0x04000CCE
        public object ReviewDo; // field token 0x04000CCF
        public object Instance; // field token 0x04000CD0
        public object GetDataEvent; // field token 0x04000CD1
        public object SwitchLangEvent; // field token 0x04000CD2
        public object OpenFullAdEvent; // field token 0x04000CD3
        public object CloseFullAdEvent; // field token 0x04000CD4
        public object OpenVideoEvent; // field token 0x04000CD5
        public object CloseVideoEvent; // field token 0x04000CD6
        public object RewardVideoEvent; // field token 0x04000CD7
        public object interstitialRequestInFlight; // field token 0x04000CD8
        public object delay; // field token 0x04000CD9

        public bool SDKEnabled { get { return true; } }
        public bool nowAdsShow { get { return RecoveredPlatformRuntime.AnyAdVisible; } }
        public bool nowFullAd { get { return RecoveredPlatformRuntime.AnyAdVisible; } }
        public bool nowVideoAd { get { return RecoveredPlatformRuntime.AnyAdVisible; } }
        public bool auth { get { return RecoveredPlatformRuntime.Authorized; } }
        public string playerName { get { return RecoveredPlatformRuntime.PlayerName; } }
        public string playerId { get { return RecoveredPlatformRuntime.PlayerId; } }
        public string playerPhoto { get { return string.Empty; } }
        public global::YG.YandexGame.JsonEnvironmentData EnvironmentData { get { return new JsonEnvironmentData { language=lang,domain=RecoveredPlatformRuntime.Domain,deviceType=Application.isMobilePlatform?"mobile":"desktop",isDesktop=!Application.isMobilePlatform,platform=Application.platform.ToString(),browser="Unity" }; } }
        public string lang { get { RecoveredSaveRuntime.Initialize();return RecoveredSaveRuntime.Saves.language; } }
        public global::YG.SavesYG savesData { get; set; }

        private static YandexGame runtimeInstance;
        private static YandexGame Runtime { get { if(runtimeInstance==null)runtimeInstance=UnityEngine.Object.FindFirstObjectByType<YandexGame>(); return runtimeInstance; } }
        private void Awake() { runtimeInstance=this; Instance=this; RecoveredSaveRuntime.Initialize(); savesData=RecoveredSaveRuntime.Saves; }
        private void OnEnable() { runtimeInstance=this;RecoveredSaveRuntime.Initialize();savesData=RecoveredSaveRuntime.Saves;OnGetSDKData(); }
        private void OnDisable() { if(runtimeInstance==this)runtimeInstance=null; }
        private void OnGetSDKData() { RecoveredConcreteRuntime.InvokeEvent(GetDataEvent);RecoveredConcreteRuntime.InvokeEvent(ResolvedAuthorization); }
        public void _GameReadyAPI() { RecoveredPlatformRuntime.SetGameReady(); }
        public void _GameplayStart() { RecoveredPlatformRuntime.SetGameplay(true); }
        public void _GameplayStop() { RecoveredPlatformRuntime.SetGameplay(false); }
        public static void GameReadyAPI() { RecoveredPlatformRuntime.SetGameReady(); }
        public static void GameplayStart() { RecoveredPlatformRuntime.SetGameplay(true); }
        public static void GameplayStop() { RecoveredPlatformRuntime.SetGameplay(false); }
        public static void FullscreenShow() { var r=Runtime;if(r!=null)r._FullscreenShow();else RecoveredPlatformRuntime.ShowInterstitial(null,null,null); }
        public void _FullscreenShow() { RecoveredPlatformRuntime.ShowInterstitial(OpenFullscreenAd,CloseFullscreenAd,ErrorFullscreenAd);OnOpenInterAdv();OnCloseInterAdv(); }
        private void OnOpenInterAdv() { RecoveredConcreteRuntime.InvokeEvent(OpenFullAdEvent);RecoveredConcreteRuntime.InvokeEvent(OpenFullscreenAd); }
        private void OnCloseInterAdv() { RecoveredConcreteRuntime.InvokeEvent(CloseFullAdEvent);RecoveredConcreteRuntime.InvokeEvent(CloseFullscreenAd,true); }
        private void OnErrorInterAdv() { RecoveredConcreteRuntime.InvokeEvent(ErrorFullscreenAd); }
        public static void RewVideoShow(int id) { var r=Runtime;if(r!=null)r._RewardedShow(id);else RecoveredPlatformRuntime.ShowRewarded(id.ToString(),null,null,null,null); }
        public void _RewardedShow(int id) { RecoveredPlatformRuntime.ShowRewarded(id.ToString(),OpenVideoAd,RewardVideoAd,CloseVideoAd,ErrorVideoAd);OnOpenRewardedAdv();OnRewardAdv(id.ToString());OnCloseRewardedAdv(); }
        private void OnOpenRewardedAdv() { RecoveredConcreteRuntime.InvokeEvent(OpenVideoEvent);RecoveredConcreteRuntime.InvokeEvent(OpenVideoAd); }
        private void OnCloseRewardedAdv() { RecoveredConcreteRuntime.InvokeEvent(CloseVideoEvent);RecoveredConcreteRuntime.InvokeEvent(CloseVideoAd); }
        private void OnRewardAdv(string id) { RecoveredConcreteRuntime.InvokeEvent(RewardVideoEvent,id);RecoveredConcreteRuntime.InvokeEvent(RewardVideoAd,id);RecoveredConcreteRuntime.InvokeEvent(RewardVideoAd); }
        private void OnErrorRewardedAdv() { RecoveredConcreteRuntime.InvokeEvent(ErrorVideoAd); }
        public static void StickyAdActivity(bool activity) { RecoveredPlatformRuntime.SetBannerVisible(activity); }
        public void _StickyAdActivity(bool activity) { RecoveredPlatformRuntime.SetBannerVisible(activity); }
        public static void OpenAuthDialog() { var r=Runtime;if(r!=null)r._OpenAuthDialog(); }
        public void _RequestAuth() { RecoveredConcreteRuntime.InvokeEvent(ResolvedAuthorization); }
        public void _OpenAuthDialog() { _RequestAuth(); }
        public void _RequesEnvirData() { RecoveredConcreteRuntime.InvokeEvent(GetDataEvent); }
        public static void SwitchLanguage(string language) { var r=Runtime;if(r!=null)r._SwitchLanguage(language); }
        public void _LanguageRequest() { _SwitchLanguage(lang); }
        public void _SwitchLanguage(string language) { RecoveredSaveRuntime.Initialize();RecoveredSaveRuntime.Saves.savedLanguage="en";RecoveredSaveRuntime.Save();var l=UnityEngine.Object.FindFirstObjectByType<Localization>();if(l!=null)l.Localize("en");RecoveredConcreteRuntime.InvokeEvent(SwitchLangEvent,"en"); }
        public static void NewLeaderboardScores(string nameLB, int score) { RecoveredPlatformRuntime.SetLeaderboard(nameLB,score); }
        public static void NewLBScoreTimeConvert(string nameLB, float secondsScore) { RecoveredPlatformRuntime.SetLeaderboard(nameLB,Mathf.RoundToInt(secondsScore*1000f)); }
        public static void BuyPayments(string id) { var r=Runtime;if(r!=null)r._BuyPayments(id); }
        public static void ConsumePurchases() { var r=Runtime;if(r!=null)r._ConsumePurchases(); }
        public void _BuyPayments(string id) { OnPurchaseFailed(id); }
        public void _ConsumePurchases() { RecoveredPlatformRuntime.Metric("consume_purchases",1); }
        private void OnPurchaseSuccess(string id) { RecoveredConcreteRuntime.InvokeEvent(PurchaseSuccess,id); }
        private void OnPurchaseFailed(string id) { RecoveredConcreteRuntime.InvokeEvent(PurchaseFailed,id);Debug.Log("Payment bridge unavailable: "+id); }
        public static void ResetSaveProgress() { RecoveredSaveRuntime.Reset();var r=Runtime;if(r!=null)r.savesData=RecoveredSaveRuntime.Saves; }
        public static void SaveProgress() { var r=Runtime;if(r!=null&&r.savesData!=null){RecoveredSaveRuntime.CopyFrom(r.savesData);}RecoveredSaveRuntime.Save(); }
        public static void LoadProgress() { RecoveredSaveRuntime.Reload();var r=Runtime;if(r!=null)r.savesData=RecoveredSaveRuntime.Saves; }
        public void _ResetSaveProgress() { ResetSaveProgress(); }
        public void _SaveProgress() { if(savesData!=null)RecoveredSaveRuntime.CopyFrom(savesData);RecoveredSaveRuntime.Save();savesData=RecoveredSaveRuntime.Saves; }
        public void _LoadProgress() { RecoveredSaveRuntime.Reload();savesData=RecoveredSaveRuntime.Saves;RecoveredConcreteRuntime.InvokeEvent(GetDataEvent); }
        public static void SetFullscreen(bool fullscreen) { RecoveredPlatformRuntime.SetFullscreen(fullscreen); }
        public void _SetFullscreen(bool fullscreen) { RecoveredPlatformRuntime.SetFullscreen(fullscreen); }
        public static void OnURL_Yandex_DefineDomain(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        public static void OnAnyURL(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        public void _OnURL_Yandex_DefineDomain(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        public void _OnAnyURL(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        public void _ReviewShow(bool authDialog) { OnReviewSent(true); }
        private void OnReviewSent(bool b) { if(b){RecoveredSaveRuntime.Initialize();RecoveredSaveRuntime.Saves.hasReviewReward=true;RecoveredSaveRuntime.Save();RecoveredConcreteRuntime.InvokeEvent(ReviewDo);} }
        public void _PromptShow() { RecoveredConcreteRuntime.InvokeEvent(PromptDo); }
        private void OnGameLabelSuccess() { RecoveredConcreteRuntime.InvokeEvent(PromptDo); }
        private void OnGameLabelFail() { RecoveredConcreteRuntime.InvokeEvent(PromptFail); }


        public class JsonEnvironmentData
        {
            public string language;
            public string domain;
            public string deviceType;
            public bool isMobile;
            public bool isDesktop;
            public bool isTablet;
            public bool isTV;
            public string appID;
            public string browserLang;
            public string payload;
            public string platform;
            public string browser;
        }
    }
}
