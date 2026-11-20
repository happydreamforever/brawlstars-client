// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/SpecialOffer.cs
// Metadata type index: 7052, token: 0x02000128

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class SpecialOffer : global::UnityEngine.MonoBehaviour
{
    public SpecialOffer Instance; // field token 0x040009F1
    public int periodicityLevels; // field token 0x040009F2
    public UnityEngine.Canvas specialOfferCanvas; // field token 0x040009F3
    public UnityEngine.GameObject[] offers; // field token 0x040009F4
    public UnityEngine.GameObject[] payerOffers; // field token 0x040009F5

    private void Awake() {

        Instance=this;RecoveredSaveRuntime.Initialize();

    }
    public void TryShowOffer() {
        int p=Mathf.Max(1,periodicityLevels);bool show=RecoveredSaveRuntime.Saves.brawlPassCurrentLevel>0&&RecoveredSaveRuntime.Saves.brawlPassCurrentLevel%p==0;if(specialOfferCanvas!=null)specialOfferCanvas.enabled=show;if(offers!=null)for(int i=0;i<offers.Length;i++)if(offers[i]!=null)offers[i].SetActive(show&&i==Mathf.Abs(RecoveredSaveRuntime.Saves.brawlPassCurrentLevel/p)%offers.Length);
    }
    public void GetRewardedCoins() {
        RecoveredRewardRuntime.Grant(BoxController.TypeReward.Coins,500);Rewarded(0);
    }
    public void GetRewardedGems() {
        RecoveredRewardRuntime.Grant(BoxController.TypeReward.Gems,20);Rewarded(1);
    }
    private void OnEnable() {
        TryShowOffer();
    }
    private void OnDisable() {
        RecoveredSaveRuntime.Save();
    }
    private void Rewarded(int id) {
        RecoveredSaveRuntime.Saves.countAds++;RecoveredSaveRuntime.Save();if(specialOfferCanvas!=null)specialOfferCanvas.enabled=false;
    }

}
