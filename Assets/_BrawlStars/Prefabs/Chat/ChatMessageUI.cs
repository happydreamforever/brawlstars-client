// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Prefabs/Chat/ChatMessageUI.cs
// Metadata type index: 6775, token: 0x02000013

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ChatMessageUI : global::UnityEngine.MonoBehaviour
{
    public global::TMPro.TMP_Text nameText; // field token 0x040000A1
    public global::TMPro.TMP_Text cupsText; // field token 0x040000A2
    public global::UnityEngine.UI.Text messageText; // field token 0x040000A3
    public UnityEngine.UI.Image avatarSp; // field token 0x040000A4

    public void Setup(string playerName, string message, int cups, int idAvatar, int isBrawler) {

        if(nameText!=null)nameText.text=playerName??string.Empty;if(messageText!=null)messageText.text=message??string.Empty;if(cupsText!=null)cupsText.text=cups.ToString();var icons=UnityEngine.Object.FindFirstObjectByType<IconManager>();if(avatarSp!=null&&icons!=null)avatarSp.sprite=icons.GetIcon(idAvatar,isBrawler!=0);

    }

}
