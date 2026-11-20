// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/LeaderboardPanelController.cs
// Metadata type index: 7021, token: 0x02000108

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class LeaderboardPanelController : global::UnityEngine.MonoBehaviour
{
    public LeaderboardPanelController instance; // field token 0x0400086F
    public global::YG.LeaderboardYG[] leaderboards; // field token 0x04000870 // TypeTree recovered: vector
    public UnityEngine.Transform tableDiactiveHolder; // field token 0x04000871
    public UnityEngine.Transform tableActiveHolder; // field token 0x04000872
    public TMPro.TextMeshProUGUI[] count; // field token 0x04000873 // TypeTree recovered: vector
    public global::UnityEngine.Color colorTextCups; // field token 0x04000874
    public global::UnityEngine.Color colorTextCoins; // field token 0x04000875
    public global::UnityEngine.Color colorTextGems; // field token 0x04000876
    public global::UnityEngine.Color colorTextAds; // field token 0x04000877
    public TMPro.TextMeshProUGUI[] namePlayer; // field token 0x04000878 // TypeTree recovered: vector
    public TMPro.TextMeshProUGUI[] playerId; // field token 0x04000879 // TypeTree recovered: vector
    public PlayerRank[] playerRanks; // field token 0x0400087A // TypeTree recovered: PlayerRank

    private void Awake() { instance=this;RecoveredSaveRuntime.Initialize(); }
    private void Start() { GetLeaderboards(); }
    public void GetLeaderboards() { var s=RecoveredSaveRuntime.Saves;int[] vals={s.cups,s.currencyAmount!=null&&s.currencyAmount.Length>0?s.currencyAmount[0]:0,s.currencyAmount!=null&&s.currencyAmount.Length>1?s.currencyAmount[1]:0,s.countAds};for(int i=0;i<count.Length;i++)if(count[i]!=null)count[i].text=(i<vals.Length?vals[i]:0).ToString();for(int i=0;i<namePlayer.Length;i++)if(namePlayer[i]!=null)namePlayer[i].text=i==0?s.name:"-";for(int i=0;i<playerId.Length;i++)if(playerId[i]!=null)playerId[i].text=i==0?"local-0001":"";if(playerRanks!=null)for(int i=0;i<playerRanks.Length;i++)if(playerRanks[i].rank!=null)playerRanks[i].rank.text="1"; }
    public void SetPlayerRank(string nameLB, string rank) { if(playerRanks==null)return;for(int i=0;i<playerRanks.Length;i++)if(string.Equals(playerRanks[i].nameLeeaderboard,nameLB,StringComparison.OrdinalIgnoreCase)&&playerRanks[i].rank!=null)playerRanks[i].rank.text=rank??"-"; }
    public void SetTable(string name) { if(leaderboards!=null)for(int i=0;i<leaderboards.Length;i++)if(leaderboards[i]!=null)leaderboards[i].gameObject.SetActive(string.IsNullOrEmpty(name)||leaderboards[i].gameObject.name.IndexOf(name,StringComparison.OrdinalIgnoreCase)>=0);if(tableDiactiveHolder!=null)tableDiactiveHolder.gameObject.SetActive(false);if(tableActiveHolder!=null)tableActiveHolder.gameObject.SetActive(true);GetLeaderboards(); }


    [System.Serializable]
    public struct PlayerRank
    {
        public string nameLeeaderboard;
        public TMPro.TextMeshProUGUI rank;
    }
}
