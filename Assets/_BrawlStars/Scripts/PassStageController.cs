// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/PassStageController.cs
// Metadata type index: 7041, token: 0x0200011C

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PassStageController : global::UnityEngine.MonoBehaviour
{
    public BrawlPassConfig config; // field token 0x04000979
    public UnityEngine.GameObject visual; // field token 0x0400097A
    public TMPro.TextMeshProUGUI numberText; // field token 0x0400097B
    public UnityEngine.GameObject regularEnable; // field token 0x0400097C
    public UnityEngine.GameObject regularDisable; // field token 0x0400097D
    public UnityEngine.GameObject regularHas; // field token 0x0400097E
    public UnityEngine.GameObject premiumEnable; // field token 0x0400097F
    public UnityEngine.GameObject premiumDisable; // field token 0x04000980
    public UnityEngine.GameObject premiumLock; // field token 0x04000981
    public UnityEngine.GameObject premiumHas; // field token 0x04000982
    public UnityEngine.Animator premiumHolderAnimator; // field token 0x04000983
    public UnityEngine.GameObject premiumPlusEnable; // field token 0x04000984
    public UnityEngine.GameObject premiumPlusDisable; // field token 0x04000985
    public UnityEngine.GameObject premiumPlusLock; // field token 0x04000986
    public UnityEngine.GameObject premiumPlusHas; // field token 0x04000987
    public UnityEngine.Transform plusPassRewardCoolHolder; // field token 0x04000988
    public UnityEngine.Transform rewardCool; // field token 0x04000989
    public UnityEngine.GameObject backPlusClosed; // field token 0x0400098A
    public UnityEngine.GameObject backPlusEnable; // field token 0x0400098B
    public UnityEngine.GameObject backPremiumClosed; // field token 0x0400098C
    public UnityEngine.GameObject backPremiumEnable; // field token 0x0400098D
    public UnityEngine.GameObject progressbarProgress; // field token 0x0400098E
    public UnityEngine.GameObject pointProgress; // field token 0x0400098F
    public UnityEngine.GameObject buttonNextTreshold; // field token 0x04000990
    public RewardHolder[] regularRewardsVisualization; // field token 0x04000991 // TypeTree recovered: RewardHolder
    public RewardHolder[] premiumRewardsVisualization; // field token 0x04000992 // TypeTree recovered: RewardHolder
    public RewardHolder[] premiumPlusRewardsVisualization; // field token 0x04000993 // TypeTree recovered: RewardHolder
    public object premiumPlusReward; // field token 0x04000994
    public int countPremiumPlusReward; // field token 0x04000995
    public object premiumReward; // field token 0x04000996
    public int countPremiumReward; // field token 0x04000997
    public object regularReward; // field token 0x04000998
    public int countRegularReward; // field token 0x04000999
    public int id; // field token 0x0400099A
    public BoxController.TypeReward typeUnclaimedReward; // field token 0x0400099B
    public int countUnclaimedReward; // field token 0x0400099C

    private void FixedUpdate() { SoftUpdateData(); }
    public void Visualizate(int number) { id=Mathf.Max(0,number-1);if(numberText!=null)numberText.text=number.ToString();var p=GetComponentInParent<PassPanelHolder>();if(p==null)p=UnityEngine.Object.FindFirstObjectByType<PassPanelHolder>();if(p!=null&&p.stages!=null&&id<p.stages.Length){var s=p.stages[id];premiumReward=s.premiumReward;countPremiumReward=s.countPremiumReward;regularReward=s.regularReward;countRegularReward=s.countRegularReward;premiumPlusReward=s.premiumPlusReward;countPremiumPlusReward=s.countPremiumPlusReward;}SetRewardVisuals(regularRewardsVisualization,ToReward(regularReward),countRegularReward);SetRewardVisuals(premiumRewardsVisualization,ToReward(premiumReward),countPremiumReward);SetRewardVisuals(premiumPlusRewardsVisualization,ToReward(premiumPlusReward),countPremiumPlusReward);SoftUpdateData(); }
    private static BoxController.TypeReward ToReward(object o) { try{return (BoxController.TypeReward)Convert.ToInt32(o);}catch{return BoxController.TypeReward.Coins;} }
    private static void SetRewardVisuals(RewardHolder[] holders, BoxController.TypeReward reward, int count)
    {
        if (holders == null) return;
        for (int i = 0; i < holders.Length; i++)
        {
            bool selected = holders[i].reward == reward;
            if (holders[i].visual != null) holders[i].visual.SetActive(selected);
            if (holders[i].count != null)
            {
                holders[i].count.gameObject.SetActive(selected);
                if (selected) holders[i].count.text = Mathf.Max(0, count).ToString();
            }
        }
    }
    public void GetRegularReward() { var s=RecoveredSaveRuntime.Saves;if(id<0||id>=s.gettedRegularRewards.Length||id>=s.brawlPassCurrentLevel||s.gettedRegularRewards[id])return;s.gettedRegularRewards[id]=true;RecoveredRewardRuntime.Grant(ToReward(regularReward),countRegularReward);RecoveredSaveRuntime.Save();SoftUpdateData(); }
    public void GetPremiumReward() { var s=RecoveredSaveRuntime.Saves;if(!s.hasPremium||id<0||id>=s.gettedPremiumRewards.Length||id>=s.brawlPassCurrentLevel||s.gettedPremiumRewards[id])return;s.gettedPremiumRewards[id]=true;RecoveredRewardRuntime.Grant(ToReward(premiumReward),countPremiumReward);RecoveredSaveRuntime.Save();SoftUpdateData(); }
    public void GetPremiumPlusReward() { var s=RecoveredSaveRuntime.Saves;if(!s.hasPremiumPlus||id<0||id>=s.gettedPremiumPlusRewards.Length||id>=s.brawlPassCurrentLevel||s.gettedPremiumPlusRewards[id])return;s.gettedPremiumPlusRewards[id]=true;RecoveredRewardRuntime.Grant(ToReward(premiumPlusReward),countPremiumPlusReward);RecoveredSaveRuntime.Save();SoftUpdateData(); }
    public void SoftUpdateData() { var s=RecoveredSaveRuntime.Saves;bool unlocked=id<s.brawlPassCurrentLevel;Set(regularEnable,unlocked&&!s.gettedRegularRewards[Mathf.Clamp(id,0,s.gettedRegularRewards.Length-1)]);Set(regularDisable,!unlocked);Set(regularHas,unlocked&&s.gettedRegularRewards[Mathf.Clamp(id,0,s.gettedRegularRewards.Length-1)]);Set(premiumLock,!s.hasPremium);Set(premiumEnable,s.hasPremium&&unlocked&&!s.gettedPremiumRewards[Mathf.Clamp(id,0,s.gettedPremiumRewards.Length-1)]);Set(premiumHas,s.hasPremium&&s.gettedPremiumRewards[Mathf.Clamp(id,0,s.gettedPremiumRewards.Length-1)]);Set(premiumPlusLock,!s.hasPremiumPlus);Set(premiumPlusEnable,s.hasPremiumPlus&&unlocked&&!s.gettedPremiumPlusRewards[Mathf.Clamp(id,0,s.gettedPremiumPlusRewards.Length-1)]);Set(premiumPlusHas,s.hasPremiumPlus&&s.gettedPremiumPlusRewards[Mathf.Clamp(id,0,s.gettedPremiumPlusRewards.Length-1)]); }
    private static void Set(GameObject go,bool v){if(go!=null&&go.activeSelf!=v)go.SetActive(v);}
    private void PlayPremiumStateIfActive(string stateName) { if(premiumHolderAnimator!=null&&premiumHolderAnimator.isActiveAndEnabled)premiumHolderAnimator.Play(stateName); }
    public void NextTreshold() { var p=UnityEngine.Object.FindFirstObjectByType<PassPanelHolder>();if(p!=null)p.AddExp(Mathf.Max(1,p.config!=null&&p.config.brawlPassRequiredExp!=null?p.config.brawlPassRequiredExp[Mathf.Clamp(id,0,p.config.brawlPassRequiredExp.Length-1)]:1)); }
    public void SetUnclaimedReward(BoxController.TypeReward typeReward, int count) { typeUnclaimedReward=typeReward;countUnclaimedReward=count; }
    public void GetUnclaimedReward() { RecoveredRewardRuntime.Grant(typeUnclaimedReward,countUnclaimedReward); if(gameObject!=null)Destroy(gameObject); }

    [System.Serializable]
    public struct RewardHolder
    {
        public BoxController.TypeReward reward;
        public UnityEngine.GameObject visual;
        public TMPro.TextMeshProUGUI count;
    }
}
