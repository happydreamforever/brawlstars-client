// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/RewardsAfterMatchController.cs
// Metadata type index: 6954, token: 0x020000C6

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class RewardsAfterMatchController : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject[] points; // field token 0x04000676
    public UnityEngine.GameObject[] starrsCurrent; // field token 0x04000677
    public UnityEngine.GameObject[] starrsClosed; // field token 0x04000678
    public UnityEngine.GameObject progress; // field token 0x04000679
    public UnityEngine.GameObject finish; // field token 0x0400067A
    public TMPro.TextMeshProUGUI timerText; // field token 0x0400067B

    private long nextResetUnix;
    private void Start() { RecoveredSaveRuntime.Initialize(); SetTime(); UpdateUI(); }
    private void UpdateUI() { var s=RecoveredSaveRuntime.Saves; int wins=Mathf.Max(0,s.winsToday); for(int i=0;i<points.Length;i++)if(points[i]!=null)points[i].SetActive(i<wins); bool[] claimed={s.get1RewardForWins,s.get2RewardForWins,s.get3RewardForWins}; for(int i=0;i<starrsCurrent.Length;i++)if(starrsCurrent[i]!=null)starrsCurrent[i].SetActive(i<claimed.Length&&!claimed[i]); for(int i=0;i<starrsClosed.Length;i++)if(starrsClosed[i]!=null)starrsClosed[i].SetActive(i>=claimed.Length||claimed[i]); bool done=CheckFinish(); if(progress!=null)progress.SetActive(!done); if(finish!=null)finish.SetActive(done); }
    private bool CheckFinish() { var s=RecoveredSaveRuntime.Saves; return s.get1RewardForWins&&s.get2RewardForWins&&s.get3RewardForWins; }
    private void FixedUpdate() { if(nextResetUnix<=0)SetTime(); long left=nextResetUnix-DateTimeOffset.UtcNow.ToUnixTimeSeconds(); if(left<=0){var s=RecoveredSaveRuntime.Saves;s.winsToday=0;s.get1RewardForWins=s.get2RewardForWins=s.get3RewardForWins=false;RecoveredSaveRuntime.Save();SetTime();UpdateUI();left=nextResetUnix-DateTimeOffset.UtcNow.ToUnixTimeSeconds();} if(timerText!=null)timerText.text=SetTimerText(left); }
    private void SetTime() { var now=DateTime.UtcNow; var next=now.Date.AddDays(1); nextResetUnix=new DateTimeOffset(next,TimeSpan.Zero).ToUnixTimeSeconds(); RecoveredSaveRuntime.Saves.currentDayEverForRewardsFoeWins=nextResetUnix; RecoveredSaveRuntime.Save(); }
    private string SetTimerText(long time) { return RecoveredConcreteRuntime.FormatDurationSeconds(time); }

}
