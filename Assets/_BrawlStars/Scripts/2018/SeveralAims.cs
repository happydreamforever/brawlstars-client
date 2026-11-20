// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/SeveralAims.cs
// Metadata type index: 6957, token: 0x020000C8

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class SeveralAims : global::UnityEngine.MonoBehaviour
{
    public Aim[] aims; // field token 0x04000680 // TypeTree recovered: Aim
    public int indexAim; // field token 0x04000681

    public void OnEnable() { ResetIndex(); SetTrueAim(); }
    private void SetTrueAim()
    {
        if (aims == null || aims.Length == 0) return;
        indexAim = Mathf.Clamp(indexAim, 0, aims.Length - 1);
        for (int i = 0; i < aims.Length; i++) if (aims[i].gameObject != null) aims[i].gameObject.SetActive(i == indexAim);
    }
    private void Update() { if (aims != null && aims.Length > 0) indexAim = Mathf.Clamp(indexAim, 0, aims.Length - 1); }
    public float GetScaleX() { return aims != null && aims.Length > 0 ? aims[Mathf.Clamp(indexAim,0,aims.Length-1)].scaleXAim : 1f; }
    public bool GetFixX() { return aims != null && aims.Length > 0 && aims[Mathf.Clamp(indexAim,0,aims.Length-1)].fixXAim; }
    public float GetScaleY() { return aims != null && aims.Length > 0 ? aims[Mathf.Clamp(indexAim,0,aims.Length-1)].scaleYAim : 1f; }
    public void AddIndex()
    {
        if (aims == null || aims.Length == 0) return;
        indexAim = (indexAim + 1) % aims.Length;
        SetTrueAim();
    }
    public void ResetIndex() { indexAim = 0; SetTrueAim(); }


    [System.Serializable]
    public struct Aim
    {
        public UnityEngine.GameObject gameObject;
        public float scaleXAim;
        public bool fixXAim;
        public float scaleYAim;
    }
}
