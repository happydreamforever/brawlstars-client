// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Metrica.cs
// Metadata type index: 7027, token: 0x0200010F

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Metrica : global::UnityEngine.MonoBehaviour
{
    public Metrica Instance; // field token 0x0400088F

    private void Awake() {

        Instance=this;

    }
    public void Send(string id) {
        Debug.Log("[Metrica] "+id);
    }
    public void LevelCompleteSend(string name) {
        Send("level_complete:"+name);
    }
    public void LevelStartSend(string name) {
        Send("level_start:"+name);
    }
    public void LevelFailSend(string name) {
        Send("level_fail:"+name);
    }
    public void GetBrawlerSend(string name) {
        Send("get_brawler:"+name);
    }

}
