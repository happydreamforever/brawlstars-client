// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/KeyOffer.cs
// Metadata type index: 6916, token: 0x0200009F

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class KeyOffer : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.UI.Image avatar; // field token 0x040004FF
    public UnityEngine.GameObject[] panelRarity; // field token 0x04000500
    public UnityEngine.GameObject[] textRarity; // field token 0x04000501
    public TMPro.TextMeshProUGUI name; // field token 0x04000502
    public TMPro.TextMeshProUGUI priceText; // field token 0x04000503
    public UnityEngine.GameObject skinPanel; // field token 0x04000504
    public UnityEngine.GameObject skinPassPanel; // field token 0x04000505
    public UnityEngine.GameObject skinPassCurrentPanel; // field token 0x04000506
    public UnityEngine.GameObject brawlerKey; // field token 0x04000507
    public UnityEngine.GameObject skinKey; // field token 0x04000508
    public global::UnityEngine.UI.Button button; // field token 0x04000509
    public BrawlersConfig.BrawlerStruct brawler; // field token 0x0400050A
    public int skin; // field token 0x0400050B
    public int price; // field token 0x0400050C
    public bool pass; // field token 0x0400050D
    public DG.Tweening.Tween tween; // field token 0x0400050E

    public void SetOfferBrawler(BrawlersConfig.BrawlerStruct brawler) { RecoveredSaveRuntime.Initialize(); this.brawler=brawler; skin=-1; pass=false; if(avatar!=null)avatar.sprite=brawler.avatar; if(name!=null)name.text=brawler.name; int r=(int)brawler.brawlRarity; RecoveredConcreteRuntime.SetGameObjects(panelRarity,r); RecoveredConcreteRuntime.SetGameObjects(textRarity,r); if(price<=0)price=Mathf.Max(1,r); if(brawlerKey!=null)brawlerKey.SetActive(true);if(skinKey!=null)skinKey.SetActive(false);SetBrawlerButton(); }
    public void GetBrawler() { RecoveredSaveRuntime.Initialize(); int id=(int)brawler.brawler; var s=RecoveredSaveRuntime.Saves; if(id<0||id>=s.unlockBrawlers.Length||s.unlockBrawlers[id]||s.brawlerKey<price)return; s.brawlerKey-=price;s.unlockBrawlers[id]=true;s.getBrawlers++;RecoveredSaveRuntime.Save();SetBrawlerButton(); }
    public void SetBrawlerButton() { RecoveredSaveRuntime.Initialize(); int id=(int)brawler.brawler; bool owned=id>=0&&id<RecoveredSaveRuntime.Saves.unlockBrawlers.Length&&RecoveredSaveRuntime.Saves.unlockBrawlers[id]; bool can=!owned&&RecoveredSaveRuntime.Saves.brawlerKey>=price; if(button!=null)button.interactable=can; if(priceText!=null)priceText.text=owned?"OWNED":price.ToString(); }
    public void SetOfferSkin(BrawlersConfig.BrawlerStruct brawler, int skin, bool pass, bool onlyPass, bool currentPass) { RecoveredSaveRuntime.Initialize();this.brawler=brawler;this.skin=skin;this.pass=pass;if(avatar!=null&&brawler.skins!=null&&skin>=0&&skin<brawler.skins.Length)avatar.sprite=brawler.skins[skin].image;if(name!=null)name.text=brawler.name;if(skinPanel!=null)skinPanel.SetActive(!pass);if(skinPassPanel!=null)skinPassPanel.SetActive(pass&&!currentPass);if(skinPassCurrentPanel!=null)skinPassCurrentPanel.SetActive(pass&&currentPass);if(brawlerKey!=null)brawlerKey.SetActive(false);if(skinKey!=null)skinKey.SetActive(!onlyPass);if(price<=0)price=1;SetSkinButton(); }
    public void SetSkinButton() { RecoveredSaveRuntime.Initialize(); int id=(int)brawler.brawler; string flags=(id>=0&&id<RecoveredSaveRuntime.Saves.openedSkins.Length)?RecoveredSaveRuntime.Saves.openedSkins[id]:""; bool owned=skin>=0&&skin<flags.Length&&flags[skin]=='1'; bool can=!owned&&(!pass||RecoveredSaveRuntime.Saves.hasPremium)&&RecoveredSaveRuntime.Saves.skinKey>=price; if(button!=null)button.interactable=can;if(priceText!=null)priceText.text=owned?"OWNED":price.ToString(); }
    public void GetSkin() { RecoveredSaveRuntime.Initialize();int id=(int)brawler.brawler;var s=RecoveredSaveRuntime.Saves;if(id<0||id>=s.openedSkins.Length||skin<0)return;string flags=s.openedSkins[id]??"";if(flags.Length<=skin)flags=flags.PadRight(skin+1,'0');if(flags[skin]=='1'||s.skinKey<price|| (pass&&!s.hasPremium))return;var chars=flags.ToCharArray();chars[skin]='1';s.openedSkins[id]=new string(chars);s.skinKey-=price;s.countSkins++;RecoveredSaveRuntime.Save();SetSkinButton(); }
}
