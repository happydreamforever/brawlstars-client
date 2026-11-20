// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/CurrencyDispay.cs
// Metadata type index: 6884, token: 0x02000080

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class CurrencyDispay : global::UnityEngine.MonoBehaviour
{
    public TMPro.TextMeshProUGUI count; // field token 0x040003E2
    public CurrenciesController.CurrencyType currencyType; // field token 0x040003E3
    public CurrenciesController subscribedController; // field token 0x040003E4

    private void Start() { subscribedController = FindFirstObjectByType<CurrenciesController>(); UpdateUI(); }
    private void OnEnable() { if (subscribedController == null) subscribedController = FindFirstObjectByType<CurrenciesController>(); UpdateUI(); }
    private void UpdateUI() { if (count != null) count.text = (subscribedController != null ? subscribedController.Get(currencyType) : 0).ToString(); }
    private void OnDisable() { subscribedController = null; }

}
