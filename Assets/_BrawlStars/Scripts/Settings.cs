// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Settings.cs
// Metadata type index: 7048, token: 0x02000124

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Settings : global::UnityEngine.MonoBehaviour
{
    public Settings Instance; // field token 0x040009B5
    public UnityEngine.GameObject musicOn; // field token 0x040009B6
    public UnityEngine.GameObject musicOff; // field token 0x040009B7
    public UnityEngine.GameObject soundsOn; // field token 0x040009B8
    public UnityEngine.GameObject soundOff; // field token 0x040009B9
    public UnityEngine.GameObject noAdsButton; // field token 0x040009BA
    public UnityEngine.GameObject noAdsHorButton; // field token 0x040009BB
    public UnityEngine.RectTransform noAdsHorButtonRectTranform; // field token 0x040009BC
    public UnityEngine.GameObject reviewButton; // field token 0x040009BD
    public float screenCoef; // field token 0x040009BE
    public UnityEngine.GameObject menuCanvas; // field token 0x040009BF
    public AddressableSceneLoader addressableGameplaySceneLoader; // field token 0x040009C0
    public AddressableSceneLoader addressableMenuSceneLoader; // field token 0x040009C1
    public UnityEngine.GameObject deleteConfirmationPopup; // field token 0x040009C2
    public UnityEngine.Canvas uiCanvas; // field token 0x040009C3
    public bool isLoading; // field token 0x040009C4
    public UnityEngine.GameObject currentPopupInstance; // field token 0x040009C5
    public int limit; // field token 0x040009C6

    private void Awake() {

        Instance = this;

        RecoveredSaveRuntime.Initialize();

        AudioController.Initialize();

    }
    private void Start() {
        var s = RecoveredSaveRuntime.Saves;
        if (musicOn != null) musicOn.SetActive(s.music);
        if (musicOff != null) musicOff.SetActive(!s.music);
        if (soundsOn != null) soundsOn.SetActive(s.sounds);
        if (soundOff != null) soundOff.SetActive(!s.sounds);
        AudioController.SetMusicVolume(s.music ? 1f : 0f);
        AudioController.SetSFXVolume(s.sounds ? 1f : 0f);
        SetAdsButton();
        AudioController.PlayBackgroundMusic(AudioController.BackgroundMusic.MainMenu);
    }
    private void OnDisable() {
        RecoveredSaveRuntime.Save();
    }
    private void OnDestroy() {
        UnsubscribeFromGameplayPreparation();
    }
    private void Update() {
        isLoading = (addressableGameplaySceneLoader != null && addressableGameplaySceneLoader.IsLoading) ||
                    (addressableMenuSceneLoader != null && addressableMenuSceneLoader.IsLoading);
    }
    private void FixedUpdate() {
        if (noAdsHorButtonRectTranform != null && screenCoef > 0f)
            noAdsHorButtonRectTranform.localScale = Vector3.one * Mathf.Clamp(screenCoef, 0.5f, 2f);
    }
    public void CheckSticksOff() {
        if (isLoading && menuCanvas != null) menuCanvas.SetActive(false);
    }
    public void SetAdsButton() {
        RecoveredSaveRuntime.Initialize();
        RecoveredSaveRuntime.Saves.noAds = true;
        RecoveredSaveRuntime.Save();

        // The recovered client is offline-only.  Remove both ad purchase variants
        // instead of leaving an unusable monetisation panel in the menu hierarchy.
        var portraitButton = noAdsButton;
        var landscapeButton = noAdsHorButton;
        noAdsButton = null;
        noAdsHorButton = null;
        noAdsHorButtonRectTranform = null;
        if (portraitButton != null) {
            portraitButton.SetActive(false);
            Destroy(portraitButton);
        }
        if (landscapeButton != null && landscapeButton != portraitButton) {
            landscapeButton.SetActive(false);
            Destroy(landscapeButton);
        }
    }
    public void OnMusic() {
        RecoveredSaveRuntime.Saves.music = true;
        RecoveredSaveRuntime.Save();
        if (musicOn != null) musicOn.SetActive(true);
        if (musicOff != null) musicOff.SetActive(false);
        AudioController.SetMusicVolume(1f);
        AudioController.PlayBackgroundMusic(AudioController.BackgroundMusic.MainMenu);
    }
    public void OffMusic() {
        RecoveredSaveRuntime.Saves.music = false;
        RecoveredSaveRuntime.Save();
        if (musicOn != null) musicOn.SetActive(false);
        if (musicOff != null) musicOff.SetActive(true);
        AudioController.SetMusicVolume(0f);
    }
    public void OnSounds() {
        RecoveredSaveRuntime.Saves.sounds = true;
        RecoveredSaveRuntime.Save();
        if (soundsOn != null) soundsOn.SetActive(true);
        if (soundOff != null) soundOff.SetActive(false);
        AudioController.SetSFXVolume(1f);
    }
    public void OffSounds() {
        RecoveredSaveRuntime.Saves.sounds = false;
        RecoveredSaveRuntime.Save();
        if (soundsOn != null) soundsOn.SetActive(false);
        if (soundOff != null) soundOff.SetActive(true);
        AudioController.SetSFXVolume(0f);
    }
    public void GoToGameplay() {
        if (isLoading) return;
        RecoveredSaveRuntime.Save();
        isLoading = true;
        if (menuCanvas != null) menuCanvas.SetActive(false);
        if (addressableGameplaySceneLoader != null) addressableGameplaySceneLoader.LoadScene();
        else isLoading = false;
    }
    private void OnGameplayBrawlersReady() {
        if (addressableGameplaySceneLoader != null) addressableGameplaySceneLoader.SetPreparationProgress(1f);
    }
    private void OnGameplayPreparationFailed(string error) {
        isLoading = false;
        if (menuCanvas != null) menuCanvas.SetActive(true);
        Debug.LogError("Gameplay preparation failed: " + error);
    }
    private void UnsubscribeFromGameplayPreparation() {
        isLoading = false;
    }
    public void RefreshScene() {
        RecoveredSaveRuntime.Save();
        var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (active.IsValid()) UnityEngine.SceneManagement.SceneManager.LoadScene(active.name);
    }
    public void ClearSaveData() {
        if (currentPopupInstance != null) Destroy(currentPopupInstance);
        if (deleteConfirmationPopup != null)
        {
            Transform parent = uiCanvas != null ? uiCanvas.transform : transform;
            currentPopupInstance = Instantiate(deleteConfirmationPopup, parent);
        }
    }
    public void ConfirmClearSaveData() {
        RecoveredSaveRuntime.Reset();
        ClosePopup();
        RefreshScene();
    }
    private void ClosePopup() {
        if (currentPopupInstance != null) Destroy(currentPopupInstance);
        currentPopupInstance = null;
    }
    public void CancelClearSaveData() {
        ClosePopup();
    }
    public void GoToTG() {
        Application.OpenURL("https://t.me/BrawlStarsik3D");
    }
    public void GoToMax() {
        // No MAX URL is present in the recovered client string table; keep the button local instead of inventing a destination.
        Debug.Log("MAX community URL is not embedded in this client build.");
    }
    public void GoToVK() {
        Application.OpenURL("https://vk.com/brawlstarsik3d");
    }
    public void SetGameMode(int index) {
        RecoveredSaveRuntime.Initialize();
        if (Enum.IsDefined(typeof(GameMode), index)) RecoveredSaveRuntime.Saves.selectedGameMode = (GameMode)index;
        RecoveredSaveRuntime.Save();
    }
    public void GetRewardForReward() {
        RecoveredRewardRuntime.Grant(BoxController.TypeReward.Gems, 1);
    }

}
