// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/CandyEvent/Candy.cs
// Metadata type index: 6994, token: 0x020000EE

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Candy : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject visual; // field token 0x040007BE
    public UnityEngine.GameObject getEffect; // field token 0x040007BF

    private bool collected;
    private void Start() { collected=false;if(visual!=null)visual.SetActive(true);if(getEffect!=null)getEffect.SetActive(false); }
    private void OnTriggerEnter(global::UnityEngine.Collider other) { if(collected)return;var p=RecoveredConcreteRuntime.PersonFromCollider(other);if(p==null)return;collected=true;RecoveredSaveRuntime.Initialize();RecoveredSaveRuntime.Saves.eventStars++;RecoveredSaveRuntime.Save();if(visual!=null)visual.SetActive(false);if(getEffect!=null)getEffect.SetActive(true);Destroy(gameObject,1f); }
    private void OnTriggerExit(global::UnityEngine.Collider other) { if(collected&&getEffect!=null)getEffect.SetActive(false); }
    public void VisualActive() { collected=false;if(visual!=null)visual.SetActive(true);if(getEffect!=null)getEffect.SetActive(false); }

}
