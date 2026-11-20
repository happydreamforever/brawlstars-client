// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/PositionDependScreen.cs
// Metadata type index: 7042, token: 0x0200011E

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PositionDependScreen : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.Vector2 screen; // field token 0x040009A0
    public global::UnityEngine.Vector2 screenVertical; // field token 0x040009A1
    public global::UnityEngine.Vector2 screenHorizontal; // field token 0x040009A2
    public UnityEngine.Vector3 posVertical; // field token 0x040009A3
    public UnityEngine.Vector3 posHorizontal; // field token 0x040009A4
    public global::UnityEngine.Vector2 lastScreen; // field token 0x040009A5

    private void Start() {

        lastScreen=new Vector2(Screen.width,Screen.height);SetPos();

    }
    private void FixedUpdate() {
        screen=new Vector2(Screen.width,Screen.height);if(screen!=lastScreen){lastScreen=screen;SetPos();}
    }
    private void SetPos() {
        bool vertical=Screen.height>=Screen.width;transform.localPosition=vertical?posVertical:posHorizontal;
    }

}
