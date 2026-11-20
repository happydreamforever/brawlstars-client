// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/PassPanelHolder.cs
// Metadata type index: 7039, token: 0x02000119

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PassPanelHolder : global::UnityEngine.MonoBehaviour
{
    public PassPanelHolder Instacne; // field token 0x04000919
    public BrawlPassConfig config; // field token 0x0400091A
    public TMPro.TextMeshProUGUI progressText; // field token 0x0400091B
    public UnityEngine.RectTransform filled; // field token 0x0400091C
    public TMPro.TextMeshProUGUI timerText; // field token 0x0400091D
    public TMPro.TextMeshProUGUI timerTextVert; // field token 0x0400091E
    public UnityEngine.GameObject buttonPass; // field token 0x0400091F
    public UnityEngine.GameObject buttonPassPlus; // field token 0x04000920
    public UnityEngine.RectTransform scroll; // field token 0x04000921
    public UnityEngine.RectTransform back; // field token 0x04000922
    public int step; // field token 0x04000923
    public PassStageController stagePrefab; // field token 0x04000924
    public PassStageController lastStagePrefab; // field token 0x04000925
    public UnityEngine.Transform stagesHolder; // field token 0x04000926
    public PassStage[] stages; // field token 0x04000927 // TypeTree recovered: PassStage
    public object passStages; // field token 0x04000928
    public UnityEngine.GameObject passOffer; // field token 0x04000929
    public UnityEngine.GameObject mainCanvas; // field token 0x0400092A
    public UnityEngine.GameObject notification; // field token 0x0400092B
    public UnityEngine.GameObject notification2; // field token 0x0400092C
    public TMPro.TextMeshProUGUI notification2Text; // field token 0x0400092D
    public UnityEngine.GameObject newSeason; // field token 0x0400092E
    public UnityEngine.GameObject levelGO; // field token 0x0400092F
    public UnityEngine.GameObject expGO; // field token 0x04000930
    public UnityEngine.RectTransform progress; // field token 0x04000931
    public int maxWidth; // field token 0x04000932
    public TMPro.TextMeshProUGUI progressTxt; // field token 0x04000933
    public TMPro.TextMeshProUGUI levelTxt; // field token 0x04000934
    public TMPro.TextMeshProUGUI levelTxt2; // field token 0x04000935
    public UnityEngine.GameObject[] premiumPassObjects; // field token 0x04000936
    public UnityEngine.GameObject[] premiumPlusPassObjects; // field token 0x04000937
    public global::UnityEngine.UI.ScrollRect vaultHolder; // field token 0x04000938
    public UnityEngine.RectTransform vaultHolderRect; // field token 0x04000939
    public UnityEngine.RectTransform vault; // field token 0x0400093A
    public UnityEngine.RectTransform targetHor; // field token 0x0400093B
    public UnityEngine.RectTransform targetVert; // field token 0x0400093C
    public UnityEngine.GameObject buttonVault; // field token 0x0400093D
    public UnityEngine.GameObject buttonRewards; // field token 0x0400093E
    public UnityEngine.GameObject vertVault; // field token 0x0400093F
    public UnityEngine.GameObject vertRewards; // field token 0x04000940
    public UnityEngine.GameObject horVault; // field token 0x04000941
    public UnityEngine.GameObject horRewards; // field token 0x04000942
    public UnityEngine.RectTransform rewardsTop; // field token 0x04000943
    public UnityEngine.RectTransform vaultVertTop; // field token 0x04000944
    public UnityEngine.RectTransform vaultHorTop; // field token 0x04000945
    public global::UnityEngine.Color deactiveTextColor; // field token 0x04000946
    public global::UnityEngine.Color activeTextColor; // field token 0x04000947
    public float sizeDeactive; // field token 0x04000948
    public float sizeActive; // field token 0x04000949
    public TMPro.TextMeshProUGUI vaultText; // field token 0x0400094A
    public TMPro.TextMeshProUGUI rewardsText; // field token 0x0400094B
    public UnityEngine.Animator[] skins; // field token 0x0400094C // TypeTree recovered: vector
    public KeyOffer prefabOffer; // field token 0x0400094D
    public UnityEngine.Transform content; // field token 0x0400094E
    public object skinsForKeys; // field token 0x0400094F
    public object brawlersForKeys; // field token 0x04000950
    public UnityEngine.GameObject[] resKeyOffer; // field token 0x04000951
    public KeyOffer brawlersKeyOffer; // field token 0x04000952
    public KeyOffer skinsKeyOffer; // field token 0x04000953
    public UnityEngine.UI.Image resourceGlow; // field token 0x04000954
    public UnityEngine.UI.Image brawlersGlow; // field token 0x04000955
    public UnityEngine.UI.Image skinsGlow; // field token 0x04000956
    public UnityEngine.GameObject randomRewardProgress; // field token 0x04000957
    public UnityEngine.GameObject enableRandomReards; // field token 0x04000958
    public TMPro.TextMeshProUGUI numRandomRewards; // field token 0x04000959
    public global::UnityEngine.UI.Button randomRewardButton; // field token 0x0400095A
    public UnityEngine.GameObject[] randomRewardsPairs; // field token 0x0400095B
    public PassStageController prefabUnclaimedReward; // field token 0x0400095C
    public UnityEngine.Transform contentUnclaimedRewardsHolder; // field token 0x0400095D
    public UnityEngine.GameObject unclaimedRewardsPanel; // field token 0x0400095E
    public BrawlersConfig.Brawler brawler1Pass; // field token 0x0400095F
    public BrawlersConfig.BrawlerStruct brawlerStruct1Pass; // field token 0x04000960
    public int skin1Pass; // field token 0x04000961
    public BrawlersConfig.Brawler brawler2Pass; // field token 0x04000962
    public BrawlersConfig.BrawlerStruct brawlerStruct2Pass; // field token 0x04000963
    public int skin2Pass; // field token 0x04000964
    public BrawlersConfig.Brawler brawler1Pass2; // field token 0x04000965
    public BrawlersConfig.BrawlerStruct brawlerStruct1Pass2; // field token 0x04000966
    public int skin1Pass2; // field token 0x04000967
    public BrawlersConfig.Brawler brawler2Pass2; // field token 0x04000968
    public BrawlersConfig.BrawlerStruct brawlerStruct2Pass2; // field token 0x04000969
    public int skin2Pass2; // field token 0x0400096A
    public float timeChange; // field token 0x0400096B
    public int resStep; // field token 0x0400096C
    public int brawlerStep; // field token 0x0400096D
    public int skinStep; // field token 0x0400096E
    public bool addedUnclaimedRewards; // field token 0x0400096F

    private readonly List<PassStageController> runtimeStages = new List<PassStageController>();
    private void Awake() { Instacne=this; RecoveredSaveRuntime.Initialize(); }
    private void Start() { HydrateSharedPassData(); Visualizate(); SoftUpdateData(); }

    private void HydrateSharedPassData()
    {
        if (config == null) config = RecoveredBundleRuntime.LoadFirstAsset<BrawlPassConfig>();
        if (stagePrefab == null)
            stagePrefab = RecoveredBundleRuntime.LoadPrefabComponent<PassStageController>("PassRewardsStage");
        if (lastStagePrefab == null)
            lastStagePrefab = RecoveredBundleRuntime.LoadPrefabComponent<PassStageController>("PassRewardsStageLast Variant");
        if (stages != null && stages.Length > 0 && config != null && stagePrefab != null) return;
        var holders = Resources.FindObjectsOfTypeAll<PassPanelHolder>();
        for (int i = 0; i < holders.Length; i++)
        {
            var source = holders[i];
            if (source == null || ReferenceEquals(source, this)) continue;
            if (config == null && source.config != null) config = source.config;
            if ((stages == null || stages.Length == 0) && source.stages != null && source.stages.Length > 0)
                stages = source.stages;
            if (config != null && stages != null && stages.Length > 0) break;
        }
    }
    public void SoftUpdateData()
    {
        var s=RecoveredSaveRuntime.Saves; if(levelTxt!=null)levelTxt.text=s.brawlPassCurrentLevel.ToString(); if(levelTxt2!=null)levelTxt2.text=s.brawlPassCurrentLevel.ToString();
        int need=GetNeedExp(s.brawlPassCurrentLevel); if(progressTxt!=null)progressTxt.text=s.brawlPassCurrentExperiencePoints+"/"+need; if(progress!=null){var z=progress.sizeDelta;z.x=need<=0?maxWidth:Mathf.Clamp01((float)s.brawlPassCurrentExperiencePoints/need)*maxWidth;progress.sizeDelta=z;} SetNotification(); UpdateButtonVisual();
    }
    public void MinusRandomReward() { var s=RecoveredSaveRuntime.Saves; s.gettedRandomRewards=Mathf.Max(0,s.gettedRandomRewards-1);RecoveredSaveRuntime.Save();SetRandomRewards(); }
    public void ClearScreen() { for(int i=0;i<runtimeStages.Count;i++)if(runtimeStages[i]!=null)Destroy(runtimeStages[i].gameObject);runtimeStages.Clear(); }
    public void Visualizate()
    {
        HydrateSharedPassData();
        if(stagesHolder==null||stages==null||stagePrefab==null)return;
        bool complete=runtimeStages.Count==stages.Length;
        for(int i=0;complete&&i<runtimeStages.Count;i++)complete=runtimeStages[i]!=null;
        if(complete){for(int i=0;i<runtimeStages.Count;i++){runtimeStages[i].config=config;runtimeStages[i].Visualizate(i+1);}SoftUpdateData();return;}
        ClearScreen(); for(int i=0;i<stages.Length;i++){var prefab=(i==stages.Length-1&&lastStagePrefab!=null)?lastStagePrefab:stagePrefab;var x=Instantiate(prefab,stagesHolder);x.id=i;x.config=config;x.gameObject.SetActive(true);x.Visualizate(i+1);runtimeStages.Add(x);} SoftUpdateData();
    }
    public void SetNotification() { var s=RecoveredSaveRuntime.Saves; bool any=false;for(int i=0;i<Math.Min(stages==null?0:stages.Length,s.brawlPassCurrentLevel);i++){if(i<s.gettedRegularRewards.Length&&!s.gettedRegularRewards[i]){any=true;break;}if(s.hasPremium&&i<s.gettedPremiumRewards.Length&&!s.gettedPremiumRewards[i]){any=true;break;}}if(notification!=null)notification.SetActive(any);if(notification2!=null)notification2.SetActive(any); }
    public void GetPremium() { RecoveredSaveRuntime.Saves.hasPremium=true;RecoveredSaveRuntime.Save();UpdateButtonVisual();SoftUpdateData(); }
    public void GetPremiumPlus() { RecoveredSaveRuntime.Saves.hasPremium=true;RecoveredSaveRuntime.Saves.hasPremiumPlus=true;RecoveredSaveRuntime.Save();UpdateButtonVisual();SoftUpdateData(); }
    public void GetPremiumUpgrade() { GetPremiumPlus(); }
    public void TryCloseOffer() { if(passOffer!=null)passOffer.SetActive(false); if(mainCanvas!=null)mainCanvas.SetActive(true); }
    public void UpdateButtonVisual() { var s=RecoveredSaveRuntime.Saves;if(buttonPass!=null)buttonPass.SetActive(!s.hasPremium);if(buttonPassPlus!=null)buttonPassPlus.SetActive(!s.hasPremiumPlus);if(premiumPassObjects!=null)foreach(var x in premiumPassObjects)if(x!=null)x.SetActive(s.hasPremium);if(premiumPlusPassObjects!=null)foreach(var x in premiumPlusPassObjects)if(x!=null)x.SetActive(s.hasPremiumPlus); }
    public void AddExp(int count)
    {
        var s=RecoveredSaveRuntime.Saves;s.brawlPassCurrentExperiencePoints+=Mathf.Max(0,count);int safety=256;while(safety-->0){int need=GetNeedExp(s.brawlPassCurrentLevel);if(need<=0||s.brawlPassCurrentExperiencePoints<need)break;s.brawlPassCurrentExperiencePoints-=need;s.brawlPassCurrentLevel++;}RecoveredSaveRuntime.Save();SoftUpdateData();
    }
    private int GetNeedExp(int level) { var a=(config!=null?config.brawlPassRequiredExp:null);if(a==null||a.Length==0)a=RecoveredEconomyCatalog.BrawlPassRequiredExp;return a[Mathf.Clamp(level,0,a.Length-1)]; }
    private void FixedUpdate() { if(timerText!=null||timerTextVert!=null){long left=Math.Max(0,RecoveredSaveRuntime.Saves.currentSeasonEverForBP-RecoveredSaveRuntime.UnixSeconds());string t=GetTimerText(left);if(timerText!=null)timerText.text=t;if(timerTextVert!=null)timerTextVert.text=t;} }
    public static string GetTimerText(long value) { if(value<0)value=0;var ts=TimeSpan.FromSeconds(value);if(ts.TotalDays>=1)return ((int)ts.TotalDays)+"d "+ts.Hours+"h";return ((int)ts.TotalHours).ToString("00")+":"+ts.Minutes.ToString("00")+":"+ts.Seconds.ToString("00"); }
    public void EndDragVault() { if(vaultHolderRect!=null){var target=(vaultHolderRect.anchoredPosition.x<0?targetHor:targetVert);if(target!=null)vaultHolderRect.anchoredPosition=target.anchoredPosition;} }
    public void DragVault() { if(vaultHolderRect==null)return;float min=targetHor!=null?targetHor.anchoredPosition.x:vaultHolderRect.anchoredPosition.x;float max=targetVert!=null?targetVert.anchoredPosition.x:vaultHolderRect.anchoredPosition.x;if(min>max){float t=min;min=max;max=t;}vaultHolderRect.anchoredPosition=new Vector2(Mathf.Clamp(vaultHolderRect.anchoredPosition.x,min,max),vaultHolderRect.anchoredPosition.y); }
    public void ActiveVault() { if(buttonVault!=null)buttonVault.SetActive(false);if(buttonRewards!=null)buttonRewards.SetActive(true);if(vertVault!=null)vertVault.SetActive(true);if(horVault!=null)horVault.SetActive(true); }
    public void DeactiveVault() { if(buttonVault!=null)buttonVault.SetActive(true);if(buttonRewards!=null)buttonRewards.SetActive(false);if(vertVault!=null)vertVault.SetActive(false);if(horVault!=null)horVault.SetActive(false); }
    private void CalculateBrawlersForKeys() { UpdateBrawlersForKeys(); }
    public void UpdateBrawlersForKeys() { if(brawlersKeyOffer!=null)brawlersKeyOffer.gameObject.SetActive(RecoveredSaveRuntime.Saves.brawlerKey>0); }
    private static void EnsureOpenedSkinsInitialized() { RecoveredSaveRuntime.Initialize(); RecoveredSaveRuntime.EnsureShape(RecoveredSaveRuntime.Saves); }
    private void CalculateSkinsForKeys() { UpdateSkinsForKeys(); }
    public void UpdateSkinsForKeys() { if(skinsKeyOffer!=null)skinsKeyOffer.gameObject.SetActive(RecoveredSaveRuntime.Saves.skinKey>0); }
    private void ResourceKeyOfferNextStep() { resStep++; }
    private void BrawlerKeyOfferNextStep() { brawlerStep++; }
    private void SkinKeyOfferNextStep() { skinStep++; }
    public void SetRandomRewards() { if(numRandomRewards!=null)numRandomRewards.text=RecoveredSaveRuntime.Saves.gettedRandomRewards.ToString();if(randomRewardButton!=null)randomRewardButton.interactable=RecoveredSaveRuntime.Saves.gettedRandomRewards>0; }
    private void CalculateUnclaimedRewards() { SetUnclaimedRewards(); }
    private void SetUnclaimedRewards() { if(unclaimedRewardsPanel!=null)unclaimedRewardsPanel.SetActive(RecoveredSaveRuntime.Saves.unclaimedRewardsType!=null&&RecoveredSaveRuntime.Saves.unclaimedRewardsType.Length>0); }
    public void CloseUnclaimedRewards() { if(unclaimedRewardsPanel!=null)unclaimedRewardsPanel.SetActive(false); }

    [System.Serializable]
    public struct PassStage
    {
        public BoxController.TypeReward premiumReward;
        public int countPremiumReward;
        public BoxController.TypeReward regularReward;
        public int countRegularReward;
        public BoxController.TypeReward premiumPlusReward;
        public int countPremiumPlusReward;
    }
}
