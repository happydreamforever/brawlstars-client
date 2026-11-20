// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/ShopPanel.cs
// Metadata type index: 7051, token: 0x02000125

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ShopPanel : global::UnityEngine.MonoBehaviour
{
    public ShopPanel Instance; // field token 0x040009C7
    public UnityEngine.GameObject dontEnouchMoney; // field token 0x040009C8
    public UnityEngine.GameObject dontEnouchGems; // field token 0x040009C9
    public UnityEngine.GameObject gift; // field token 0x040009CA
    public TMPro.TextMeshProUGUI timer; // field token 0x040009CB
    public UnityEngine.GameObject disable; // field token 0x040009CC
    public UnityEngine.GameObject enable; // field token 0x040009CD
    public UnityEngine.GameObject notification; // field token 0x040009CE
    public UnityEngine.GameObject redMark; // field token 0x040009CF
    public long time; // field token 0x040009D0
    public Offer[] offers; // field token 0x040009D1 // TypeTree recovered: Offer
    public TMPro.TextMeshProUGUI[] coinsLimitTexts; // field token 0x040009D2 // TypeTree recovered: vector
    public TMPro.TextMeshProUGUI[] gemsLimitTexts; // field token 0x040009D3 // TypeTree recovered: vector
    public UnityEngine.GameObject coinsLock; // field token 0x040009D4
    public UnityEngine.GameObject gemsLock; // field token 0x040009D5
    public TMPro.TextMeshProUGUI coinsTimer; // field token 0x040009D6
    public TMPro.TextMeshProUGUI gemsTimer; // field token 0x040009D7
    public UnityEngine.GameObject[] coinsOffers; // field token 0x040009D8
    public UnityEngine.GameObject[] gemsOffers; // field token 0x040009D9
    public UnityEngine.GameObject offersNavigation; // field token 0x040009DA
    public UnityEngine.GameObject adsSkin; // field token 0x040009DB
    public UnityEngine.GameObject starterPack; // field token 0x040009DC
    public UnityEngine.GameObject starterPack2; // field token 0x040009DD
    public UnityEngine.GameObject starterPack3; // field token 0x040009DE
    public UnityEngine.GameObject chaosDrop1; // field token 0x040009DF
    public UnityEngine.GameObject chaosDrop2; // field token 0x040009E0
    public UnityEngine.GameObject gems10000; // field token 0x040009E1
    public TMPro.TextMeshProUGUI counterAdsSkin; // field token 0x040009E2
    public global::UnityEngine.UI.InputField input; // field token 0x040009E3
    public UnityEngine.GameObject promocodeError; // field token 0x040009E4
    public UnityEngine.GameObject adsGiftHolder; // field token 0x040009E5
    public AdsGift[] adsGifts; // field token 0x040009E6 // TypeTree recovered: AdsGift
    public ShopPanel.AdsGift currentAdsGift; // field token 0x040009E7

    private void Awake() { Instance=this; RecoveredSaveRuntime.Initialize(); }
    private void Start() { UpdateEnableoffers(); UpdateAdsOffers(); }
    private void FixedUpdate() { UpdateAdsOffersTimer(); }
    public void ShowDontEnouchMoney(int lack) { if(dontEnouchMoney!=null)dontEnouchMoney.SetActive(true); }
    public void ShowDontEnouchGems(int lack) { if(dontEnouchGems!=null)dontEnouchGems.SetActive(true); }
    public void GetRewardedSkin() { RecoveredSaveRuntime.Saves.numAdsForSkin++; RecoveredSaveRuntime.Save(); }
    public void GetRewardedCoins() { RecoveredRewardRuntime.Grant(BoxController.TypeReward.Coins,100); RecoveredSaveRuntime.Saves.numAdsForCoins++; RecoveredSaveRuntime.Save(); }
    public void GetRewardedGems() { RecoveredRewardRuntime.Grant(BoxController.TypeReward.Gems,5); RecoveredSaveRuntime.Saves.numAdsForGems++; RecoveredSaveRuntime.Save(); }
    public void GetEverydayReward() { if(currentAdsGift.gameObjects!=null) currentAdsGift.gameObjects.SetActive(false); RecoveredRewardRuntime.Grant(currentAdsGift.rewardType,1); }
    public void Buy(int idOffer)
    {
        if(offers==null||idOffer<0||idOffer>=offers.Length)return; var o=offers[idOffer]; RecoveredSaveRuntime.Initialize(); var s=RecoveredSaveRuntime.Saves;
        int currency=0; try{currency=Convert.ToInt32(o.currencyPrice);}catch{}
        bool ok=currency==0?s.currencyAmount[0]>=o.price:s.currencyAmount[1]>=o.price;
        if(!ok){if(currency==0)ShowDontEnouchMoney(o.price-(s.currencyAmount[0]));else ShowDontEnouchGems(o.price-(s.currencyAmount[1]));return;}
        if(currency==0)s.currencyAmount[0]-=o.price;else s.currencyAmount[1]-=o.price;
        RecoveredRewardRuntime.Grant(o.rewardOffer,o.countOffer); RecoveredSaveRuntime.Save(); UpdateEnableoffers();
    }
    public void UpdateEnableoffers()
    {
        RecoveredSaveRuntime.Initialize(); var s=RecoveredSaveRuntime.Saves;
        if(offers==null)return; for(int i=0;i<offers.Length;i++){var o=offers[i];int c=0;try{c=Convert.ToInt32(o.currencyPrice);}catch{}bool ok=(c==0?s.currencyAmount[0]:s.currencyAmount[1])>=o.price;if(o.canBuy!=null)o.canBuy.SetActive(ok);if(o.canBuy2!=null)o.canBuy2.SetActive(ok);if(o.canBuy3!=null)o.canBuy3.SetActive(ok);}
    }
    public void UpdateTimer(long value) { time=value; if(timer!=null)timer.text=PassPanelHolder.GetTimerText(value); }
    private void OnEnable() { UpdateEnableoffers(); UpdateAdsOffers(); }
    private void OnDisable() { RecoveredSaveRuntime.Save(); }
    private void Rewarded(int id) { if(id>=0&&adsGifts!=null&&id<adsGifts.Length){currentAdsGift=adsGifts[id];ActivateAdsReward();} }
    public void UpdateAdsOffers() { if(adsGiftHolder!=null)adsGiftHolder.SetActive(adsGifts!=null&&adsGifts.Length>0); }
    public void UpdateAdsOffersTimer() { long now=RecoveredSaveRuntime.UnixSeconds(); long left=Math.Max(0,RecoveredSaveRuntime.Saves.startWaitRewardInShop-now); if(coinsTimer!=null)coinsTimer.text=PassPanelHolder.GetTimerText(left); if(gemsTimer!=null)gemsTimer.text=PassPanelHolder.GetTimerText(left); }
    private void SuccessPurchased(string id) { UpdateEnableoffers(); }
    private void FailedPurchased(string id) { Debug.LogWarning("Purchase bridge unavailable: "+id); }
    public void CheckPromoCode() { if(promocodeError!=null)promocodeError.SetActive(true); }
    private void ActivateAdsReward() { if(adsGiftHolder!=null)adsGiftHolder.SetActive(true); }
    public void GetAdsReward() { RecoveredRewardRuntime.Grant(currentAdsGift.rewardType,1); if(currentAdsGift.gameObjects!=null)currentAdsGift.gameObjects.SetActive(false); }
    public void GetResourceForKey(int id) { RecoveredRewardRuntime.Grant((BoxController.TypeReward)(24+Mathf.Clamp(id,0,2)),1); }

    [System.Serializable]
    public struct Offer
    {
        public object currencyPrice;
        public UnityEngine.GameObject canBuy;
        public UnityEngine.GameObject canBuy2;
        public UnityEngine.GameObject canBuy3;
        public int price;
        public BoxController.TypeReward rewardOffer;
        public int countOffer;
    }

    [System.Serializable]
    public struct AdsGift
    {
        public BoxController.TypeReward rewardType;
        public UnityEngine.GameObject gameObjects;
    }
}
