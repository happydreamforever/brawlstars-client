// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/CandyEventStepController.cs
// Metadata type index: 6996, token: 0x020000EF

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class CandyEventStepController : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject visual; // field token 0x040007C0
    public TMPro.TextMeshProUGUI treshold; // field token 0x040007C1
    public UnityEngine.Transform bubble; // field token 0x040007C2
    public TMPro.TextMeshProUGUI numLevel; // field token 0x040007C3
    public UnityEngine.RectTransform progressTransform; // field token 0x040007C4
    public int maxLenghtProgress; // field token 0x040007C5
    public UnityEngine.GameObject[] canGet; // field token 0x040007C6
    public bool isCanGet; // field token 0x040007C7
    public UnityEngine.GameObject getted; // field token 0x040007C8
    public Reward[] rewards; // field token 0x040007C9 // TypeTree recovered: Reward
    public UnityEngine.GameObject firstBubble; // field token 0x040007CA
    public UnityEngine.GameObject shellyImage; // field token 0x040007CB
    public UnityEngine.GameObject coltImage; // field token 0x040007CC
    public UnityEngine.GameObject primoImage; // field token 0x040007CD
    public UnityEngine.GameObject dynamikeImage; // field token 0x040007CE
    public UnityEngine.GameObject darrylImage; // field token 0x040007CF
    public BoxController.TypeReward typeReward; // field token 0x040007D0
    public int countRewards; // field token 0x040007D1
    public int id; // field token 0x040007D2

    private void FixedUpdate() { if(CandyEventController.FindAnyObjectByType<CandyEventController>()==null)return; var s=RecoveredSaveRuntime.Saves; isCanGet=s.eventStars>=id && s.gettedEventStars!=null&&id>=0&&id<s.gettedEventStars.Length&&!s.gettedEventStars[id]; if(canGet!=null)for(int i=0;i<canGet.Length;i++)if(canGet[i]!=null)canGet[i].SetActive(isCanGet); }
    public void Active(int id, int lastTreshold, int treshold, BoxController.TypeReward typeReward, int countReward) { this.id=id;this.typeReward=typeReward;this.countRewards=countReward;if(this.treshold!=null)this.treshold.text=treshold.ToString();if(numLevel!=null)numLevel.text=(id+1).ToString();if(visual!=null)visual.SetActive(true);if(rewards!=null)for(int i=0;i<rewards.Length;i++){bool active=rewards[i].type==typeReward;if(rewards[i].reward!=null)rewards[i].reward.SetActive(active);if(active&&rewards[i].countReward!=null)rewards[i].countReward.text=countReward.ToString();}}
    public void GetReward() { RecoveredSaveRuntime.Initialize();var s=RecoveredSaveRuntime.Saves;if(s.gettedEventStars==null||id<0||id>=s.gettedEventStars.Length||s.gettedEventStars[id]||s.eventStars<id)return;s.gettedEventStars[id]=true;RecoveredRewardRuntime.Grant(typeReward,countRewards);RecoveredSaveRuntime.Save();if(getted!=null)getted.SetActive(true);isCanGet=false; }


    [System.Serializable]
    public struct Reward
    {
        public BoxController.TypeReward type;
        public UnityEngine.GameObject reward;
        public TMPro.TextMeshProUGUI countReward;
    }
}
