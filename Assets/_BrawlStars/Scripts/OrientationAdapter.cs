// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/OrientationAdapter.cs
// Metadata type index: 7036, token: 0x02000118

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class OrientationAdapter : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.UI.GridLayoutGroup gridLayoutGroup; // field token 0x04000911
    public global::UnityEngine.Events.UnityEvent verticalEvents; // field token 0x04000912
    public UnityEngine.Vector3 verticalScale; // field token 0x04000913
    public int verticalGridConstraintCount; // field token 0x04000914
    public global::UnityEngine.Events.UnityEvent horizontalEvents; // field token 0x04000915
    public UnityEngine.Vector3 horizontalScale; // field token 0x04000916
    public int horizontalGridConstraintCount; // field token 0x04000917
    public bool isVertical; // field token 0x04000918

    private void OnEnable() {

        SetOrientation();

    }
    private void FixedUpdate() {
        bool vertical=Screen.height>=Screen.width;
        if(vertical!=isVertical)SetOrientation();
    }
    private void SetOrientation() {
        isVertical=Screen.height>=Screen.width;
        transform.localScale=isVertical?verticalScale:horizontalScale;
        if(gridLayoutGroup!=null)gridLayoutGroup.constraintCount=Mathf.Max(1,isVertical?verticalGridConstraintCount:horizontalGridConstraintCount);
        if(isVertical){if(verticalEvents!=null)verticalEvents.Invoke();}else{if(horizontalEvents!=null)horizontalEvents.Invoke();}
    }

}
