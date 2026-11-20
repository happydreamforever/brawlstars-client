// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/BrawlerCupsPanelUI.cs
// Metadata type index: 6817, token: 0x0200003D

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BrawlerCupsPanelUI : global::UnityEngine.MonoBehaviour
{
    public bool noCurrent; // field token 0x040001DB
    public BrawlersConfig.Brawler selectedBrawler; // field token 0x040001DC
    public bool endGameState; // field token 0x040001DD
    public UnityEngine.GameObject[] cupsLevels; // field token 0x040001DE
    public TMPro.TextMeshProUGUI cupsLevelText; // field token 0x040001DF
    public TMPro.TextMeshProUGUI powerLevelText; // field token 0x040001E0
    public TMPro.TextMeshProUGUI cupsText; // field token 0x040001E1
    public UnityEngine.Transform fillProgress; // field token 0x040001E2

    private void Start() { UpdateData(); }
    private void OnEnable() { UpdateData(); }
    public void UpdateData()
    {
        RecoveredSaveRuntime.Initialize();
        int id = Mathf.Clamp((int)selectedBrawler, 0, RecoveredSaveRuntime.Saves.cupsBrawlers.Length - 1);
        int cups = RecoveredSaveRuntime.Saves.cupsBrawlers[id];
        int level = Mathf.Clamp(RecoveredSaveRuntime.Saves.characterUpgradeLevel[id] + 1, 1, 11);
        if (cupsText != null) cupsText.text = cups.ToString();
        if (powerLevelText != null) powerLevelText.text = level.ToString();
        int league = Mathf.Clamp(cups / 100, 0, cupsLevels == null ? 0 : Mathf.Max(0, cupsLevels.Length - 1));
        if (cupsLevelText != null) cupsLevelText.text = league.ToString();
        RecoveredConcreteRuntime.SetGameObjects(cupsLevels, league);
        if (fillProgress != null)
        {
            float f = (cups % 100) / 100f; var s = fillProgress.localScale; s.x = f; fillProgress.localScale = s;
        }
    }

}
