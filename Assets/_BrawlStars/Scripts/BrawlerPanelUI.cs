// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/BrawlerPanelUI.cs
// Metadata type index: 6991, token: 0x020000EB

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BrawlerPanelUI : global::UnityEngine.MonoBehaviour
{
    public bool hasBrawler; // field token 0x0400079C
    public BrawlersConfig.Brawler characterType; // field token 0x0400079D
    public UnityEngine.GameObject frame; // field token 0x0400079E
    public UnityEngine.GameObject findInBoxes; // field token 0x0400079F
    public UnityEngine.GameObject comingSoon; // field token 0x040007A0
    public UnityEngine.GameObject lockPanel; // field token 0x040007A1
    public UnityEngine.GameObject upgradePanel; // field token 0x040007A2
    public TMPro.TextMeshProUGUI upgradeProgressText; // field token 0x040007A3
    public UnityEngine.RectTransform upgradeProgress; // field token 0x040007A4
    public int maxWidth; // field token 0x040007A5
    public TMPro.TextMeshProUGUI levelText; // field token 0x040007A6
    public UnityEngine.GameObject canUpgradePanel; // field token 0x040007A7
    public UnityEngine.GameObject isSelected; // field token 0x040007A8
    public UnityEngine.GameObject maximumFill; // field token 0x040007A9
    public UnityEngine.GameObject newBrawler; // field token 0x040007AA
    public BrawlerCupsPanelUI brawlerCupsPanelUI; // field token 0x040007AB
    public global::UnityEngine.UI.Button button; // field token 0x040007AC
    private bool clickBound;

    private void Awake() {
        EnsureInteractive();
    }
    private void OnEnable() {
        EnsureInteractive();
        UpdateData();
    }
    private void OnDisable() {
        if(button!=null)button.interactable=true;
    }
    public void UpdateData() {
        RecoveredSaveRuntime.Initialize();var s=RecoveredSaveRuntime.Saves;int id=(int)characterType;hasBrawler=s.unlockBrawlers!=null&&id>=0&&id<s.unlockBrawlers.Length&&s.unlockBrawlers[id];
        // "frame" owns the portrait/name hierarchy, not merely the unlocked border.
        // Disabling it for locked brawlers produced the grey empty cards seen in the
        // recovered menu.  Keep the recovered art visible; Click still enforces lock.
        if(frame!=null)frame.SetActive(true);if(lockPanel!=null){lockPanel.SetActive(!hasBrawler);var overlay=lockPanel.GetComponent<UnityEngine.UI.Image>();if(overlay!=null){var c=overlay.color;c.a=.38f;overlay.color=c;overlay.raycastTarget=false;}}if(findInBoxes!=null)findInBoxes.SetActive(!hasBrawler);if(comingSoon!=null)comingSoon.SetActive(false);if(isSelected!=null)isSelected.SetActive(s.selectedBrawler==characterType);if(newBrawler!=null)newBrawler.SetActive(hasBrawler&&s.noVisibleBrawlers!=null&&id<s.noVisibleBrawlers.Length&&!s.noVisibleBrawlers[id]);
        int level=s.characterUpgradeLevel!=null&&id<s.characterUpgradeLevel.Length?s.characterUpgradeLevel[id]:0;int exp=s.expBrawlers!=null&&id<s.expBrawlers.Length?s.expBrawlers[id]:0;var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.brawlersConfig:RecoveredBundleRuntime.LoadFirstAsset<BrawlersConfig>();int need=0;if(cfg!=null&&cfg.upgrades!=null&&level<cfg.upgrades.Length)need=cfg.upgrades[level].needExp;if(levelText!=null)levelText.text=(level+1).ToString();if(upgradeProgressText!=null)upgradeProgressText.text=need>0?exp+"/"+need:exp.ToString();if(upgradeProgress!=null)upgradeProgress.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,need>0?maxWidth*Mathf.Clamp01(exp/(float)need):maxWidth);bool can=hasBrawler&&need>0&&exp>=need;if(upgradePanel!=null)upgradePanel.SetActive(hasBrawler);if(canUpgradePanel!=null)canUpgradePanel.SetActive(can);if(maximumFill!=null)maximumFill.SetActive(need<=0);if(brawlerCupsPanelUI!=null)brawlerCupsPanelUI.UpdateData();SetCardVisual(cfg);
    }
    public void Click() {
        if(!hasBrawler)return;
        var panels=UnityEngine.Object.FindObjectsByType<OpenBrawlerPanelUI>(UnityEngine.FindObjectsInactive.Include,UnityEngine.FindObjectsSortMode.None);
        if(panels.Length>0&&panels[0]!=null)panels[0].Active(characterType,false,true);
    }

    public void EnsureInteractive()
    {
        if(button==null)button=GetComponent<UnityEngine.UI.Button>();
        if(button==null)button=GetComponentInChildren<UnityEngine.UI.Button>(true);
        if(button==null)return;
        button.interactable=true;
        if(clickBound)return;
        button.onClick.AddListener(Click);
        clickBound=true;
    }

    private void SetCardVisual(BrawlersConfig config)
    {
        if (config == null) return;
        var data = config.GetBrawler(characterType);
        if (data.avatar != null)
        {
            var images = GetComponentsInChildren<UnityEngine.UI.Image>(true);
            UnityEngine.UI.Image portrait = null;
            for (int i = 0; i < images.Length; i++)
            {
                string objectName = images[i].gameObject.name;
                // The recovered card has an invisible Image on "Scale Icon" and the
                // actually rendered portrait one level below on "Icon".
                if (string.Equals(objectName, "Icon", StringComparison.OrdinalIgnoreCase))
                {
                    portrait = images[i];
                    break;
                }
                if (portrait == null && string.Equals(objectName, "Scale Icon", StringComparison.OrdinalIgnoreCase))
                    portrait = images[i];
            }
            if (portrait != null)
            {
                portrait.sprite = data.avatar;
                portrait.preserveAspect = true;
                portrait.enabled = true;
                var color = portrait.color;
                color.a = 1f;
                portrait.color = color;
            }
        }

        var labels = GetComponentsInChildren<TMPro.TMP_Text>(true);
        for (int i = 0; i < labels.Length; i++)
            if (string.Equals(labels[i].gameObject.name, "Title", StringComparison.OrdinalIgnoreCase))
                labels[i].text = string.IsNullOrEmpty(data.name) ? characterType.ToString() : data.name;
    }

}
