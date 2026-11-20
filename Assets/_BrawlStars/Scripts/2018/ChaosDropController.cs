// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/ChaosDropController.cs
// Metadata type index: 6835, token: 0x0200004D

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ChaosDropController : global::UnityEngine.MonoBehaviour
{
    public ChaosDropController Instance; // field token 0x0400027C
    public int currentRarity; // field token 0x0400027D // TypeTree recovered: int
    public ChaosDropConfig config; // field token 0x0400027E
    public UnityEngine.GameObject main; // field token 0x0400027F
    public UnityEngine.GameObject[] backgrounds; // field token 0x04000280
    public UnityEngine.GameObject[] lights; // field token 0x04000281
    public UnityEngine.GameObject[] shines; // field token 0x04000282
    public UnityEngine.GameObject[] texts; // field token 0x04000283
    public ChaosDropStarrs oneStarr; // field token 0x04000284
    public ChaosDropStarrs twoStarrs; // field token 0x04000285
    public ChaosDropStarrs fourStarrs; // field token 0x04000286
    public ChaosDropStarrs eigthStarrs; // field token 0x04000287
    public UnityEngine.Transform tapAnim; // field token 0x04000288
    public UnityEngine.UI.Image tapAnimColor1; // field token 0x04000289
    public UnityEngine.UI.Image tapAnimColor2; // field token 0x0400028A
    public UnityEngine.UI.Image tapAnimColor3; // field token 0x0400028B
    public UnityEngine.UI.Image tapAnimColor4; // field token 0x0400028C
    public object colorsRare; // field token 0x0400028D
    public object colorsSuperRare; // field token 0x0400028E
    public object colorsEpic; // field token 0x0400028F
    public object colorsMythic; // field token 0x04000290
    public object colorsLegendary; // field token 0x04000291
    public object colorsUltra; // field token 0x04000292
    public UnityEngine.GameObject finishOpenCanvas; // field token 0x04000293
    public UnityEngine.Transform cardHolder; // field token 0x04000294
    public RewardCardHolder cardCoins; // field token 0x04000295
    public RewardCardHolder cardGems; // field token 0x04000296
    public RewardCardHolder cardExp; // field token 0x04000297
    public RewardCardHolder cardBrawler; // field token 0x04000298
    public RewardCardHolder cardBrawlerSkin; // field token 0x04000299
    public RewardCardHolder cardAvatar; // field token 0x0400029A
    public UnityEngine.UI.Image openAim; // field token 0x0400029B
    public global::UnityEngine.Color rareColor; // field token 0x0400029C
    public global::UnityEngine.Color superColor; // field token 0x0400029D
    public global::UnityEngine.Color epicColor; // field token 0x0400029E
    public global::UnityEngine.Color mythicColor; // field token 0x0400029F
    public global::UnityEngine.Color legendaryColor; // field token 0x040002A0
    public global::UnityEngine.Color ultraColor; // field token 0x040002A1
    public ChaosDropController.Rarity aimRarity; // field token 0x040002A2
    public int aimNum; // field token 0x040002A3
    public object rewardsToGet; // field token 0x040002A4
    public object numRewardsToGet; // field token 0x040002A5
    public bool end; // field token 0x040002A6
    public ChaosDropStarrs currentNumStarrs; // field token 0x040002A7
    public object whenDivide; // field token 0x040002A8
    public object divideTap; // field token 0x040002A9
    public int taps; // field token 0x040002AA
    public bool canTap; // field token 0x040002AB
    public int needTaps; // field token 0x040002AC
    public int countChaosDrops; // field token 0x040002AD
    public int openRewards; // field token 0x040002AE
    public object rewardsCards; // field token 0x040002AF
    public object numRewardsCards; // field token 0x040002B0
    public object gettedBrawlers; // field token 0x040002B1
    public object gettedSkins; // field token 0x040002B2

    private readonly List<RewardCardHolder> runtimeCards=new List<RewardCardHolder>();
    private void Awake() { Instance=this;RecoveredSaveRuntime.Initialize();currentRarity=(int)Rarity.Rare;aimRarity=Rarity.Rare;canTap=false; }
    private void Update() { if(canTap&&RecoveredConcreteRuntime.IsUiPointerDown()){taps++;TapAnim();CheckDivide();} }
    private void CheckDivide() { if(taps<Mathf.Max(1,needTaps))return;taps=0;if((Rarity)currentRarity<Rarity.Ultra&&UnityEngine.Random.value<.35f){SetRarity((Rarity)(currentRarity+1),true);needTaps=Mathf.Max(1,needTaps+1);}else Open(); }
    private void TapAnim() { if(tapAnim==null)return;float s=1f+Mathf.Min(.18f,.02f*Mathf.Max(1,taps));tapAnim.localScale=Vector3.one*s; }
    private void SetRarity(ChaosDropController.Rarity rarity, bool upgradeAnim) { currentRarity=(int)rarity;aimRarity=rarity;UpdateRarityVisual();if(currentNumStarrs!=null)currentNumStarrs.SetRarity(rarity,upgradeAnim); }
    private void UpdateRarityVisual() { int r=Mathf.Clamp(currentRarity,0,5);RecoveredConcreteRuntime.SetGameObjects(backgrounds,r);RecoveredConcreteRuntime.SetGameObjects(lights,r);RecoveredConcreteRuntime.SetGameObjects(shines,r);RecoveredConcreteRuntime.SetGameObjects(texts,r);Color[] cs={rareColor,superColor,epicColor,mythicColor,legendaryColor,ultraColor};if(openAim!=null)openAim.color=cs[r]; }
    public void GetChaosDrop(int countChaosDrops) { this.countChaosDrops=Mathf.Max(1,countChaosDrops);openRewards=0;end=false;taps=0;needTaps=1;canTap=true;if(main!=null)main.SetActive(true);if(finishOpenCanvas!=null)finishOpenCanvas.SetActive(false);SetNumStars(oneStarr!=null?oneStarr:twoStarrs);SetRarity(Rarity.Rare,false); }
    private void SetNumStars(ChaosDropStarrs num) { currentNumStarrs=num;if(oneStarr!=null)oneStarr.gameObject.SetActive(num==oneStarr);if(twoStarrs!=null)twoStarrs.gameObject.SetActive(num==twoStarrs);if(fourStarrs!=null)fourStarrs.gameObject.SetActive(num==fourStarrs);if(eigthStarrs!=null)eigthStarrs.gameObject.SetActive(num==eigthStarrs); }
    private void Open() { canTap=false;if(currentNumStarrs!=null)currentNumStarrs.OpenAnim();BoxController.TypeReward type=BoxController.TypeReward.Coins;int count=50;switch((Rarity)currentRarity){case Rarity.SuperRare:type=BoxController.TypeReward.Coins;count=100;break;case Rarity.Epic:type=BoxController.TypeReward.Gems;count=10;break;case Rarity.Mythic:type=BoxController.TypeReward.Exp;count=250;break;case Rarity.Legendary:type=BoxController.TypeReward.KeyResources;count=3;break;case Rarity.Ultra:type=BoxController.TypeReward.KeyBrawler;count=1;break;}RecoveredRewardRuntime.Grant(type,count);runtimeCards.Clear();RewardCardHolder card=type==BoxController.TypeReward.Coins?cardCoins:type==BoxController.TypeReward.Gems?cardGems:type==BoxController.TypeReward.Exp?cardExp:cardAvatar;if(card!=null){card.gameObject.SetActive(true);card.Set(count.ToString(),null,false);runtimeCards.Add(card);}openRewards++;if(openRewards>=countChaosDrops){end=true;RewardCards();}else{SetRarity(Rarity.Rare,false);taps=0;canTap=true;} }
    public void GetNextReward(object brawler, int skin) { if(brawler is BrawlersConfig.BrawlerStruct){var bs=(BrawlersConfig.BrawlerStruct)brawler;int id=(int)bs.brawler;if(id>=0&&id<RecoveredSaveRuntime.Saves.unlockBrawlers.Length){if(skin>=0){string flags=RecoveredSaveRuntime.Saves.openedSkins[id]??"";if(flags.Length<=skin)flags=flags.PadRight(skin+1,'0');var ch=flags.ToCharArray();ch[skin]='1';RecoveredSaveRuntime.Saves.openedSkins[id]=new string(ch);}else RecoveredSaveRuntime.Saves.unlockBrawlers[id]=true;RecoveredSaveRuntime.Save();}}Open(); }
    private void RewardCards() { if(finishOpenCanvas!=null)finishOpenCanvas.SetActive(true);if(main!=null)main.SetActive(false);canTap=false; }

    public enum Rarity
    {
        Rare = 0,
        SuperRare = 1,
        Epic = 2,
        Mythic = 3,
        Legendary = 4,
        Ultra = 5
    }
}
