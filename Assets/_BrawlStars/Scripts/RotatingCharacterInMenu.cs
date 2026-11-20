// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/RotatingCharacterInMenu.cs
// Metadata type index: 7047, token: 0x02000123

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public partial class RotatingCharacterInMenu : global::UnityEngine.MonoBehaviour,
    global::UnityEngine.EventSystems.IPointerDownHandler,
    global::UnityEngine.EventSystems.IBeginDragHandler,
    global::UnityEngine.EventSystems.IDragHandler,
    global::UnityEngine.EventSystems.IPointerUpHandler
{
    public float xStart; // field token 0x040009B1
    public float coef; // field token 0x040009B2
    public UnityEngine.Vector3 startRotation; // field token 0x040009B3
    public global::UnityEngine.Events.UnityEvent unityAction; // field token 0x040009B4

    private BrawlerPodium podium;

    private void Awake() {

        startRotation=transform.localEulerAngles;podium=FindFirstObjectByType<BrawlerPodium>();

    }
    public void StartRotate() {
        xStart=Input.mousePosition.x;if(podium==null)podium=FindFirstObjectByType<BrawlerPodium>();if(podium!=null){podium.BeginCharacterRotation(xStart);return;}startRotation=transform.localEulerAngles;
    }
    public void Rotate() {
        if(podium!=null){podium.RotateCharacter(Input.mousePosition.x);return;}float dx=Input.mousePosition.x-xStart;transform.localEulerAngles=startRotation+Vector3.up*dx*(Mathf.Approximately(coef,0f)?.6f:coef);
    }
    public void Tap() {
        if(unityAction!=null)unityAction.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData) {
        if(eventData==null)return;xStart=eventData.position.x;if(podium==null)podium=FindFirstObjectByType<BrawlerPodium>();if(podium!=null)podium.BeginCharacterRotation(xStart);else startRotation=transform.localEulerAngles;
    }
    public void OnBeginDrag(PointerEventData eventData) {
        OnPointerDown(eventData);
    }
    public void OnDrag(PointerEventData eventData) {
        if(eventData==null)return;if(podium!=null)podium.RotateCharacter(eventData.position.x);else{float dx=eventData.position.x-xStart;transform.localEulerAngles=startRotation+Vector3.up*dx*(Mathf.Approximately(coef,0f)?.6f:coef);}
    }
    public void OnPointerUp(PointerEventData eventData) {
        if(podium!=null)podium.EndCharacterRotation();
    }

}
