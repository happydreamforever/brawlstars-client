// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/OpenBrawlerPanelUI.cs
// Metadata type index: 7035, token: 0x02000116

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class OpenBrawlerPanelUI : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject uiPanel; // field token 0x040008F1
    public UnityEngine.GameObject menuPanel; // field token 0x040008F2
    public TMPro.TextMeshProUGUI nameText; // field token 0x040008F3
    public TMPro.TextMeshProUGUI[] descriptionText; // field token 0x040008F4 // TypeTree recovered: vector
    public UnityEngine.GameObject[] types; // field token 0x040008F5
    public UnityEngine.GameObject[] rarities; // field token 0x040008F6
    public UnityEngine.GameObject[] ifActiveDisplay; // field token 0x040008F7
    public TMPro.TextMeshProUGUI powerLevel; // field token 0x040008F8
    public TMPro.TextMeshProUGUI offense; // field token 0x040008F9
    public TMPro.TextMeshProUGUI defense; // field token 0x040008FA
    public TMPro.TextMeshProUGUI distance; // field token 0x040008FB
    public TMPro.TextMeshProUGUI speed; // field token 0x040008FC
    public UnityEngine.RectTransform progress; // field token 0x040008FD
    public int progressWidthMax; // field token 0x040008FE
    public UnityEngine.GameObject canUpgrade; // field token 0x040008FF
    public TMPro.TextMeshProUGUI progressText; // field token 0x04000900
    public UnityEngine.GameObject disable; // field token 0x04000901
    public TMPro.TextMeshProUGUI priceText; // field token 0x04000902
    public int price; // field token 0x04000903
    public BrawlersConfig.BrawlerStruct brawlerStruct; // field token 0x04000904
    public BrawlersConfig.Brawler brawler; // field token 0x04000905
    public UnityEngine.Vector3 postionCharacterVert; // field token 0x04000906
    public UnityEngine.Vector3 postionCharacterHor; // field token 0x04000907
    public UnityEngine.Vector3 defPostionCharacter; // field token 0x04000908
    public int haveExp; // field token 0x04000909
    public int needExp; // field token 0x0400090A
    public bool active; // field token 0x0400090B
    public UnityEngine.GameObject deactiveWhenMaxLevel; // field token 0x0400090C
    public UnityEngine.GameObject loadingIcon; // field token 0x0400090D
    public OpenBrawlerPanelUI Instance; // field token 0x0400090E

    private void Awake() {

        Instance=this;RecoveredSaveRuntime.Initialize();

    }
    public void Active(BrawlersConfig.Brawler brawler, bool firstOpen, bool active) {
        this.brawler=brawler;this.active=active;var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.brawlersConfig:RecoveredBundleRuntime.LoadFirstAsset<BrawlersConfig>();if(cfg!=null)brawlerStruct=cfg.GetBrawler(brawler);SetLoadingIcon(true);var listPanel=FindPanel("UI Brawlers Panel");if(listPanel!=null)listPanel.SetActive(false);if(uiPanel!=null)uiPanel.SetActive(true);if(menuPanel!=null)menuPanel.SetActive(false);var podiums=UnityEngine.Object.FindObjectsByType<BrawlerPodium>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);if(podiums.Length>0&&podiums[0]!=null){podiums[0].gameObject.SetActive(true);podiums[0].SetBrawler(brawler);}var skinPanels=GetComponentsInChildren<SkinsPanelController>(true);for(int i=0;i<skinPanels.Length;i++)if(skinPanels[i]!=null)skinPanels[i].brawlerStruct=brawlerStruct;UpdatePanel();SelectVisual(firstOpen);SetLoadingIcon(false);
    }
    public void Active(bool firstOpen) {
        var listPanel=FindPanel("UI Brawlers Panel");if(uiPanel!=null)uiPanel.SetActive(false);if(menuPanel!=null)menuPanel.SetActive(false);if(listPanel!=null){listPanel.SetActive(true);var holder=listPanel.GetComponent<BrawlersHolderPanel>();if(holder==null)holder=listPanel.GetComponentInChildren<BrawlersHolderPanel>(true);if(holder!=null)holder.UpdateData();}else Active(RecoveredSaveRuntime.Saves.selectedBrawler,firstOpen,true);
    }
    public void DisableBrawler() {
        if(uiPanel!=null)uiPanel.SetActive(false);var listPanel=FindPanel("UI Brawlers Panel");if(listPanel!=null){listPanel.SetActive(true);if(menuPanel!=null)menuPanel.SetActive(false);}else if(menuPanel!=null)menuPanel.SetActive(true);active=false;
    }
    public void SelectCharacter(BrawlersConfig.Brawler brawler) {
        this.brawler=brawler;RecoveredSaveRuntime.Saves.selectedBrawler=brawler;RecoveredSaveRuntime.Save();var podiums=UnityEngine.Object.FindObjectsByType<BrawlerPodium>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);if(podiums.Length>0&&podiums[0]!=null)podiums[0].SetBrawler(brawler);UpdatePanel();
    }
    public void SelectCharacter() { SelectCharacter(brawler); }
    public void UpgradeCharacter() {
        var s=RecoveredSaveRuntime.Saves;int id=(int)brawler;if(s.characterUpgradeLevel==null||id<0||id>=s.characterUpgradeLevel.Length)return;var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.brawlersConfig:null;if(cfg==null||cfg.upgrades==null)return;int level=s.characterUpgradeLevel[id];if(level<0||level>=cfg.upgrades.Length)return;var up=cfg.upgrades[level];int exp=s.expBrawlers!=null&&id<s.expBrawlers.Length?s.expBrawlers[id]:0;int coins=s.currencyAmount!=null&&s.currencyAmount.Length>0?s.currencyAmount[0]:0;if(exp<up.needExp||coins<up.needCoins)return;s.expBrawlers[id]-=up.needExp;s.currencyAmount[0]-=up.needCoins;s.characterUpgradeLevel[id]++;RecoveredSaveRuntime.Save();UpdatePanel();
    }
    public void SetLoadingIcon(bool flag) {
        if(loadingIcon!=null)loadingIcon.SetActive(flag);
    }

    private void UpdatePanel()
    {
        var s=RecoveredSaveRuntime.Saves;int id=(int)brawler;int level=s.characterUpgradeLevel!=null&&id>=0&&id<s.characterUpgradeLevel.Length?s.characterUpgradeLevel[id]:0;haveExp=s.expBrawlers!=null&&id>=0&&id<s.expBrawlers.Length?s.expBrawlers[id]:0;var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.brawlersConfig:RecoveredBundleRuntime.LoadFirstAsset<BrawlersConfig>();needExp=0;price=0;if(cfg!=null&&cfg.upgrades!=null&&level<cfg.upgrades.Length){needExp=cfg.upgrades[level].needExp;price=cfg.upgrades[level].needCoins;}
        if(nameText!=null)nameText.text=string.IsNullOrEmpty(brawlerStruct.name)?brawler.ToString():brawlerStruct.name;
        string lang=s.savedLanguage;string desc=string.Empty;if(brawlerStruct.descriptions!=null)for(int i=0;i<brawlerStruct.descriptions.Length;i++)if(brawlerStruct.descriptions[i].language==lang){desc=brawlerStruct.descriptions[i].text;break;}if(string.IsNullOrEmpty(desc)&&brawlerStruct.descriptions!=null&&brawlerStruct.descriptions.Length>0)desc=brawlerStruct.descriptions[0].text;if(descriptionText!=null)for(int i=0;i<descriptionText.Length;i++)if(descriptionText[i]!=null)descriptionText[i].text=desc;
        if(types!=null)for(int i=0;i<types.Length;i++)if(types[i]!=null)types[i].SetActive(i==(int)brawlerStruct.brawlerType);if(rarities!=null)for(int i=0;i<rarities.Length;i++)if(rarities[i]!=null)rarities[i].SetActive(i==(int)brawlerStruct.brawlRarity);
        if(powerLevel!=null)powerLevel.text=(level+1).ToString();if(offense!=null)offense.text=brawlerStruct.attackDamage.ToString();if(defense!=null)defense.text=brawlerStruct.hp.ToString();if(distance!=null)distance.text=Mathf.RoundToInt(brawlerStruct.attackDistance).ToString();if(speed!=null)speed.text=Mathf.RoundToInt(brawlerStruct.speed).ToString();if(progressText!=null)progressText.text=needExp>0?haveExp+"/"+needExp:haveExp.ToString();if(progress!=null)progress.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,needExp>0?progressWidthMax*Mathf.Clamp01(haveExp/(float)needExp):progressWidthMax);bool can=needExp>0&&haveExp>=needExp&&s.currencyAmount!=null&&s.currencyAmount.Length>0&&s.currencyAmount[0]>=price;if(canUpgrade!=null)canUpgrade.SetActive(can);if(disable!=null)disable.SetActive(!can);if(priceText!=null)priceText.text=price.ToString();if(deactiveWhenMaxLevel!=null)deactiveWhenMaxLevel.SetActive(needExp>0);
    }
    private void SelectVisual(bool firstOpen){if(ifActiveDisplay!=null)for(int i=0;i<ifActiveDisplay.Length;i++)if(ifActiveDisplay[i]!=null)ifActiveDisplay[i].SetActive(active);}

    private GameObject FindPanel(string panelName)
    {
        var all=UnityEngine.Object.FindObjectsByType<Transform>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);
        for(int i=0;i<all.Length;i++)if(all[i]!=null&&all[i].gameObject.scene==gameObject.scene&&string.Equals(all[i].gameObject.name,panelName,StringComparison.OrdinalIgnoreCase))return all[i].gameObject;
        return null;
    }

}
