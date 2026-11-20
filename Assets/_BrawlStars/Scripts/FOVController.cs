// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/FOVController.cs
// Metadata type index: 7013, token: 0x02000101

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class FOVController : global::UnityEngine.MonoBehaviour
{
    public Unity.Cinemachine.CinemachineCamera cam; // field token 0x04000827
    public Unity.Cinemachine.CinemachineFollow cinemachineFollow; // field token 0x04000828
    public global::UnityEngine.Vector2 screen; // field token 0x04000829
    public global::UnityEngine.Vector2 screenVertical; // field token 0x0400082A
    public global::UnityEngine.Vector2 screenHorizontal; // field token 0x0400082B
    public float fovVertical; // field token 0x0400082C
    public float fovHorizontal; // field token 0x0400082D
    public float fovMin; // field token 0x0400082E
    public float fovMax; // field token 0x0400082F
    public bool onlyMaxAndMin; // field token 0x04000830

    private void Start() { if(cam==null)cam=GetComponent<Unity.Cinemachine.CinemachineCamera>();if(cinemachineFollow==null)cinemachineFollow=GetComponent<Unity.Cinemachine.CinemachineFollow>();SetCamPos();SetFov(); }
    private void SetCamPos() { screen=new Vector2(Screen.width,Screen.height); }
    private void FixedUpdate() { if(screen.x!=Screen.width||screen.y!=Screen.height){SetCamPos();SetFov();} }
    private void SetFov() { if(cam==null)return;float aspect=Screen.height<=0?1f:(float)Screen.width/Screen.height;float t=Mathf.InverseLerp(screenVertical.x<=0?0.5f:screenVertical.x,screenHorizontal.x<=0?2f:screenHorizontal.x,aspect);float f=onlyMaxAndMin?(aspect>=1f?fovHorizontal:fovVertical):Mathf.Lerp(fovVertical,fovHorizontal,t);cam.Lens.FieldOfView=Mathf.Clamp(f,Mathf.Min(fovMin,fovMax),Mathf.Max(fovMin,fovMax)); }

}
