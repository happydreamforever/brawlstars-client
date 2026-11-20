// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/NewYearEvent.cs
// Metadata type index: 7031, token: 0x02000113

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class NewYearEvent : global::UnityEngine.MonoBehaviour
{
    public NewYearEvent Instance; // field token 0x040008B6
    public UnityEngine.GameObject canvas; // field token 0x040008B7
    public UnityEngine.GameObject eventButton; // field token 0x040008B8
    public TMPro.TextMeshProUGUI ballCounter; // field token 0x040008B9
    public UnityEngine.GameObject[] ballsHolders; // field token 0x040008BA
    public object ballsAnimators; // field token 0x040008BB
    public object ballsImages; // field token 0x040008BC
    public object winsProgressPoints; // field token 0x040008BD
    public global::UnityEngine.Color completeWinColor; // field token 0x040008BE
    public global::UnityEngine.Color noncompleteColor; // field token 0x040008BF
    public TMPro.TextMeshProUGUI remainsWinsCounter; // field token 0x040008C0
    public UnityEngine.GameObject glowBallForWins; // field token 0x040008C1
    public TMPro.TextMeshProUGUI timerText; // field token 0x040008C2
    public UnityEngine.GameObject giftLock; // field token 0x040008C3
    public object remainsBallCounters; // field token 0x040008C4
    public UnityEngine.GameObject notificatorHor; // field token 0x040008C5
    public UnityEngine.GameObject notificatorVert; // field token 0x040008C6
    public UnityEngine.GameObject getBallsCanvas; // field token 0x040008C7
    public TMPro.TextMeshProUGUI getBallsNumText; // field token 0x040008C8
    public UnityEngine.GameObject getBallsBall1; // field token 0x040008C9
    public UnityEngine.GameObject getBallsBall2; // field token 0x040008CA
    public UnityEngine.GameObject getBallsBall5; // field token 0x040008CB
    public UnityEngine.GameObject ballRewardCanvas; // field token 0x040008CC
    public UnityEngine.GameObject[] freeRewards; // field token 0x040008CD
    public UnityEngine.GameObject[] payableRewards; // field token 0x040008CE
    public UnityEngine.GameObject[] butClaim; // field token 0x040008CF
    public UnityEngine.GameObject[] butRemainsBalls; // field token 0x040008D0
    public UnityEngine.GameObject[] butLock; // field token 0x040008D1
    public UnityEngine.GameObject[] butClaimed; // field token 0x040008D2

    private const long FreeBallSeconds=43200L;
    private void Awake() { Instance=this;RecoveredSaveRuntime.Initialize(); }
    private void Start() { if(RecoveredSaveRuntime.Saves.valentinesTimeFreeBall<=0)RecoveredSaveRuntime.Saves.valentinesTimeFreeBall=RecoveredSaveRuntime.UnixSeconds()+FreeBallSeconds;UpdateData(); }
    private void FixedUpdate() { long left=RecoveredSaveRuntime.Saves.valentinesTimeFreeBall-RecoveredSaveRuntime.UnixSeconds();if(timerText!=null)timerText.text=left>0?RecoveredConcreteRuntime.FormatDurationSeconds(left):"FREE";if(giftLock!=null)giftLock.SetActive(left>0);CheckWins();CheckAnimCircles(); }
    public void UpdateData() { var s=RecoveredSaveRuntime.Saves;if(ballCounter!=null)ballCounter.text=Mathf.Max(0,s.valentinesBalls).ToString();if(remainsWinsCounter!=null)remainsWinsCounter.text=Mathf.Max(0,3-(s.valentinesWins%3)).ToString();if(ballsHolders!=null)for(int i=0;i<ballsHolders.Length;i++)if(ballsHolders[i]!=null)ballsHolders[i].SetActive(i<s.valentinesBalls);CheckSkins();CheckWins(); }
    private void CheckWins() { int progress=Mathf.Max(0,RecoveredSaveRuntime.Saves.valentinesWins%3);var list=winsProgressPoints as System.Collections.IList;if(list!=null)for(int i=0;i<list.Count;i++){var image=list[i] as UnityEngine.UI.Image;if(image!=null)image.color=i<progress?completeWinColor:noncompleteColor;var go=list[i] as GameObject;if(go!=null)RecoveredConcreteRuntime.SetRendererColor(go,i<progress?completeWinColor:noncompleteColor);}if(glowBallForWins!=null)glowBallForWins.SetActive(RecoveredSaveRuntime.Saves.valentinesWins>=3); }
    private void CheckAnimCircles() { var list=ballsAnimators as System.Collections.IList;if(list==null)return;for(int i=0;i<list.Count;i++){var a=list[i] as Animator;if(a!=null)RecoveredConcreteRuntime.SetAnimatorBool(a,"Active",i<RecoveredSaveRuntime.Saves.valentinesBalls);} }
    public void SetBall(int id) { if(ballsHolders==null)return;for(int i=0;i<ballsHolders.Length;i++)if(ballsHolders[i]!=null)ballsHolders[i].SetActive(i==id); }
    public void GetBallForTime() { long now=RecoveredSaveRuntime.UnixSeconds();if(now<RecoveredSaveRuntime.Saves.valentinesTimeFreeBall)return;GetBalls(1);RecoveredSaveRuntime.Saves.valentinesTimeFreeBall=now+FreeBallSeconds;RecoveredSaveRuntime.Save(); }
    public void GetBallForTime2() { long now=RecoveredSaveRuntime.UnixSeconds();if(now<RecoveredSaveRuntime.Saves.valentinesTimeFreeBall)return;GetBalls(2);RecoveredSaveRuntime.Saves.valentinesTimeFreeBall=now+FreeBallSeconds;RecoveredSaveRuntime.Save(); }
    public void GetBallForWins() { if(RecoveredSaveRuntime.Saves.valentinesWins<3)return;RecoveredSaveRuntime.Saves.valentinesWins-=3;GetBalls(1);RecoveredSaveRuntime.Save(); }
    public void CloseRewardScreen() { if(getBallsCanvas!=null)getBallsCanvas.SetActive(false);if(ballRewardCanvas!=null)ballRewardCanvas.SetActive(false); }
    public void GetBalls(int count) { if(count<=0)return;RecoveredSaveRuntime.Saves.valentinesBalls+=count;RecoveredSaveRuntime.Save();CanvasBallGet(count);UpdateData(); }
    public void CanvasBallGet(int count) { if(getBallsCanvas!=null)getBallsCanvas.SetActive(true);if(getBallsNumText!=null)getBallsNumText.text="+"+Mathf.Max(0,count);if(getBallsBall1!=null)getBallsBall1.SetActive(count==1);if(getBallsBall2!=null)getBallsBall2.SetActive(count==2);if(getBallsBall5!=null)getBallsBall5.SetActive(count>=5); }
    private void CheckSkins() { var s=RecoveredSaveRuntime.Saves;int n=Mathf.Min(s.valentinesClaimedBalls.Length,Mathf.Max(freeRewards!=null?freeRewards.Length:0,payableRewards!=null?payableRewards.Length:0));for(int i=0;i<n;i++){bool claimed=s.valentinesClaimedBalls[i];int cost=i+1;bool can=s.valentinesBalls>=cost&&!claimed;if(butClaim!=null&&i<butClaim.Length&&butClaim[i]!=null)butClaim[i].SetActive(can);if(butRemainsBalls!=null&&i<butRemainsBalls.Length&&butRemainsBalls[i]!=null)butRemainsBalls[i].SetActive(!claimed&&!can);if(butLock!=null&&i<butLock.Length&&butLock[i]!=null)butLock[i].SetActive(!claimed&&!can);if(butClaimed!=null&&i<butClaimed.Length&&butClaimed[i]!=null)butClaimed[i].SetActive(claimed);}bool any=false;for(int i=0;i<n;i++)if(!s.valentinesClaimedBalls[i]&&s.valentinesBalls>=i+1){any=true;break;}if(notificatorHor!=null)notificatorHor.SetActive(any);if(notificatorVert!=null)notificatorVert.SetActive(any); }
    public void GetSkin(int id) { var s=RecoveredSaveRuntime.Saves;if(id<0||id>=s.valentinesClaimedBalls.Length||s.valentinesClaimedBalls[id])return;int cost=id+1;if(s.valentinesBalls<cost)return;s.valentinesBalls-=cost;s.valentinesClaimedBalls[id]=true;s.skinKey+=1;s.countSkins++;RecoveredSaveRuntime.Save();if(ballRewardCanvas!=null)ballRewardCanvas.SetActive(true);if(freeRewards!=null&&id<freeRewards.Length&&freeRewards[id]!=null)freeRewards[id].SetActive(true);UpdateData(); }

}
