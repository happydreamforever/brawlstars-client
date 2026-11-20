// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/RewardCardHolder.cs
// Metadata type index: 7046, token: 0x02000122

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class RewardCardHolder : global::UnityEngine.MonoBehaviour
{
    public TMPro.TextMeshProUGUI count; // field token 0x040009AE
    public UnityEngine.UI.Image avatar; // field token 0x040009AF
    public UnityEngine.GameObject skinLock; // field token 0x040009B0

    public void Set(string count, object avatar, bool skinLock) {

        if(count!=null)this.count.text=count??string.Empty;

        if(this.avatar!=null)this.avatar.sprite=avatar as Sprite;

        if(this.skinLock!=null)this.skinLock.SetActive(skinLock);

    }

}
