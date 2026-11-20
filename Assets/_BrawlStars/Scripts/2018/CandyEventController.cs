// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/CandyEventController.cs
// Metadata type index: 6832, token: 0x02000049

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class CandyEventController : global::UnityEngine.MonoBehaviour
{
    public CandyEventController Instance; // field token 0x04000261
    public CandyEventStepController prefabStep; // field token 0x04000262
    public CandyEventStepController prefabLastStep; // field token 0x04000263
    public UnityEngine.Transform stepHolder; // field token 0x04000264
    public int withStep; // field token 0x04000265
    public object rewardList; // field token 0x04000266
    public ProgressOneStep[] rewards; // field token 0x04000267 // TypeTree recovered: ProgressOneStep
    public int numRewards; // field token 0x04000268
    public UnityEngine.GameObject screenGetCandies; // field token 0x04000269
    public UnityEngine.GameObject candy9Image; // field token 0x0400026A
    public UnityEngine.GameObject candy50Image; // field token 0x0400026B
    public UnityEngine.GameObject candy290Image; // field token 0x0400026C
    public UnityEngine.GameObject candy999Image; // field token 0x0400026D
    public TMPro.TextMeshProUGUI numText; // field token 0x0400026E
    public UnityEngine.GameObject ballRewardCanvas; // field token 0x0400026F
    public UnityEngine.GameObject[] freeRewards; // field token 0x04000270
    public UnityEngine.GameObject[] payableRewards; // field token 0x04000271
    public UnityEngine.GameObject notificationHor; // field token 0x04000272
    public UnityEngine.GameObject notificationVer; // field token 0x04000273
    public CandyEventStepController lastStep; // field token 0x04000274

    private readonly List<CandyEventStepController> runtimeSteps=new List<CandyEventStepController>();
    private void Awake() { Instance=this;RecoveredSaveRuntime.Initialize(); }
    private void Start() { CreateRewardList();UpdateData(); }
    private void CreateRewardList() { runtimeSteps.Clear();if(stepHolder!=null)RecoveredConcreteRuntime.DestroyChildren(stepHolder);if(rewards==null)return;int previous=0;for(int i=0;i<rewards.Length;i++){var prefab=(i==rewards.Length-1&&prefabLastStep!=null)?prefabLastStep:prefabStep;if(prefab==null||stepHolder==null)continue;var step=Instantiate(prefab,stepHolder);step.Active(i,previous,rewards[i].treshold,rewards[i].reward.typeReward,rewards[i].reward.countReward);runtimeSteps.Add(step);previous=rewards[i].treshold;}numRewards=rewards.Length;UpdateLastStep(); }
    public void UpdateData() { RecoveredSaveRuntime.Initialize();int stage=GetCurrentStage();float prog=GetProgress();if(numText!=null)numText.text=RecoveredSaveRuntime.Saves.eventStars.ToString();for(int i=0;i<runtimeSteps.Count;i++){var r=runtimeSteps[i];if(r==null)continue;r.isCanGet=i<=stage&&RecoveredSaveRuntime.Saves.gettedEventStars!=null&&i<RecoveredSaveRuntime.Saves.gettedEventStars.Length&&!RecoveredSaveRuntime.Saves.gettedEventStars[i];if(r.progressTransform!=null){float w=r.maxLenghtProgress*Mathf.Clamp01(i<stage?1f:i==stage?prog:0f);r.progressTransform.sizeDelta=new Vector2(w,r.progressTransform.sizeDelta.y);}if(r.getted!=null)r.getted.SetActive(RecoveredSaveRuntime.Saves.gettedEventStars!=null&&i<RecoveredSaveRuntime.Saves.gettedEventStars.Length&&RecoveredSaveRuntime.Saves.gettedEventStars[i]);}NotificationCheck(); }
    public int GetCurrentStage() { RecoveredSaveRuntime.Initialize();if(rewards==null||rewards.Length==0)return 0;int stars=RecoveredSaveRuntime.Saves.eventStars;int stage=0;for(int i=0;i<rewards.Length;i++){if(stars>=rewards[i].treshold)stage=i;else break;}return Mathf.Clamp(stage,0,rewards.Length-1); }
    public float GetProgress() { RecoveredSaveRuntime.Initialize();if(rewards==null||rewards.Length==0)return 0f;int stage=GetCurrentStage();int cur=RecoveredSaveRuntime.Saves.eventStars;int lo=stage>0?rewards[stage-1].treshold:0;int hi=rewards[stage].treshold;if(cur>=hi&&stage+1<rewards.Length){lo=hi;hi=rewards[stage+1].treshold;}return hi<=lo?1f:Mathf.InverseLerp(lo,hi,cur); }
    public object GetReward() { if(rewards==null||rewards.Length==0)return null;int i=GetCurrentStage();return rewards[Mathf.Clamp(i,0,rewards.Length-1)].reward; }
    private void OnEnable() { RecoveredSaveRuntime.Initialize();UpdateData(); }
    private void OnDisable() { if(screenGetCandies!=null)screenGetCandies.SetActive(false); }
    private void SuccessPurchased(string id) { int count=0;if(!string.IsNullOrEmpty(id)){if(id.IndexOf("999",StringComparison.OrdinalIgnoreCase)>=0)count=999;else if(id.IndexOf("290",StringComparison.OrdinalIgnoreCase)>=0)count=290;else if(id.IndexOf("50",StringComparison.OrdinalIgnoreCase)>=0)count=50;else if(id.IndexOf("9",StringComparison.OrdinalIgnoreCase)>=0)count=9;}if(count>0){RecoveredSaveRuntime.Saves.eventStars+=count;RecoveredSaveRuntime.Save();if(screenGetCandies!=null)screenGetCandies.SetActive(true);if(numText!=null)numText.text=count.ToString();}UpdateData(); }
    public void GetRandomReward() { RecoveredSaveRuntime.Initialize();if(rewards==null||rewards.Length==0)return;int index=Mathf.Abs(RecoveredSaveRuntime.Saves.randomRewardS)%rewards.Length;var reward=rewards[index].reward;RecoveredRewardRuntime.Grant(reward.typeReward,reward.countReward);RecoveredSaveRuntime.Saves.randomRewardS++;RecoveredSaveRuntime.Save();if(ballRewardCanvas!=null)ballRewardCanvas.SetActive(true);UpdateData(); }
    public void UpdateLastStep() { if(lastStep==null&&runtimeSteps.Count>0)lastStep=runtimeSteps[runtimeSteps.Count-1];if(lastStep!=null&&rewards!=null&&rewards.Length>0){int i=rewards.Length-1;lastStep.Active(i,i>0?rewards[i-1].treshold:0,rewards[i].treshold,rewards[i].reward.typeReward,rewards[i].reward.countReward);} }
    public void NotificationCheck() { RecoveredSaveRuntime.Initialize();bool can=false;if(rewards!=null)for(int i=0;i<rewards.Length&&i<RecoveredSaveRuntime.Saves.gettedEventStars.Length;i++)if(RecoveredSaveRuntime.Saves.eventStars>=rewards[i].treshold&&!RecoveredSaveRuntime.Saves.gettedEventStars[i]){can=true;break;}if(notificationHor!=null)notificationHor.SetActive(can);if(notificationVer!=null)notificationVer.SetActive(can); }


    [System.Serializable]
    public struct Treshold
    {
        public int startNumcandies;
        public int finishNumcandies;
        public int step;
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
        public CandyEventController.Reward reward;
    }
}
