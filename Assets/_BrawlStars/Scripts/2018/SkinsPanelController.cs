// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/SkinsPanelController.cs
// Metadata type index: 6962, token: 0x020000CD

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class SkinsPanelController : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject skinPanel; // field token 0x04000694
    public UnityEngine.Transform holder; // field token 0x04000695
    public int selectedSkin; // field token 0x04000696
    public BrawlersConfig.BrawlerStruct brawlerStruct; // field token 0x04000697

    private void OnEnable()
    {
        RecoveredSaveRuntime.Initialize();
        var config = ConfigHolder.Instance != null ? ConfigHolder.Instance.brawlersConfig : RecoveredBundleRuntime.LoadFirstAsset<BrawlersConfig>();
        if (config != null) brawlerStruct = config.GetBrawler(RecoveredSaveRuntime.Saves.selectedBrawler);
        int id=(int)brawlerStruct.brawler; selectedSkin=(id>=0&&id<RecoveredSaveRuntime.Saves.selectedSkins.Length)?RecoveredSaveRuntime.Saves.selectedSkins[id]:0;
        if(skinPanel!=null)skinPanel.SetActive(true);
        PopulateSkinCards();
    }
    public void SelectSkin(int index)
    {
        int id=(int)brawlerStruct.brawler;if(id<0||id>=RecoveredSaveRuntime.Saves.selectedSkins.Length)return;selectedSkin=Mathf.Max(0,index);RecoveredSaveRuntime.Saves.selectedSkins[id]=selectedSkin;RecoveredSaveRuntime.Save();
    }
    public void Close() { if(skinPanel!=null)skinPanel.SetActive(false);RecoveredSaveRuntime.Save(); }

    private void PopulateSkinCards()
    {
        if (holder == null || brawlerStruct.skins == null || brawlerStruct.skins.Length == 0) return;
        var candidates = new List<UnityEngine.UI.Image>();
        var images = holder.GetComponentsInChildren<UnityEngine.UI.Image>(true);
        for (int i = 0; i < images.Length; i++)
        {
            string n = images[i].gameObject.name.ToLowerInvariant();
            if (n == "icon" || n == "avatar" || n.Contains("skin icon") || n == "scale icon")
                candidates.Add(images[i]);
        }

        int assigned = 0;
        for (; assigned < candidates.Count && assigned < brawlerStruct.skins.Length; assigned++)
        {
            candidates[assigned].sprite = brawlerStruct.skins[assigned].image;
            candidates[assigned].preserveAspect = true;
            candidates[assigned].enabled = true;
            candidates[assigned].gameObject.SetActive(true);
        }

        if (assigned > 0) return;
        for (int i = 0; i < brawlerStruct.skins.Length; i++)
        {
            int skinIndex = i;
            var card = new GameObject("Recovered Skin " + i, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            card.transform.SetParent(holder, false);
            var rect = card.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(190f, 230f);
            var image = card.GetComponent<UnityEngine.UI.Image>();
            image.sprite = brawlerStruct.skins[i].image;
            image.preserveAspect = true;
            image.color = Color.white;
            card.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => SelectSkin(skinIndex));
        }
    }
}
