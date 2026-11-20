// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/CupsStepController.cs
// Metadata type index: 7007, token: 0x020000F9

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class CupsStepController : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject visual; // field token 0x040007FB
    public UnityEngine.UI.Image league; // field token 0x040007FC
    public TMPro.TextMeshProUGUI treshold; // field token 0x040007FD
    public UnityEngine.Transform bubble; // field token 0x040007FE
    public TMPro.TextMeshProUGUI numLevel; // field token 0x040007FF
    public UnityEngine.RectTransform progressTransform; // field token 0x04000800
    public int maxLenghtProgress; // field token 0x04000801
    public UnityEngine.GameObject[] canGet; // field token 0x04000802
    public bool isCanGet; // field token 0x04000803
    public UnityEngine.GameObject getted; // field token 0x04000804
    public Reward[] rewards; // field token 0x04000805 // TypeTree recovered: Reward
    public BoxController.TypeReward typeReward; // field token 0x04000806
    public int countRewards; // field token 0x04000807
    public int id; // field token 0x04000808

    private void FixedUpdate() {

        var s=RecoveredSaveRuntime.Saves;bool claimed=s.gettedCupRewards!=null&&id>=0&&id<s.gettedCupRewards.Length&&s.gettedCupRewards[id];isCanGet=!claimed&&s.cups>=ParseThreshold();if(getted!=null)getted.SetActive(claimed);if(canGet!=null)for(int i=0;i<canGet.Length;i++)if(canGet[i]!=null)canGet[i].SetActive(isCanGet);

    }
    public void Active(int id, int lastTreshold, int treshold, BoxController.TypeReward typeReward, int countReward) {
        this.id=id;this.typeReward=typeReward;countRewards=countReward;if(this.treshold!=null)this.treshold.text=treshold.ToString();if(numLevel!=null)numLevel.text=(id+1).ToString();
        if(rewards!=null)for(int i=0;i<rewards.Length;i++){bool a=rewards[i].type==typeReward;if(rewards[i].reward!=null)rewards[i].reward.SetActive(a);if(a&&rewards[i].countReward!=null)rewards[i].countReward.text="x"+countReward;}
        float p=RecoveredSaveRuntime.Saves.cups<=lastTreshold?0f:Mathf.Clamp01((RecoveredSaveRuntime.Saves.cups-lastTreshold)/(float)Mathf.Max(1,treshold-lastTreshold));if(progressTransform!=null)progressTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,maxLenghtProgress*p);
    }
    public void GetReward() {
        var s=RecoveredSaveRuntime.Saves;if(s.gettedCupRewards==null||id<0||id>=s.gettedCupRewards.Length||s.gettedCupRewards[id]||s.cups<ParseThreshold())return;RecoveredRewardRuntime.Grant(typeReward,Mathf.Max(1,countRewards));s.gettedCupRewards[id]=true;RecoveredSaveRuntime.Save();
    }


    [System.Serializable]
    public struct Reward
    {
        public BoxController.TypeReward type;
        public UnityEngine.GameObject reward;
        public TMPro.TextMeshProUGUI countReward;
    }
    private int ParseThreshold(){int v=0;if(treshold!=null)int.TryParse(treshold.text,out v);return v;}

}
