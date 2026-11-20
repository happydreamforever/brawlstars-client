// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/GameplayUIController.cs
// Metadata type index: 6902, token: 0x02000090

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameplayUIController : global::UnityEngine.MonoBehaviour
{
    public GameplayUIController Instance; // field token 0x04000471
    public UnityEngine.GameObject spawnScreen; // field token 0x04000472
    public TMPro.TextMeshProUGUI spawnTimer; // field token 0x04000473
    public KillPanelUI[] killTeamPanels; // field token 0x04000474 // TypeTree recovered: KillPanelUI
    public KillPanelUI[] killEnemyPanels; // field token 0x04000475 // TypeTree recovered: KillPanelUI

    private Coroutine spawnCountdown;
    public void KillPanelAppear(bool enemy, PersonController killer, PersonController deadPlayer) { var arr=enemy?killEnemyPanels:killTeamPanels;if(arr==null||arr.Length==0)return;int idx=0;for(int i=0;i<arr.Length;i++)if(arr[i].gameObject!=null&&!arr[i].gameObject.activeSelf){idx=i;break;}var p=arr[idx];if(p.gameObject!=null)p.gameObject.SetActive(true);if(killer!=null){if(p.killerAvatar!=null)p.killerAvatar.sprite=killer.brawlerStruct.avatar;if(p.killerName!=null)p.killerName.text=killer.brawlerStruct.name;}if(deadPlayer!=null){if(p.deadPlayerAvatar!=null)p.deadPlayerAvatar.sprite=deadPlayer.brawlerStruct.avatar;if(p.deadPlayerName!=null)p.deadPlayerName.text=deadPlayer.brawlerStruct.name;} }
    public void StartSpawnTimer() { StopSpawnTimer(); if(spawnScreen!=null)spawnScreen.SetActive(true);spawnCountdown=StartCoroutine(SpawnCountdown()); }
    private IEnumerator SpawnCountdown(){for(int i=3;i>0;i--){if(spawnTimer!=null)spawnTimer.text=i.ToString();yield return new WaitForSeconds(1f);}if(spawnTimer!=null)spawnTimer.text="";DissapearsSpawnTimer();spawnCountdown=null;}
    public void StopSpawnTimer() { if(spawnCountdown!=null){StopCoroutine(spawnCountdown);spawnCountdown=null;} }
    public void DissapearsSpawnTimer() { if(spawnScreen!=null)spawnScreen.SetActive(false);if(spawnTimer!=null)spawnTimer.text=""; }
    private void Awake() { if(spawnScreen!=null)spawnScreen.SetActive(false); if(killTeamPanels!=null)for(int i=0;i<killTeamPanels.Length;i++)if(killTeamPanels[i].gameObject!=null)killTeamPanels[i].gameObject.SetActive(false);if(killEnemyPanels!=null)for(int i=0;i<killEnemyPanels.Length;i++)if(killEnemyPanels[i].gameObject!=null)killEnemyPanels[i].gameObject.SetActive(false); }

    [System.Serializable]
    public struct KillPanelUI
    {
        public UnityEngine.GameObject gameObject;
        public UnityEngine.UI.Image killerAvatar;
        public object killerAvatarRectTransform;
        public TMPro.TextMeshProUGUI killerName;
        public UnityEngine.UI.Image deadPlayerAvatar;
        public object deadPlayerAvatarRectTransform;
        public TMPro.TextMeshProUGUI deadPlayerName;
    }
}
