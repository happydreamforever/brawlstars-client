// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/GameTimePanelController.cs
// Metadata type index: 7016, token: 0x02000104

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameTimePanelController : global::UnityEngine.MonoBehaviour
{
    public float gameTimeFloat; // field token 0x0400083F
    public int gameTime; // field token 0x04000840
    public TMPro.TextMeshProUGUI timer5min; // field token 0x04000841
    public TMPro.TextMeshProUGUI timer15min; // field token 0x04000842
    public TMPro.TextMeshProUGUI timer30min; // field token 0x04000843
    public TMPro.TextMeshProUGUI timer1H; // field token 0x04000844
    public TMPro.TextMeshProUGUI timer2H; // field token 0x04000845
    public TMPro.TextMeshProUGUI timer3H; // field token 0x04000846
    public long allMin; // field token 0x04000847
    public long allSec; // field token 0x04000848
    public UnityEngine.GameObject getted5Min; // field token 0x04000849
    public UnityEngine.GameObject getted15Min; // field token 0x0400084A
    public UnityEngine.GameObject getted30Min; // field token 0x0400084B
    public UnityEngine.GameObject getted1H; // field token 0x0400084C
    public UnityEngine.GameObject getted2H; // field token 0x0400084D
    public UnityEngine.GameObject getted3H; // field token 0x0400084E
    public UnityEngine.GameObject enable5Min; // field token 0x0400084F
    public UnityEngine.GameObject enable15Min; // field token 0x04000850
    public UnityEngine.GameObject enable30Min; // field token 0x04000851
    public UnityEngine.GameObject enable1H; // field token 0x04000852
    public UnityEngine.GameObject enable2H; // field token 0x04000853
    public UnityEngine.GameObject enable3H; // field token 0x04000854
    public UnityEngine.GameObject get5Min; // field token 0x04000855
    public UnityEngine.GameObject get15Min; // field token 0x04000856
    public UnityEngine.GameObject get30Min; // field token 0x04000857
    public UnityEngine.GameObject get1H; // field token 0x04000858
    public UnityEngine.GameObject get2H; // field token 0x04000859
    public UnityEngine.GameObject get3H; // field token 0x0400085A
    public bool can5Min; // field token 0x0400085B
    public bool can15Min; // field token 0x0400085C
    public bool can30Min; // field token 0x0400085D
    public bool can1H; // field token 0x0400085E
    public bool can2H; // field token 0x0400085F
    public bool can3H; // field token 0x04000860
    public UnityEngine.GameObject notification; // field token 0x04000861
    public UnityEngine.GameObject canvas; // field token 0x04000862
    public TMPro.TextMeshProUGUI gameTimeText; // field token 0x04000863
    public float startGameTime; // field token 0x04000864

    private void Awake() {

        RecoveredSaveRuntime.Initialize();

        long day = RecoveredSaveRuntime.UnixSeconds() / 86400L;

        if (RecoveredSaveRuntime.Saves.currentDayForGameTime != day)

        {

            RecoveredSaveRuntime.Saves.currentDayForGameTime = day;

            RecoveredSaveRuntime.Saves.getted5MinReward = false;

            RecoveredSaveRuntime.Saves.getted15MinReward = false;

            RecoveredSaveRuntime.Saves.getted30MinReward = false;

            RecoveredSaveRuntime.Saves.getted1HReward = false;

            RecoveredSaveRuntime.Saves.getted2HReward = false;

            RecoveredSaveRuntime.Saves.getted3HReward = false;

            RecoveredSaveRuntime.Saves.gameTime = 0f;

        }

        startGameTime = Time.realtimeSinceStartup;

        RecoveredSaveRuntime.Saves.startGameTime = startGameTime;

        RecoveredSaveRuntime.Save();

    }
    private void FixedUpdate() {
        var s = RecoveredSaveRuntime.Saves;
        float session = Mathf.Max(0f, Time.realtimeSinceStartup - startGameTime);
        gameTimeFloat = Mathf.Max(0f, s.gameTime + session);
        gameTime = Mathf.FloorToInt(gameTimeFloat);
        s.allGameTime = Mathf.Max(s.allGameTime, s.allGameTimeSaved + session);
        if (gameTimeText != null) gameTimeText.text = SetTimerText((long)s.allGameTime);
        Set5min(); Set15min(); Set30min(); Set1h(); Set2h(); Set3h();
        bool any = can5Min || can15Min || can30Min || can1H || can2H || can3H;
        if (notification != null) notification.SetActive(any);
    }
    public void GetReward(int id) {
        var s = RecoveredSaveRuntime.Saves;
        s.gameTime = gameTimeFloat;
        startGameTime = Time.realtimeSinceStartup;
        s.startGameTime = startGameTime;
        switch (id)
        {
            case 0: if (!can5Min) return; s.getted5MinReward=true; RecoveredRewardRuntime.Grant(BoxController.TypeReward.StarrDrop,5); break;
            case 1: if (!can15Min) return; s.getted15MinReward=true; RecoveredRewardRuntime.Grant(BoxController.TypeReward.BoxBig,5); break;
            case 2: if (!can30Min) return; s.getted30MinReward=true; RecoveredRewardRuntime.Grant(BoxController.TypeReward.ChaosDrop,2); break;
            case 3: if (!can1H) return; s.getted1HReward=true; RecoveredRewardRuntime.Grant(BoxController.TypeReward.BoxMega,5); break;
            case 4: if (!can2H) return; s.getted2HReward=true; RecoveredRewardRuntime.Grant(BoxController.TypeReward.BlingBox5,5); break;
            case 5: if (!can3H) return; s.getted3HReward=true; RecoveredRewardRuntime.Grant(BoxController.TypeReward.BoxOmega,5); break;
            default: return;
        }
        RecoveredSaveRuntime.Save();
    }
    private void Set5min() {
        SetRewardState(300, RecoveredSaveRuntime.Saves.getted5MinReward, ref can5Min, timer5min, getted5Min, enable5Min, get5Min);
    }
    private void Set15min() {
        SetRewardState(900, RecoveredSaveRuntime.Saves.getted15MinReward, ref can15Min, timer15min, getted15Min, enable15Min, get15Min);
    }
    private void Set30min() {
        SetRewardState(1800, RecoveredSaveRuntime.Saves.getted30MinReward, ref can30Min, timer30min, getted30Min, enable30Min, get30Min);
    }
    private void Set1h() {
        SetRewardState(3600, RecoveredSaveRuntime.Saves.getted1HReward, ref can1H, timer1H, getted1H, enable1H, get1H);
    }
    private void Set2h() {
        SetRewardState(7200, RecoveredSaveRuntime.Saves.getted2HReward, ref can2H, timer2H, getted2H, enable2H, get2H);
    }
    private void Set3h() {
        SetRewardState(10800, RecoveredSaveRuntime.Saves.getted3HReward, ref can3H, timer3H, getted3H, enable3H, get3H);
    }
    public static string SetTimerText(long time) {
        long sec = Math.Max(0L, time);
        long h = sec / 3600L; long m = (sec % 3600L) / 60L; long s = sec % 60L;
        return h > 0 ? string.Format("{0}:{1:00}:{2:00}", h, m, s) : string.Format("{0}:{1:00}", m, s);
    }

    private void SetRewardState(int threshold, bool claimed, ref bool canClaim, TMPro.TextMeshProUGUI timer, GameObject claimedObject, GameObject enabledObject, GameObject claimObject)
    {
        int left = Mathf.Max(0, threshold - gameTime);
        canClaim = !claimed && gameTime >= threshold;
        if (timer != null) timer.text = SetTimerText(left);
        if (claimedObject != null) claimedObject.SetActive(claimed);
        if (enabledObject != null) enabledObject.SetActive(canClaim);
        if (claimObject != null) claimObject.SetActive(canClaim);
    }

}
