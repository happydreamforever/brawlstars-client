// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7101, token: 0x0200014E

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class YG2
    {
        public global::YG.YG2.PlayerData player; // field token 0x04000A99
        public global::YG.YG2.BannerPosition position; // field token 0x04000A9A
        public object onBannerClicked; // field token 0x04000A9B
        public object onBannerError; // field token 0x04000A9C
        public object bannerSimulation; // field token 0x04000A9D
        public object clipboardCallbackAction; // field token 0x04000A9E
        public global::YG.YG2.EnvirData envir; // field token 0x04000A9F
        public object gameLabelCanShow; // field token 0x04000AA0
        public object onGameLabelSuccess; // field token 0x04000AA1
        public object onGameLabelFail; // field token 0x04000AA2
        public object onOpenInterAdv; // field token 0x04000AA3
        public object onCloseInterAdv; // field token 0x04000AA4
        public object onCloseInterAdvWasShow; // field token 0x04000AA5
        public object onErrorInterAdv; // field token 0x04000AA6
        public object skipIterAdv; // field token 0x04000AA7
        public object onGetLeaderboard; // field token 0x04000AA8
        public object developerURL; // field token 0x04000AA9
        public object allGames; // field token 0x04000AAA
        public object purchases; // field token 0x04000AAB
        public object langPayments; // field token 0x04000AAC
        public object onGetPayments; // field token 0x04000AAD
        public object onPurchaseSuccess; // field token 0x04000AAE
        public object onPurchaseFailed; // field token 0x04000AAF
        public object playerStats; // field token 0x04000AB0
        public string KEY_STATES; // field token 0x04000AB1
        public object reviewCanShow; // field token 0x04000AB2
        public object onReviewSent; // field token 0x04000AB3
        public object onOpenRewardedAdv; // field token 0x04000AB4
        public object onCloseRewardedAdv; // field token 0x04000AB5
        public object onRewardAdv; // field token 0x04000AB6
        public object onErrorRewardedAdv; // field token 0x04000AB7
        public global::YG.SavesYG saves; // field token 0x04000AB8
        public object onDefaultSaves; // field token 0x04000AB9
        public object isFirstSession; // field token 0x04000ABA
        public object onPauseGame; // field token 0x04000ABB
        public object pauseGame; // field token 0x04000ABC
        public object firstPauseGameForInterAdvEvent; // field token 0x04000ABD
        public object firstPauseGameForInterAdvEventComplete; // field token 0x04000ABE
        public object gameplaying; // field token 0x04000ABF
        public object saveGameplayState; // field token 0x04000AC0
        public object gameReadyDone; // field token 0x04000AC1
        public object visibilityWindowGame; // field token 0x04000AC2
        public object onFocusWindowGame; // field token 0x04000AC3
        public object onShowWindowGame; // field token 0x04000AC4
        public object onHideWindowGame; // field token 0x04000AC5
        public global::YG.IPlatformsYG2 iPlatform; // field token 0x04000AC6
        public global::YG.IPlatformsYG2 iPlatformNoRealization; // field token 0x04000AC7
        public global::YG.Insides.YGSendMessage sendMessage; // field token 0x04000AC8
        public global::YG.Insides.OptionalPlatform optionalPlatform; // field token 0x04000AC9
        public object _SDKEnabled; // field token 0x04000ACA
        public object isFirstGameSession; // field token 0x04000ACB
        public object syncInitSDKComplete; // field token 0x04000ACC
        public object awakePassed; // field token 0x04000ACD
        public object onGetSDKData; // field token 0x04000ACE
        public object nowInterAdv; // field token 0x04000ACF
        public object nowRewardAdv; // field token 0x04000AD0
        public object onAdvNotification; // field token 0x04000AD1
        public object onOpenAnyAdv; // field token 0x04000AD2
        public object onCloseAnyAdv; // field token 0x04000AD3
        public object onErrorAnyAdv; // field token 0x04000AD4

        public bool isFullscreen { get; }
        public float timerInterAdv { get; }
        public bool isTimerAdvCompleted { get; }
        public int interAdvInterval { get; }
        public bool isPauseGame { get; }
        public bool isGameplaying { get; }
        public bool isFocusWindowGame { get; }
        public global::YG.InfoYG infoYG { get; }
        public string platform { get; }
        public int buildNumber { get; }
        public bool isSDKEnabled { get; }
        public bool nowAdsShow { get; }

        private static readonly PlayerData runtimePlayer = new PlayerData { auth=true, name="Player", id="", photo="", payingStatus=PayingStatus.Unknown };
        private static readonly EnvirData runtimeEnvir = new EnvirData { language="en", domain=RecoveredPlatformRuntime.Domain, deviceType=Application.isMobilePlatform?"mobile":"desktop", isDesktop=!Application.isMobilePlatform, platform=Application.platform.ToString(), browser="Unity" };
        private static BannerPosition runtimeBannerPosition = BannerPosition.Bottom;
        private static void InitAuth() { RecoveredSaveRuntime.Initialize();runtimePlayer.auth=RecoveredPlatformRuntime.Authorized;runtimePlayer.name=RecoveredPlatformRuntime.PlayerName;runtimePlayer.id=RecoveredPlatformRuntime.PlayerId; }
        public static void GetAuth() { InitAuth(); }
        public static void OpenAuthDialog() { InitAuth(); }
        public static void SetBannerPosition(global::YG.YG2.BannerPosition bannerPosition) { runtimeBannerPosition=bannerPosition; }
        public static void LoadBanner() { RecoveredPlatformRuntime.SetBannerVisible(false); }
        public static void ShowBanner() { RecoveredPlatformRuntime.SetBannerVisible(true); }
        public static void HideBanner() { RecoveredPlatformRuntime.SetBannerVisible(false); }
        public static void DestroyBanner() { RecoveredPlatformRuntime.SetBannerVisible(false); }
        private static void SetClipboardText_js(string text) { RecoveredPlatformRuntime.CopyToClipboard(text); }
        private static void GetClipboardTextAsync_js(global::System.IntPtr callbackPointer) { RecoveredPlatformRuntime.Metric("clipboard_read",callbackPointer.ToInt64()); }
        private static void FreeClipboardText_js(global::System.IntPtr textPointer) { RecoveredPlatformRuntime.Metric("clipboard_free",textPointer.ToInt64()); }
        private static void StaticClipboardCallback(int textPointer) { RecoveredPlatformRuntime.Metric("clipboard_callback",textPointer); }
        public static void SetClipboardText(string text) { RecoveredPlatformRuntime.CopyToClipboard(text); }
        public static void GetClipboardTextAsync(object callback) { RecoveredConcreteRuntime.InvokeEvent(callback,RecoveredPlatformRuntime.ReadClipboard()); }
        private static void InitEnvirData() { RecoveredSaveRuntime.Initialize();runtimeEnvir.language=RecoveredSaveRuntime.Saves.language;runtimeEnvir.isDesktop=true;runtimeEnvir.isMobile=false;runtimeEnvir.isTablet=false;runtimeEnvir.isTV=false; }
        public static void GetEnvirData() { InitEnvirData(); }
        public static void SetFullscreen(bool fullscreen) { RecoveredPlatformRuntime.SetFullscreen(fullscreen); }
        private static void InitGameLabel() { RecoveredPlatformRuntime.Metric("game_label_init"); }
        public static void GameLabelShowDialog() { RecoveredPlatformRuntime.Metric("game_label_show"); }
        private static void InitInterstitialAdv() { RecoveredPlatformRuntime.Metric("interstitial_init"); }
        public static void InterstitialAdvShow() { RecoveredPlatformRuntime.ShowInterstitial(null,null,null); }
        public static void SkipNextInterAdCall() { RecoveredPlatformRuntime.SkipNextInterstitial=true; }
        public static void SetLeaderboard(string nameLB, int score, string extraData) { RecoveredPlatformRuntime.SetLeaderboard(nameLB,score); }
        public static void SetLeaderboard(string nameLB, int score) { RecoveredPlatformRuntime.SetLeaderboard(nameLB,score); }
        public static void SetLBTimeConvert(string nameLB, float secondsScore, string extraData) { RecoveredPlatformRuntime.SetLeaderboard(nameLB,Mathf.RoundToInt(secondsScore*1000f)); }
        public static void SetLBTimeConvert(string nameLB, float secondsScore) { RecoveredPlatformRuntime.SetLeaderboard(nameLB,Mathf.RoundToInt(secondsScore*1000f)); }
        public static void GetLeaderboard(string nameLB, int quantityTop, int quantityAround, string photoSizeLB) { RecoveredPlatformRuntime.GetLeaderboardScore(nameLB); }
        public static void GetLeaderboard(string nameLB, int quantityTop, int quantityAround) { RecoveredPlatformRuntime.GetLeaderboardScore(nameLB); }
        public static void GetLeaderboard(string nameLB) { RecoveredPlatformRuntime.GetLeaderboardScore(nameLB); }
        private static void InitMetrica() { RecoveredPlatformRuntime.Metric("metrica_init"); }
        public static void MetricaSend(string eventName) { RecoveredPlatformRuntime.Metric(eventName,null); }
        public static void MetricaSend(string eventName, object eventData) { RecoveredPlatformRuntime.Metric(eventName,eventData); }
        public static void MetricaSend(string eventName, string nestedParam, string subNestedParam) { RecoveredPlatformRuntime.Metric(eventName,nestedParam+":"+subNestedParam); }
        public static void MetricaSend(string eventName, string nestedParam, object subNestedData) { RecoveredPlatformRuntime.Metric(eventName,nestedParam+":"+(subNestedData==null?"":subNestedData.ToString())); }
        private static void Log(string eventName, string eventParam) { Debug.Log("YG2 "+eventName+" "+eventParam); }
        private static void GetAllGamesInit() { RecoveredPlatformRuntime.Metric("all_games_init"); }
        public static global::YG.Utils.OpenURL.GameInfo GetGameByID(int appID) { return new global::YG.Utils.OpenURL.GameInfo(); }
        public static void OnDeveloperURL() { RecoveredPlatformRuntime.Metric("developer_url"); }
        public static void OnGameURL(int appID) { var g=GetGameByID(appID); if(g!=null&&!string.IsNullOrEmpty(g.url))RecoveredPlatformRuntime.OpenUrl(g.url); else RecoveredPlatformRuntime.Metric("game_url",appID); }
        public static void OnURL(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        private static void OpenURL(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        private static void OnURLWebGL(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        public static void OnURLDefineDomain(string url) { RecoveredPlatformRuntime.OpenUrl(url); }
        private static void InitPayments() { RecoveredPlatformRuntime.Metric("payments_init"); }
        public static void BuyPayments(string id) { Debug.LogWarning("Payment bridge unavailable in this runtime: "+id); }
        public static void ConsumePurchases(bool onPurchaseSuccess) { RecoveredPlatformRuntime.Metric("consume_purchases",onPurchaseSuccess); }
        public static void ConsumePurchases() { ConsumePurchases(true); }
        public static void ConsumePurchaseByID(string id, bool onPurchaseSuccess) { RecoveredPlatformRuntime.Metric("consume_purchase",id+":"+onPurchaseSuccess); }
        public static void ConsumePurchaseByID(string id) { ConsumePurchaseByID(id,true); }
        public static global::YG.Utils.Pay.Purchase PurchaseByID(string ID) { return new global::YG.Utils.Pay.Purchase(); }
        private static void InitStats() { RecoveredPlatformRuntime.Metric("stats_init"); }
        public static void LoadStats() { RecoveredPlatformRuntime.Metric("stats_load"); }
        public static int GetState(string key) { int v; return int.TryParse(RecoveredPlatformRuntime.GetStat(key,"0"),out v)?v:0; }
        public static object GetAllStats() { return new Dictionary<string,string>(); }
        public static void SetState(string key, int value) { RecoveredPlatformRuntime.SetStat(key,value); }
        public static void SetAllStats(object stats) { if(stats!=null)RecoveredPlatformRuntime.SetStat("all",stats.ToString()); }
        public static void ReceiveStatsJson(string jsonStats) { RecoveredPlatformRuntime.SetStat("json",jsonStats); }
        private static void InitReview() { RecoveredPlatformRuntime.Metric("review_init"); }
        public static void ReviewShow() { RecoveredPlatformRuntime.Metric("review_show",1); }
        public static void RewardedAdvShow(string id) { RecoveredPlatformRuntime.ShowRewarded(id,null,null,null,null); }
        public static void RewardedAdvShow(string id, global::System.Action callback) { RecoveredPlatformRuntime.ShowRewarded(id,null,callback,null,null); }
        public static long ServerTime() { return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); }
        public static void StickyAdActivity(bool activity) { RecoveredPlatformRuntime.SetBannerVisible(activity); }
        private static void InitStorage() { RecoveredSaveRuntime.Initialize(); }
        private static void OnDefaultSaves() { RecoveredSaveRuntime.Reset(); }
        public static void SetDefaultSaves() { RecoveredSaveRuntime.Reset(); }
        public static void SaveProgress() { RecoveredSaveRuntime.Save(); }
        public static void PauseGame(bool pause, bool editTimeScale, bool editAudioPause, bool editCursor, bool editEventSystem) { if(editTimeScale)Time.timeScale=pause?0f:1f;if(editAudioPause)AudioListener.pause=pause;if(editCursor)Cursor.visible=pause; }
        public static void PauseGame(bool pause) { PauseGame(pause,true,true,true,true); }
        public static void PauseGameNoEditEventSystem(bool pause) { PauseGame(pause,true,true,true,false); }
        public static void GameplayStart(bool useSaveGameplayState) { RecoveredPlatformRuntime.SetGameplay(true); }
        public static void GameplayStop(bool useSaveGameplayState) { RecoveredPlatformRuntime.SetGameplay(false); }
        private static void InitGRA() { RecoveredPlatformRuntime.SetGameReady(); }
        public static void GameReadyAPI() { RecoveredPlatformRuntime.SetGameReady(); }
        private static void InvokeGameReadyAPI() { RecoveredPlatformRuntime.SetGameReady(); }
        public static void SetFocusWindowGame(bool visible) { if(!visible)PauseGame(true);else PauseGame(false); }
        private static void Initialize() { InitAuth();InitEnvirData();InitStorage(); }
        private static void AwakeInit() { Initialize(); }
        public static void StartInit() { Initialize(); }
        public static void SyncInitialization() { Initialize();GameReadyAPI(); }
        public static void GetDataInvoke() { RecoveredSaveRuntime.Initialize(); }
        public static void Message(string message) { Debug.Log("YG2: "+message); }

        public enum PayingStatus
        {
            Paying,
            PartiallyPaying,
            NotPaying,
            Unknown
        }

        public class PlayerData
        {
            public bool auth;
            public string name;
            public string id;
            public string photo;
            public global::YG.YG2.PayingStatus payingStatus;
        }

        public enum BannerPosition
        {
            Top = 0,
            Bottom = 1,
            Left = 2,
            Right = 3
        }

        public class ClipboardCallback
        {
        }

        public class EnvirData
        {
            public string language;
            public string domain;
            public string deviceType;
            public bool isDesktop;
            public bool isMobile;
            public bool isTablet;
            public bool isTV;
            public string appID;
            public string browserLang;
            public string payload;
            public string platform;
            public string browser;
        }

        public class InitYG_0Attribute
        {
        }

        public class InitYG_1Attribute
        {
        }

        public class InitYG_2Attribute
        {
        }

        public class InitYGAttribute
        {
        }

        public class StartYGAttribute
        {
        }

        public enum Device
        {
            Desktop = 0,
            Mobile = 1,
            Tablet = 2,
            TV = 3
        }
    }
}
