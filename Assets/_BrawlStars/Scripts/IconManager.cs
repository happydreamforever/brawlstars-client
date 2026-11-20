// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/IconManager.cs
// Metadata type index: 7017, token: 0x02000105

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class IconManager : global::UnityEngine.MonoBehaviour
{
    public IconManager instance; // field token 0x04000865
    public UnityEngine.UI.Image[] avatarsInGame; // field token 0x04000866 // TypeTree recovered: vector
    public UnityEngine.Sprite[] achivableAvatars; // field token 0x04000867 // TypeTree recovered: vector
    public UnityEngine.Sprite[] brawlerAvatars; // field token 0x04000868 // TypeTree recovered: vector
    public UnityEngine.Transform brawlersHolder; // field token 0x04000869
    public AvatarsConfig avatarsConfig; // field token 0x0400086A // TypeTree recovered: PPtr<$AvatarsConfig>

    private void Awake() {

        instance = this;

        RecoveredSaveRuntime.Initialize();

        GetAvatarsFromConfig();

    }
    public void GetAvatarsFromConfig() {
        if (avatarsConfig == null) return;
        brawlerAvatars = avatarsConfig.brawlerAvatars ?? Array.Empty<Sprite>();
        var defaults = avatarsConfig.defaultAvatars ?? Array.Empty<Sprite>();
        var earned = avatarsConfig.achivableAvatars ?? Array.Empty<Sprite>();
        achivableAvatars = new Sprite[defaults.Length + earned.Length];
        Array.Copy(defaults,0,achivableAvatars,0,defaults.Length);
        Array.Copy(earned,0,achivableAvatars,defaults.Length,earned.Length);
    }
    public global::UnityEngine.Sprite GetIcon(int id, bool isBrawler) {
        if (isBrawler)
        {
            if (brawlerAvatars != null && id >= 0 && id < brawlerAvatars.Length) return brawlerAvatars[id];
        }
        else if (achivableAvatars != null && id >= 0 && id < achivableAvatars.Length) return achivableAvatars[id];
        return null;
    }
    public void UpdateAvatars(int id, bool isBrawler) {
        Sprite sprite = GetIcon(id,isBrawler);
        if (avatarsInGame != null) for (int i=0;i<avatarsInGame.Length;i++) if (avatarsInGame[i] != null) avatarsInGame[i].sprite = sprite;
    }

}
