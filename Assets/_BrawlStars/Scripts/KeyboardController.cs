// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/KeyboardController.cs
// Metadata type index: 7019, token: 0x02000107

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class KeyboardController : global::UnityEngine.MonoBehaviour
{
    public string inputText; // field token 0x0400086D
    public global::UnityEngine.TouchScreenKeyboard keyboard; // field token 0x0400086E

    public void Open() {

        keyboard=TouchScreenKeyboard.Open(inputText??string.Empty,TouchScreenKeyboardType.Default);

    }
    public void Close() {
        if(keyboard!=null){inputText=keyboard.text;keyboard.active=false;}keyboard=null;
    }

}
