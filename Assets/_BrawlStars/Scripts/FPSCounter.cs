// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/FPSCounter.cs
// Metadata type index: 7014, token: 0x02000102

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class FPSCounter : global::UnityEngine.MonoBehaviour
{
    public float deltaTime; // field token 0x04000831
    public global::UnityEngine.GUIStyle style; // field token 0x04000832

    private void Start() {

        deltaTime=0f;if(style==null)style=new GUIStyle();

    }
    private void Update() {
        deltaTime += (Time.unscaledDeltaTime-deltaTime)*0.1f;
    }
    private void OnGUI() {
        float ms=deltaTime*1000f;float fps=deltaTime>0f?1f/deltaTime:0f;
        if(style==null)style=new GUIStyle(GUI.skin.label);
        GUI.Label(new Rect(10,10,220,30),string.Format("{0:0.0} ms ({1:0} FPS)",ms,fps),style);
    }

}
