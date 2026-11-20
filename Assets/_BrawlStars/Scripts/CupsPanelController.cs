// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/CupsPanelController.cs
// Metadata type index: 7004, token: 0x020000F3

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class CupsPanelController : global::UnityEngine.MonoBehaviour
{
    public CupsPanelController Instance; // field token 0x040007E7
    public CupsStepController prefabStep; // field token 0x040007E8
    public UnityEngine.Transform stepHolder; // field token 0x040007E9
    public int withStep; // field token 0x040007EA
    public Treshold[] thresholdMap; // field token 0x040007EB // TypeTree recovered: Treshold
    public Reward[] repeatRewardPart; // field token 0x040007EC // TypeTree recovered: Reward
    public League[] leagues; // field token 0x040007ED // TypeTree recovered: League
    public object rewardList; // field token 0x040007EE
    public CupsStepController[] steps; // field token 0x040007EF // TypeTree recovered: vector
    public ProgressOneStep[] overwriteRewards; // field token 0x040007F0 // TypeTree recovered: ProgressOneStep

    private void Awake() {

        Instance=this;RecoveredSaveRuntime.Initialize();CreateRewardList();

    }
    private void Start() {
        UpdateData();
    }
    private void CreateRewardList() {
        runtimeRewardList.Clear();
        if(thresholdMap!=null&&repeatRewardPart!=null&&repeatRewardPart.Length>0)
        {
         int rewardIndex=0;
         for(int r=0;r<thresholdMap.Length;r++)
         {
           int step=Mathf.Max(1,thresholdMap[r].step);
           int start=Mathf.Max(0,thresholdMap[r].startNumCups);
           int finish=Mathf.Max(start,thresholdMap[r].finishNumCups);
           for(int t=start;t<finish;t+=step)
           {
             if(t==0)continue;
             var rw=repeatRewardPart[rewardIndex%repeatRewardPart.Length];
             runtimeRewardList.Add(new ProgressOneStep{treshold=t,reward=rw}); rewardIndex++;
           }
         }
        }
        if(overwriteRewards!=null)for(int i=0;i<overwriteRewards.Length;i++)
        {
         int t=overwriteRewards[i].treshold;if(t<0)continue;bool found=false;
         for(int j=0;j<runtimeRewardList.Count;j++)if(runtimeRewardList[j].treshold==t){runtimeRewardList[j]=overwriteRewards[i];found=true;break;}
         if(!found)runtimeRewardList.Add(overwriteRewards[i]);
        }
        runtimeRewardList.Sort((a,b)=>a.treshold.CompareTo(b.treshold));
        var s=RecoveredSaveRuntime.Saves;
        if(s.gettedCupRewards==null||s.gettedCupRewards.Length<runtimeRewardList.Count){var next=new bool[runtimeRewardList.Count];if(s.gettedCupRewards!=null)Array.Copy(s.gettedCupRewards,next,s.gettedCupRewards.Length);s.gettedCupRewards=next;}
    }
    public void UpdateData() {
        if(runtimeRewardList.Count==0)CreateRewardList();
        if(stepHolder!=null&&prefabStep!=null&&(steps==null||steps.Length!=runtimeRewardList.Count))
        {
         if(steps!=null)for(int i=0;i<steps.Length;i++)if(steps[i]!=null)Destroy(steps[i].gameObject);
         steps=new CupsStepController[runtimeRewardList.Count];int prev=0;
         for(int i=0;i<runtimeRewardList.Count;i++){steps[i]=Instantiate(prefabStep,stepHolder);steps[i].Active(i,prev,runtimeRewardList[i].treshold,runtimeRewardList[i].reward.typeReward,runtimeRewardList[i].reward.countReward);prev=runtimeRewardList[i].treshold;}
        }
        if(steps!=null)for(int i=0;i<steps.Length;i++)if(steps[i]!=null)steps[i].gameObject.SetActive(true);
    }
    public int GetCurrentStage() {
        if(runtimeRewardList.Count==0)CreateRewardList();int cups=RecoveredSaveRuntime.Saves.cups;int stage=-1;for(int i=0;i<runtimeRewardList.Count;i++){if(cups>=runtimeRewardList[i].treshold)stage=i;else break;}return stage;
    }
    public float GetProgress() {
        if(runtimeRewardList.Count==0)CreateRewardList();int cups=RecoveredSaveRuntime.Saves.cups;int stage=GetCurrentStage();int prev=stage>=0?runtimeRewardList[stage].treshold:0;int next=stage+1<runtimeRewardList.Count?runtimeRewardList[stage+1].treshold:prev+1;return Mathf.Clamp01((cups-prev)/(float)Mathf.Max(1,next-prev));
    }
    public object GetReward() {
        if(runtimeRewardList.Count==0)CreateRewardList();int stage=Mathf.Clamp(GetCurrentStage()+1,0,Mathf.Max(0,runtimeRewardList.Count-1));return runtimeRewardList.Count>0?(object)runtimeRewardList[stage]:null;
    }
    public global::UnityEngine.Sprite GetLeague() {
        if(leagues==null||leagues.Length==0)return null;int cups=RecoveredSaveRuntime.Saves.cups;Sprite result=leagues[0].leagueSprite;for(int i=0;i<leagues.Length;i++)if(cups>=leagues[i].stage)result=leagues[i].leagueSprite;return result;
    }


    [System.Serializable]
    public struct Treshold
    {
        public int startNumCups;
        public int finishNumCups;
        public int step;
    }

    [System.Serializable]
    public struct League
    {
        public UnityEngine.Sprite leagueSprite;
        public int stage;
    }

    [System.Serializable]
    public struct Reward
    {
        public BoxController.TypeReward typeReward;
        public int countReward;
    }

    [System.Serializable]
    public struct ProgressOneStep
    {
        public int treshold;
        public CupsPanelController.Reward reward;
    }
    private readonly List<ProgressOneStep> runtimeRewardList = new List<ProgressOneStep>();

}
