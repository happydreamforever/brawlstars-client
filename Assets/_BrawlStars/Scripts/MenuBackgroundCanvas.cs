// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/MenuBackgroundCanvas.cs
// Metadata type index: 7026, token: 0x0200010E

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class MenuBackgroundCanvas : global::UnityEngine.MonoBehaviour
{
    public MenuBackgroundCanvas Instance; // field token 0x0400088C
    public UnityEngine.GameObject id0defaultBack; // field token 0x0400088D
    public UnityEngine.GameObject id1openBrawler; // field token 0x0400088E

    private void Awake() {

        Instance=this;

    }
    private void Start() {
        SetBackground(0);
    }
    public void SetBackground(int id) {
        if(id0defaultBack!=null)id0defaultBack.SetActive(id==0);if(id1openBrawler!=null)id1openBrawler.SetActive(id==1);
    }

}
