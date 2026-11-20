// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/RenderScaleController.cs
// Metadata type index: 7044, token: 0x02000120

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class RenderScaleController : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.UI.Slider slider; // field token 0x040009A7
    public global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset asset; // field token 0x040009A8
    public float desktopRenderScale; // field token 0x040009A9
    public float tabletRenderScale; // field token 0x040009AA
    public float tvRenderScale; // field token 0x040009AB
    public float mobileRenderScale; // field token 0x040009AC

    private void Start() {

        RecoveredSaveRuntime.Initialize();

        float value=RecoveredSaveRuntime.Saves.renderScale>0f?RecoveredSaveRuntime.Saves.renderScale:1f;

        if(slider!=null)slider.value=value;

        SetSliderRender();

    }
    public void SetSliderRender() {
        float value=slider!=null?slider.value:1f;
        value=Mathf.Clamp(value,0.5f,2f);
        if(asset!=null)asset.renderScale=value;
        RecoveredSaveRuntime.Saves.renderScale=value;
        RecoveredSaveRuntime.Save();
    }

}
