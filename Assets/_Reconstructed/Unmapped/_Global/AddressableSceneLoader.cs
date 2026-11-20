// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Metadata type index: 6793, token: 0x02000024

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class AddressableSceneLoader : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.UI.Slider progressSlider; // field token 0x04000101
    public TMPro.TextMeshProUGUI progressText; // field token 0x04000102
    public UnityEngine.GameObject loadingPanel; // field token 0x04000103
    public string sceneAddress; // field token 0x04000104
    public global::UnityEngine.SceneManagement.LoadSceneMode loadMode; // field token 0x04000105
    public float preparationWeight; // field token 0x04000106
    public float operationTimeoutSeconds; // field token 0x04000107
    public object loadHandle; // field token 0x04000108
    public bool isLoading; // field token 0x04000109
    public bool hasPreparationPhase; // field token 0x0400010A
    public float displayedProgress; // field token 0x0400010B

    public bool IsLoading { get { return isLoading; } }

    public void BeginPreparation()
    {
        hasPreparationPhase = true;
        displayedProgress = 0f;
        RecoveredClientBootstrap.ShowSceneTransition(sceneAddress);
        ShowLoadingPanel();
        UpdateProgressUI(0f);
    }
    public void SetPreparationProgress(float progress)
    {
        displayedProgress = Mathf.Clamp01(progress) * Mathf.Clamp01(preparationWeight);
        UpdateProgressUI(displayedProgress);
    }
    public void LoadingScene() { LoadScene(); }
    public void LoadScene()
    {
        if (isLoading || string.IsNullOrWhiteSpace(sceneAddress)) return;
        RecoveredClientBootstrap.ShowSceneTransition(sceneAddress);
        StartCoroutine(LoadSceneWithProgress());
    }
    public void ShowError(string details)
    {
        Debug.LogError("[Reconstructed AddressableSceneLoader] " + details);
        isLoading = false;
        if (progressText != null) progressText.text = details;
    }
    private global::System.Collections.IEnumerator LoadSceneWithProgress()
    {
        isLoading = true;
        ShowLoadingPanel();
        float baseProgress = hasPreparationPhase ? Mathf.Clamp01(preparationWeight) : 0f;
        string resolved = sceneAddress;
        for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;i++){string p=UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i);if(p.EndsWith("/"+sceneAddress+".unity", StringComparison.OrdinalIgnoreCase)){resolved=p;break;}}
        var operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(resolved, loadMode);
        if (operation == null) { ShowError("Unable to start scene load: " + sceneAddress); yield break; }
        operation.allowSceneActivation = true;
        float timeout = operationTimeoutSeconds > 0f ? operationTimeoutSeconds : 60f;
        while (!operation.isDone)
        {
            timeout -= Time.unscaledDeltaTime;
            float sceneProgress = Mathf.Clamp01(operation.progress / 0.9f);
            displayedProgress = Mathf.Lerp(baseProgress, 1f, sceneProgress);
            UpdateProgressUI(displayedProgress);
            if (timeout <= 0f) { ShowError("Scene load timed out: " + sceneAddress); yield break; }
            yield return null;
        }
        displayedProgress = 1f;
        UpdateProgressUI(1f);
        isLoading = false;
    }
    private void ShowLoadingPanel() { if (loadingPanel != null) loadingPanel.SetActive(true); }
    private void UpdateProgressUI(float progress)
    {
        progress = Mathf.Clamp01(progress);
        if (progressSlider != null) progressSlider.value = progress;
        if (progressText != null) progressText.text = Mathf.RoundToInt(progress * 100f) + "%";
    }

}
