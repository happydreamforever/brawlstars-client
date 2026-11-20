// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Initizialization.cs
// Metadata type index: 7018, token: 0x02000106

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Initizialization : global::UnityEngine.MonoBehaviour
{
    public AddressableSceneLoader addressableSceneLoader; // field token 0x0400086B
    public BrawlerPodium podium; // field token 0x0400086C

    private void Awake() {

        RecoveredSaveRuntime.Initialize();

    }
    private void Start() {
        if(addressableSceneLoader!=null)addressableSceneLoader.BeginPreparation();if(podium!=null){podium.LoadCurrentBrawler();OnFirstBrawlerReady();}else OnLoadingFailed("Brawler podium missing");
    }
    private void OnFirstBrawlerReady() {
        if(addressableSceneLoader!=null){addressableSceneLoader.SetPreparationProgress(1f);addressableSceneLoader.LoadScene();}
    }
    private void OnLoadingFailed(string error) {
        Debug.LogError(error);if(addressableSceneLoader!=null)addressableSceneLoader.ShowError(error);
    }
    private void OnDestroy() {
        UnsubscribeFromPodium();
    }
    private void UnsubscribeFromPodium() {
        // Reconstructed podium completion is synchronous/callback-based, so teardown is explicit:
        // release scene references to prevent destroyed menu objects from being retained.
        podium = null;
        addressableSceneLoader = null;
    }

}
