// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/GameModesButtonController.cs
// Metadata type index: 6894, token: 0x02000088

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameModesButtonController : global::UnityEngine.MonoBehaviour
{
    public TMPro.TextMeshProUGUI nameGameMode; // field token 0x0400041D
    public TMPro.TextMeshProUGUI nameMap; // field token 0x0400041E
    public GameModeVisual[] gameModeVisuals; // field token 0x0400041F // TypeTree recovered: GameModeVisual

    private void OnEnable() { RecoveredSaveRuntime.Initialize();var mode=RecoveredSaveRuntime.Saves.selectedGameMode;if(nameGameMode!=null)nameGameMode.text=mode.ToString();if(gameModeVisuals!=null)for(int i=0;i<gameModeVisuals.Length;i++)if(gameModeVisuals[i].icon!=null)gameModeVisuals[i].icon.SetActive(gameModeVisuals[i].gameMode==mode);var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.mapsConfig:null;if(cfg!=null&&cfg.maps!=null){int mapIndex=(RecoveredSaveRuntime.Saves.gamemodeMaps!=null&&(int)mode>=0&&(int)mode<RecoveredSaveRuntime.Saves.gamemodeMaps.Length)?RecoveredSaveRuntime.Saves.gamemodeMaps[(int)mode]:0;int seen=0;for(int i=0;i<cfg.maps.Length;i++)if(cfg.maps[i].type==mode){if(seen==mapIndex){if(nameMap!=null)nameMap.text=string.IsNullOrEmpty(cfg.maps[i].nameEN)?cfg.maps[i].csvFile!=null?cfg.maps[i].csvFile.name:"":cfg.maps[i].nameEN;break;}seen++;}} }


    [System.Serializable]
    public struct GameModeVisual
    {
        public GameMode gameMode;
        public UnityEngine.GameObject icon;
        public object colorText;
    }
}
