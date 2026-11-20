// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/AvatarElementController.cs
// Metadata type index: 6981, token: 0x020000E1

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class AvatarElementController : global::UnityEngine.MonoBehaviour
{
    public int id; // field token 0x04000710
    public bool isBrawler; // field token 0x04000711
    public UnityEngine.GameObject choosed; // field token 0x04000712
    public UnityEngine.GameObject locked; // field token 0x04000713

    private void Awake() {

        RecoveredSaveRuntime.Initialize();

        CheckActive();

    }
    private void CheckActive() {
        var s=RecoveredSaveRuntime.Saves;
        bool selected=s.currentAvatar==id && s.isBrawlerAvatar==isBrawler;
        bool unlocked;
        if(isBrawler) unlocked=s.unlockBrawlers!=null && id>=0 && id<s.unlockBrawlers.Length && s.unlockBrawlers[id];
        else
        {
            var icons=UnityEngine.Object.FindFirstObjectByType<IconManager>(); int defaults=icons!=null&&icons.avatarsConfig!=null&&icons.avatarsConfig.defaultAvatars!=null?icons.avatarsConfig.defaultAvatars.Length:0;
            unlocked=id<defaults || (s.openedOtherAvatars!=null && id>=0 && id<s.openedOtherAvatars.Length && s.openedOtherAvatars[id]);
        }
        if(choosed!=null)choosed.SetActive(selected);
        if(locked!=null)locked.SetActive(!unlocked);
    }
    public void UpdateAvatar(int id, bool isBrawler) {
        this.id=id; this.isBrawler=isBrawler;
        var img=GetComponent<UnityEngine.UI.Image>(); var icons=UnityEngine.Object.FindFirstObjectByType<IconManager>();
        if(img!=null&&icons!=null)img.sprite=icons.GetIcon(id,isBrawler);
        CheckActive();
    }
    public void Choose() {
        if(locked!=null&&locked.activeSelf)return;
        SetAvatar();
    }
    public void SetAvatar() {
        var account=UnityEngine.Object.FindFirstObjectByType<AcountPanelController>();
        if(account!=null)account.SetAvatar(id,isBrawler);
        else { RecoveredSaveRuntime.Saves.currentAvatar=id;RecoveredSaveRuntime.Saves.isBrawlerAvatar=isBrawler;RecoveredSaveRuntime.Save(); }
        CheckActive();
    }

}
