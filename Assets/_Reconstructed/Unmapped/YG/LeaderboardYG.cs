// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7141, token: 0x0200017F

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class LeaderboardYG : global::UnityEngine.MonoBehaviour
    {
        public string nameLB; // field token 0x04000C63
        public int maxQuantityPlayers; // field token 0x04000C64
        public int quantityTop; // field token 0x04000C65
        public int quantityAround; // field token 0x04000C66
        public global::YG.LeaderboardYG.UpdateLBMethod updateLBMethod; // field token 0x04000C67
        public object entriesText; // field token 0x04000C68
        public bool advanced; // field token 0x04000C69
        public UnityEngine.Transform rootSpawnPlayersData; // field token 0x04000C6A
        public UnityEngine.GameObject playerDataPrefab; // field token 0x04000C6B
        public global::YG.LeaderboardYG.PlayerPhoto playerPhoto; // field token 0x04000C6C
        public UnityEngine.Sprite isHiddenPlayerPhoto; // field token 0x04000C6D
        public bool timeTypeConvert; // field token 0x04000C6E
        public int decimalSize; // field token 0x04000C6F
        public object onUpdateData; // field token 0x04000C70
        public object players; // field token 0x04000C71

        private void OnEnable() { if (updateLBMethod == UpdateLBMethod.OnEnable) UpdateLB(); }
        private void OnDisable() { DestroyLBList(); }
        private void Start() { if (updateLBMethod == UpdateLBMethod.Start) UpdateLB(); }
        private void OnUpdateLB(global::YG.Utils.LB.LBData lbData) { players = lbData == null ? null : lbData.players; RecoveredConcreteRuntime.InvokeEvent(onUpdateData, lbData); }
        private void DestroyLBList() { if (rootSpawnPlayersData != null) RecoveredConcreteRuntime.DestroyChildren(rootSpawnPlayersData); }
        private void SpawnPlayersList(global::YG.Utils.LB.LBData lb) { DestroyLBList(); OnUpdateLB(lb); }
        public void UpdateLB() { int score = RecoveredPlatformRuntime.GetLeaderboardScore(nameLB); var lb = new global::YG.Utils.LB.LBData { technoName = nameLB, entries = "[]", type = "number", currentPlayer = new global::YG.Utils.LB.LBCurrentPlayerData { rank = 1, score = score, extraData = string.Empty } }; SpawnPlayersList(lb); }
        public void SetLeaderboard(int score) { RecoveredPlatformRuntime.SetLeaderboard(nameLB, score); UpdateLB(); }
        public void SetLBTimeConvert(float score) { SetLeaderboard(Mathf.RoundToInt(score * Mathf.Pow(10f, decimalSize))); }
        public string TimeTypeConvert(int score) { return global::YG.Utils.LB.LBMethods.TimeTypeConvertStatic(score, decimalSize); }


        public enum UpdateLBMethod
        {
            Start = 0,
            OnEnable = 1,
            DoNotUpdate = 2
        }

        public enum PlayerPhoto
        {
            NonePhoto = 0,
            Small = 1,
            Medium = 2,
            Large = 3
        }
    }
}
