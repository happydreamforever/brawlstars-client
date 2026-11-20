// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Configs/AudioConfig.cs
// Metadata type index: 6849, token: 0x0200005A

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class AudioConfig : global::UnityEngine.ScriptableObject
{
    public Music[] music; // field token 0x040002F9 // TypeTree recovered: Music
    public Sound[] sounds; // field token 0x040002FA // TypeTree recovered: Sound
    public BrawlerSounds[] brawlerSounds; // field token 0x040002FB // TypeTree recovered: BrawlerSounds



    [System.Serializable]
    public struct Sound
    {
        public AudioController.Sounds sound;
        public UnityEngine.AudioClip clip;
        public float volume;
    }

    [System.Serializable]
    public struct Music
    {
        public AudioController.BackgroundMusic music;
        public UnityEngine.AudioClip clip;
    }

    [System.Serializable]
    public struct BrawlerSounds
    {
        public BrawlersConfig.Brawler brawler;
        public UnityEngine.AudioClip clipShot;
        public float volumeShot;
        public UnityEngine.AudioClip clipReload;
        public float volumeReload;
        public UnityEngine.AudioClip clipHit;
        public float volumeHit;
        public UnityEngine.AudioClip clipDie;
        public float volumeDie;
    }
}
