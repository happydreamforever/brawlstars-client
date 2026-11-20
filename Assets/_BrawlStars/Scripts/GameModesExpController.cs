// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/GameModesExpController.cs
// Metadata type index: 7015, token: 0x02000103

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameModesExpController : global::UnityEngine.MonoBehaviour
{
    public GameModesExpController Instance; // field token 0x04000833
    public int maxExp; // field token 0x04000834
    public TMPro.TextMeshProUGUI menuHorExpText; // field token 0x04000835
    public UnityEngine.GameObject menuHorUpdateText; // field token 0x04000836
    public TMPro.TextMeshProUGUI menuVerExpText; // field token 0x04000837
    public UnityEngine.GameObject menuVerUpdateText; // field token 0x04000838
    public TMPro.TextMeshProUGUI[] gamemodeExpText; // field token 0x04000839 // TypeTree recovered: vector
    public TMPro.TextMeshProUGUI menuVerMapText; // field token 0x0400083A
    public TMPro.TextMeshProUGUI menuHorMapText; // field token 0x0400083B
    public TMPro.TextMeshProUGUI[] gamemodeMapText; // field token 0x0400083C // TypeTree recovered: vector
    public UnityEngine.GameObject[] gamemodeUpdateText; // field token 0x0400083D
    public long remainingSecondsToUpdate; // field token 0x0400083E

    private void Awake() {

        Instance=this;RecoveredSaveRuntime.Initialize();

    }
    private void Start() {
        UpdateData();
    }
    public void UpdateData() {
        var s=RecoveredSaveRuntime.Saves;long now=RecoveredSaveRuntime.UnixSeconds();long day=now/86400L;if(s.currentDayEverForRewardsForGameModes!=day){s.currentDayEverForRewardsForGameModes=day;if(s.gameModesExp!=null)Array.Clear(s.gameModesExp,0,s.gameModesExp.Length);RecoveredSaveRuntime.Save();}remainingSecondsToUpdate=86400L-(now%86400L);for(int i=0;i<gamemodeExpText.Length;i++)if(gamemodeExpText[i]!=null){int e=s.gameModesExp!=null&&i<s.gameModesExp.Length?s.gameModesExp[i]:0;gamemodeExpText[i].text=e+"/"+maxExp;if(gamemodeUpdateText!=null&&i<gamemodeUpdateText.Length&&gamemodeUpdateText[i]!=null)gamemodeUpdateText[i].SetActive(e>=maxExp);}int selected=Mathf.Clamp((int)s.selectedGameMode,0,Mathf.Max(0,gamemodeExpText.Length-1));int se=s.gameModesExp!=null&&selected<s.gameModesExp.Length?s.gameModesExp[selected]:0;if(menuHorExpText!=null)menuHorExpText.text=se+"/"+maxExp;if(menuVerExpText!=null)menuVerExpText.text=se+"/"+maxExp;if(menuHorUpdateText!=null)menuHorUpdateText.SetActive(se>=maxExp);if(menuVerUpdateText!=null)menuVerUpdateText.SetActive(se>=maxExp);UpdateMapNames();
    }
    private void FixedUpdate() {
        long now=RecoveredSaveRuntime.UnixSeconds();remainingSecondsToUpdate=86400L-(now%86400L);
    }

    private void UpdateMapNames(){var s=RecoveredSaveRuntime.Saves;var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.mapsConfig:null;if(cfg==null||cfg.maps==null)return;for(int i=0;i<gamemodeMapText.Length;i++){string text="";int idx=s.gamemodeMaps!=null&&i<s.gamemodeMaps.Length?s.gamemodeMaps[i]:-1;if(idx>=0&&idx<cfg.maps.Length){var m=cfg.maps[idx];string l=s.savedLanguage;text=l=="ru"?m.nameRU:l=="tr"?m.nameTR:l=="de"?m.nameDE:l=="es"?m.nameES:m.nameEN;if(string.IsNullOrEmpty(text))text=m.name;}if(gamemodeMapText[i]!=null)gamemodeMapText[i].text=text;}int sel=Mathf.Clamp((int)s.selectedGameMode,0,Mathf.Max(0,gamemodeMapText.Length-1));string chosen=gamemodeMapText!=null&&sel<gamemodeMapText.Length&&gamemodeMapText[sel]!=null?gamemodeMapText[sel].text:"";if(menuHorMapText!=null)menuHorMapText.text=chosen;if(menuVerMapText!=null)menuVerMapText.text=chosen;}

}
