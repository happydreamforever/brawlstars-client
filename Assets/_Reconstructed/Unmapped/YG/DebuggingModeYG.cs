// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7121, token: 0x0200016C

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class DebuggingModeYG : global::UnityEngine.MonoBehaviour
    {
        public string payloadPassword; // field token 0x04000BC7
        public bool debuggingInEditor; // field token 0x04000BC8
        public global::YG.DebuggingModeYG.LeaderboardTest leaderboard; // field token 0x04000BC9
        // field global::YG.DebuggingModeYG <Instance>k__BackingField (token 0x04000BCA)
        public UnityEngine.Canvas canvas; // field token 0x04000BCB
        public UnityEngine.Transform tr; // field token 0x04000BCC
        public object onRBTRecalculate; // field token 0x04000BCD
        public object onRBTExecuteCode; // field token 0x04000BCE
        public object onRBTActivity; // field token 0x04000BCF

        public global::YG.DebuggingModeYG Instance { get; set; }

        private void Awake() { Instance = this; if (canvas != null) canvas.enabled = debuggingInEditor || !Application.isEditor; }
        private void OnEnable() { Instance = this; }
        private void OnDisable() { if (ReferenceEquals(Instance, this)) Instance = null; }
        public void GetDataEvent() { RecoveredPlatformRuntime.Metric("debug_get_data_event"); }
        public void GetDataButton() { RecoveredSaveRuntime.Initialize(); GetDataEvent(); }
        public void SceneButton(int index) { if (index >= 0 && index < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings) UnityEngine.SceneManagement.SceneManager.LoadScene(index); }
        public void RBTRecalculateButton() { RecoveredConcreteRuntime.InvokeEvent(onRBTRecalculate); }
        public void RBTExecuteCodeButton() { RecoveredConcreteRuntime.InvokeEvent(onRBTExecuteCode); }
        public void RBTActivityButton(bool ativity) { if (canvas != null) canvas.enabled = ativity; RecoveredConcreteRuntime.InvokeEvent(onRBTActivity, ativity); }
        public void AuthCheckButton() { Debug.Log("[RecoveredYG] authorized=" + RecoveredPlatformRuntime.Authorized); }
        public void AuthDialogButton() { YG2.OpenAuthDialog(); }
        public void FullAdButton() { YG2.InterstitialAdvShow(); }
        public void VideoAdButton() { YG2.RewardedAdvShow("debug"); }
        public void StickyAdShowButton() { YG2.StickyAdActivity(true); }
        public void StickyAdHideButton() { YG2.StickyAdActivity(false); }
        public void RedefineLangButton() { RecoveredPlatformRuntime.Language = RecoveredPlatformRuntime.Language == "en" ? "ru" : "en"; }
        public void SwitchLanguage(global::UnityEngine.UI.Text text) { RedefineLangButton(); if (text != null) text.text = RecoveredPlatformRuntime.Language; }
        public void PromptDialogButton() { RecoveredPlatformRuntime.Metric("prompt_dialog"); }
        public void ReviewButton() { YG2.ReviewShow(); }
        public void BuyPurchaseButton() { YG2.BuyPayments("debug"); }
        public void DeletePurchaseButton() { RecoveredPlatformRuntime.SetStat("debug_purchase", string.Empty); }
        public void DeleteAllPurchasesButton() { RecoveredPlatformRuntime.SetStat("debug_purchases_cleared", true); }
        public void SaveButton() { RecoveredSaveRuntime.Save(); }
        public void LoadButton() { RecoveredSaveRuntime.Initialize(); }
        public void ResetSaveButton() { UnityEngine.PlayerPrefs.DeleteKey("brawl.reconstructed.save"); RecoveredSaveRuntime.Initialize(); }
        public void NewNameLB() { if (leaderboard != null && leaderboard.leaderboardYG != null) leaderboard.leaderboardYG.nameLB = "debug"; }
        public void NewScoreLB() { if (leaderboard != null && leaderboard.leaderboardYG != null) leaderboard.leaderboardYG.SetLeaderboard(RecoveredPlatformRuntime.GetLeaderboardScore(leaderboard.leaderboardYG.nameLB) + 1); }
        public void NewScoreLBTimeConvert() { if (leaderboard != null && leaderboard.leaderboardYG != null) leaderboard.leaderboardYG.SetLBTimeConvert(Time.realtimeSinceStartup); }


        public class LeaderboardTest
        {
            public global::YG.LeaderboardYG leaderboardYG;
            public object nameLbInputField;
            public object scoreLbInputField;
        }
    }
}
