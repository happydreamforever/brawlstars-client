// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Audio.cs
// Metadata type index: 6980, token: 0x020000E0

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Audio : global::UnityEngine.MonoBehaviour
{
    private void Start() { AudioController.Initialize(); }
    public static void AudioPlayButtonSound() { AudioController.PlaySound(AudioController.Sounds.buttonSound); }
    public static void AudioPlayGameplayButtonSound() { AudioController.PlaySound(AudioController.Sounds.buttonGameplaySound); }

}
