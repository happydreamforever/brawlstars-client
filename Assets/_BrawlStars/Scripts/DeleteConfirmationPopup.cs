// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/DeleteConfirmationPopup.cs
// Metadata type index: 7008, token: 0x020000FC

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class DeleteConfirmationPopup : global::UnityEngine.MonoBehaviour
{
    public void OnConfirmButtonClick() {
        var s=UnityEngine.Object.FindFirstObjectByType<Settings>();if(s!=null)s.ConfirmClearSaveData();else RecoveredSaveRuntime.Reset();
    }
    public void OnCancelButtonClick() {
        var s=UnityEngine.Object.FindFirstObjectByType<Settings>();if(s!=null)s.CancelClearSaveData();else Destroy(gameObject);
    }

}
