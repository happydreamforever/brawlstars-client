// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/CurrenciesController.cs
// Metadata type index: 6883, token: 0x0200007E

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class CurrenciesController : global::UnityEngine.MonoBehaviour
{
    public object Instance; // field token 0x040003DA
    public object SetCurrencyEvents; // field token 0x040003DB

    private static CurrenciesController runtimeInstance;
    private void Awake() { runtimeInstance=this; Instance=this; RecoveredSaveRuntime.Initialize(); }
    public int Get(CurrenciesController.CurrencyType type)
    {
        RecoveredSaveRuntime.Initialize(); var s=RecoveredSaveRuntime.Saves;
        switch(type){case CurrencyType.Coin:return s.currencyAmount[0];case CurrencyType.Gem:return s.currencyAmount[1];case CurrencyType.SkinKey:return s.skinKey;case CurrencyType.BrawlerKey:return s.brawlerKey;case CurrencyType.ResKey:return s.resKey;default:return 0;}
    }
    public void Substract(CurrenciesController.CurrencyType type, int count) { Add(type,-Mathf.Abs(count)); }
    public void Add(CurrenciesController.CurrencyType type, int count)
    {
        RecoveredSaveRuntime.Initialize(); var s=RecoveredSaveRuntime.Saves;
        switch(type){case CurrencyType.Coin:s.currencyAmount[0]=Mathf.Max(0,s.currencyAmount[0]+count);break;case CurrencyType.Gem:s.currencyAmount[1]=Mathf.Max(0,s.currencyAmount[1]+count);break;case CurrencyType.SkinKey:s.skinKey=Mathf.Max(0,s.skinKey+count);break;case CurrencyType.BrawlerKey:s.brawlerKey=Mathf.Max(0,s.brawlerKey+count);break;case CurrencyType.ResKey:s.resKey=Mathf.Max(0,s.resKey+count);break;}
        RecoveredSaveRuntime.Save();
    }

    public enum CurrencyType
    {
        Coin = 0,
        Gem = 1,
        SkinKey = 2,
        BrawlerKey = 3,
        ResKey = 4
    }
}
