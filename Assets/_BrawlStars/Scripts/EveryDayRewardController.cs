// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/EveryDayRewardController.cs
// Metadata type index: 7010, token: 0x020000FD

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class EveryDayRewardController : global::UnityEngine.MonoBehaviour
{
    public EveryDayRewardController Instance; // field token 0x0400080D
    public TMPro.TextMeshProUGUI timerOnButton; // field token 0x0400080E
    public global::UnityEngine.UI.Text dayTextOnButton; // field token 0x0400080F
    public UnityEngine.GameObject canClaim; // field token 0x04000810
    public UnityEngine.Transform stagesHolder; // field token 0x04000811
    public EveryDayStageController stagePrefab; // field token 0x04000812
    public long time; // field token 0x04000813
    public EveryDayStageController currentStage; // field token 0x04000814
    public Reward[] rewards; // field token 0x04000815 // TypeTree recovered: Reward
    public EveryDayStageController[] stages; // field token 0x04000816 // TypeTree recovered: vector
    public float step; // field token 0x04000817

    private void Awake() {

        Instance = this;

        RecoveredSaveRuntime.Initialize();

        if (rewards == null || rewards.Length == 0) rewards = RecoveredDailyRewardTable.Create();

        UpdateData();

    }
    private void FixedUpdate() {
        UpdateTimer();
    }
    public void UpdateData() {
        RecoveredSaveRuntime.Initialize();
        if (rewards == null || rewards.Length == 0) rewards = RecoveredDailyRewardTable.Create();
        if (stagePrefab == null)
            stagePrefab = RecoveredBundleRuntime.LoadPrefabComponent<EveryDayStageController>("EveryDayRewardStage");
        int count = rewards.Length;
        if ((stages == null || stages.Length != count) && stagesHolder != null && stagePrefab != null)
        {
            if (stages != null) for (int i=0;i<stages.Length;i++) if (stages[i] != null) Destroy(stages[i].gameObject);
            stages = new EveryDayStageController[count];
            for (int i=0;i<count;i++) stages[i] = Instantiate(stagePrefab, stagesHolder);
        }
        for (int i=0;i<count;i++) if (stages != null && i < stages.Length && stages[i] != null) stages[i].UpdateData(rewards[i], i + 1);
        int current = Mathf.Clamp(RecoveredSaveRuntime.Saves.currentDay, 0, Mathf.Max(0,count-1));
        currentStage = stages != null && current < stages.Length ? stages[current] : null;
        if (dayTextOnButton != null) dayTextOnButton.text = (current + 1).ToString();
        UpdateTimer();
    }
    public void UpdateTimer() {
        long now = RecoveredSaveRuntime.UnixMilliseconds();
        long left = Mathf.Max(0f, (float)(RecoveredSaveRuntime.Saves.startWait - now)) > 0f ? RecoveredSaveRuntime.Saves.startWait - now : 0L;
        time = left;
        bool claim = left <= 0L;
        if (canClaim != null) canClaim.SetActive(claim);
        if (timerOnButton != null) timerOnButton.text = EveryDayStageController.FormatMilliseconds(left);
        if (currentStage != null) { if (claim) currentStage.Enable(); else currentStage.Unclaim(); }
    }
    public bool CanGetReward(int id) {
        RecoveredSaveRuntime.Initialize();
        if (rewards == null || rewards.Length == 0) return false;
        int current = Mathf.Clamp(RecoveredSaveRuntime.Saves.currentDay, 0, rewards.Length - 1);
        return id == current && RecoveredSaveRuntime.UnixMilliseconds() >= RecoveredSaveRuntime.Saves.startWait;
    }
    public void CheckLastReward(int id) {
        if (!CanGetReward(id)) return;
        int count = rewards != null && rewards.Length > 0 ? rewards.Length : 7;
        RecoveredSaveRuntime.Saves.currentDay++;
        if (RecoveredSaveRuntime.Saves.currentDay >= count) { RecoveredSaveRuntime.Saves.currentDay = 0; RecoveredSaveRuntime.Saves.secondWeek = true; }
        RecoveredSaveRuntime.Saves.startWait = RecoveredSaveRuntime.UnixMilliseconds() + 24L * 60L * 60L * 1000L;
        RecoveredSaveRuntime.Save();
        UpdateData();
    }


    [System.Serializable]
    public struct Reward
    {
        public BoxController.TypeReward type;
        public int amount;
    }
    private static class RecoveredDailyRewardTable
    {
        public static Reward[] Create()
        {
            return new[] {
                new Reward { type=BoxController.TypeReward.BoxBig, amount=3 },
                new Reward { type=BoxController.TypeReward.BoxMega, amount=3 },
                new Reward { type=BoxController.TypeReward.Gems, amount=100 },
                new Reward { type=BoxController.TypeReward.ChaosDrop, amount=3 },
                new Reward { type=BoxController.TypeReward.BlingBox3, amount=1 },
                new Reward { type=BoxController.TypeReward.BlingBox4, amount=1 },
                new Reward { type=BoxController.TypeReward.BoxOmega, amount=1 }
            };
        }
    }

}
