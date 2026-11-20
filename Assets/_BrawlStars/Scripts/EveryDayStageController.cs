// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/EveryDayStageController.cs
// Metadata type index: 7012, token: 0x020000FF

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class EveryDayStageController : global::UnityEngine.MonoBehaviour
{
    public TMPro.TextMeshProUGUI timer; // field token 0x0400081A
    public TMPro.TextMeshProUGUI day; // field token 0x0400081B
    public UnityEngine.GameObject timerGO; // field token 0x0400081C
    public UnityEngine.GameObject check; // field token 0x0400081D
    public UnityEngine.GameObject enable; // field token 0x0400081E
    public UnityEngine.GameObject disable; // field token 0x0400081F
    public Reward[] rewards; // field token 0x04000820 // TypeTree recovered: Reward
    public BoxController.TypeReward typeReward; // field token 0x04000821
    public int id; // field token 0x04000822
    public int amount; // field token 0x04000823

    public void UpdateData(EveryDayRewardController.Reward data, int day) {

        typeReward = data.type;

        amount = data.amount;

        id = Mathf.Max(0, day - 1);

        if (this.day != null) this.day.text = day.ToString();

        if (rewards != null) for (int i=0;i<rewards.Length;i++)

        {

            bool active = rewards[i].type == typeReward;

            if (rewards[i].reward != null) rewards[i].reward.SetActive(active);

            if (active && rewards[i].amount != null) rewards[i].amount.text = "x" + amount;

        }

        Unclaim();

    }
    public string UpdateTimer(long time) {
        return FormatMilliseconds(Math.Max(0L, time));
    }
    public void GetReward() {
        var controller = UnityEngine.Object.FindFirstObjectByType<EveryDayRewardController>();
        if (controller == null || !controller.CanGetReward(id)) return;
        RecoveredRewardRuntime.Grant(typeReward, Mathf.Max(1, amount));
        Claim();
        controller.CheckLastReward(id);
    }
    public void Enable() {
        if (enable != null) enable.SetActive(true);
        if (disable != null) disable.SetActive(false);
        if (check != null) check.SetActive(false);
        if (timerGO != null) timerGO.SetActive(false);
    }
    public void Claim() {
        if (enable != null) enable.SetActive(false);
        if (disable != null) disable.SetActive(false);
        if (check != null) check.SetActive(true);
        if (timerGO != null) timerGO.SetActive(false);
    }
    public void Unclaim() {
        if (enable != null) enable.SetActive(false);
        if (disable != null) disable.SetActive(true);
        if (check != null) check.SetActive(false);
        if (timerGO != null) timerGO.SetActive(true);
    }


    [System.Serializable]
    public struct Reward
    {
        public BoxController.TypeReward type;
        public UnityEngine.GameObject reward;
        public TMPro.TextMeshProUGUI amount;
    }
    public static string FormatMilliseconds(long milliseconds)
    {
        long sec = Math.Max(0L, milliseconds / 1000L);
        long h = sec / 3600L; long m = (sec % 3600L) / 60L; long s = sec % 60L;
        return h > 0 ? string.Format("{0:00}:{1:00}:{2:00}", h, m, s) : string.Format("{0:00}:{1:00}", m, s);
    }

}
