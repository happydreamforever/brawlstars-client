// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/BrawlersHolderPanel.cs
// Metadata type index: 6992, token: 0x020000EC

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BrawlersHolderPanel : global::UnityEngine.MonoBehaviour
{
    public BrawlersHolderPanel instance; // field token 0x040007AD
    public UnityEngine.GameObject brawlerPanel; // field token 0x040007AE
    public UnityEngine.GameObject openedBrawler; // field token 0x040007AF
    public UnityEngine.GameObject maiMenu; // field token 0x040007B0
    public TMPro.TextMeshProUGUI[] numUnlockBrawlersText; // field token 0x040007B1 // TypeTree recovered: vector
    public TMPro.TextMeshProUGUI[] numAllBrawlersText; // field token 0x040007B2 // TypeTree recovered: vector
    public UnityEngine.Transform brawlersPanelsHolder; // field token 0x040007B3
    public UnityEngine.GameObject ruTitle; // field token 0x040007B4
    public UnityEngine.GameObject enTitle; // field token 0x040007B5
    public object brawlerPanelUIs; // field token 0x040007B6
    public RewardCardHolder skinPrefab; // field token 0x040007B7
    public UnityEngine.Transform contentScroll; // field token 0x040007B8
    public TMPro.TextMeshProUGUI horSkinCounter; // field token 0x040007B9
    public TMPro.TextMeshProUGUI vertSkinCounter; // field token 0x040007BA

    private void Awake() {

        instance=this;RecoveredSaveRuntime.Initialize();

    }
    private void Start() {
        UpdateData();
    }
    private void OnEnable() {
        UpdateData();
    }
    public void UpdateData() {
        var panels=brawlersPanelsHolder!=null?brawlersPanelsHolder.GetComponentsInChildren<BrawlerPanelUI>(true):GetComponentsInChildren<BrawlerPanelUI>(true);
        var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.brawlersConfig:RecoveredBundleRuntime.LoadFirstAsset<BrawlersConfig>();
        int total=cfg!=null&&cfg.brawlers!=null?cfg.brawlers.Length:panels.Length;
        int opened=0;
        for(int i=0;i<panels.Length;i++)
        {
            bool real=i<total;
            if(panels[i].gameObject.activeSelf!=real)panels[i].gameObject.SetActive(real);
            if(!real)continue;
            if(cfg!=null&&cfg.brawlers!=null)panels[i].characterType=cfg.brawlers[i].brawler;
            panels[i].UpdateData();
            if(panels[i].hasBrawler)opened++;
        }
        if(numUnlockBrawlersText!=null)for(int i=0;i<numUnlockBrawlersText.Length;i++)if(numUnlockBrawlersText[i]!=null)numUnlockBrawlersText[i].text=opened.ToString();
        if(numAllBrawlersText!=null)for(int i=0;i<numAllBrawlersText.Length;i++)if(numAllBrawlersText[i]!=null)numAllBrawlersText[i].text=total.ToString();
        string lang=RecoveredSaveRuntime.Saves.savedLanguage;if(ruTitle!=null)ruTitle.SetActive(lang=="ru");if(enTitle!=null)enTitle.SetActive(lang!="ru");UpdateSkinCounter();
    }
    public void UpdateSkinCounter() {
        int n=RecoveredSaveRuntime.Saves.countSkins;if(horSkinCounter!=null)horSkinCounter.text=n.ToString();if(vertSkinCounter!=null)vertSkinCounter.text=n.ToString();
    }
    public void UpdateSkinPanelData() {
        UpdateSkinCounter();
    }
    public void Click() {
        bool show=brawlerPanel==null||!brawlerPanel.activeSelf;if(brawlerPanel!=null)brawlerPanel.SetActive(show);if(maiMenu!=null)maiMenu.SetActive(!show);if(show)UpdateData();
    }

}
