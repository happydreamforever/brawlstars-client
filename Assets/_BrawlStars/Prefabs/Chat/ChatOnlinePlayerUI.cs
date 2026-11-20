// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Prefabs/Chat/ChatOnlinePlayerUI.cs
// Metadata type index: 6776, token: 0x02000014

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ChatOnlinePlayerUI : global::UnityEngine.MonoBehaviour
{
    public global::TMPro.TMP_Text playerNameText; // field token 0x040000A5
    public UnityEngine.UI.Image avatarImage; // field token 0x040000A6
    public AvatarsConfig avatarsConfig; // field token 0x040000A7

    public void Setup(string playerName, string colorHex, string avatarId) {

        if(playerNameText!=null){playerNameText.text=playerName??string.Empty;if(ColorUtility.TryParseHtmlString(colorHex,out var c))playerNameText.color=c;}if(avatarImage!=null&&int.TryParse(avatarId,out var id)){Sprite sp=null;if(avatarsConfig!=null){if(avatarsConfig.defaultAvatars!=null&&id>=0&&id<avatarsConfig.defaultAvatars.Length)sp=avatarsConfig.defaultAvatars[id];else if(avatarsConfig.achivableAvatars!=null&&id>=0&&id<avatarsConfig.achivableAvatars.Length)sp=avatarsConfig.achivableAvatars[id];}avatarImage.sprite=sp;}

    }

}
