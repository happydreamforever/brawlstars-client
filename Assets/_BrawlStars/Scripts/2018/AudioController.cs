// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/AudioController.cs
// Metadata type index: 6810, token: 0x0200002D

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class AudioController : global::UnityEngine.MonoBehaviour
{
    public object musicSource; // field token 0x04000160
    public object sfxSource; // field token 0x04000161
    public bool isInitialized; // field token 0x04000162

    private static AudioController runtimeInstance;
    private AudioSource MusicSource { get { return musicSource as AudioSource; } }
    private AudioSource SfxSource { get { return sfxSource as AudioSource; } }

    public static void Initialize()
    {
        if (runtimeInstance != null && runtimeInstance.isInitialized) return;
        runtimeInstance = UnityEngine.Object.FindFirstObjectByType<AudioController>();
        if (runtimeInstance == null) runtimeInstance = new GameObject("AudioController").AddComponent<AudioController>();
        runtimeInstance.Awake();
    }
    private void Awake()
    {
        if (runtimeInstance != null && runtimeInstance != this) return;
        runtimeInstance=this;
        var sources=GetComponents<AudioSource>();
        AudioSource music=sources.Length>0?sources[0]:gameObject.AddComponent<AudioSource>();
        AudioSource sfx=sources.Length>1?sources[1]:gameObject.AddComponent<AudioSource>();
        music.loop=true; music.playOnAwake=false; sfx.loop=false; sfx.playOnAwake=false;
        musicSource=music; sfxSource=sfx; isInitialized=true;
        RecoveredSaveRuntime.Initialize();
        music.mute=!RecoveredSaveRuntime.Saves.music; sfx.mute=!RecoveredSaveRuntime.Saves.sounds;
    }
    public static void PlaySound(AudioController.Sounds sound)
    {
        Initialize(); var clip=GetAudioClip(sound); if(clip==null || runtimeInstance.SfxSource==null)return;
        runtimeInstance.SfxSource.PlayOneShot(clip,GetVolumeSound(sound));
    }
    public static void PlayBackgroundMusic(AudioController.BackgroundMusic music)
    {
        Initialize(); var clip=GetMusicClip(music); var src=runtimeInstance.MusicSource; if(src==null||clip==null)return;
        if(src.clip!=clip){src.clip=clip;src.loop=true;} if(!src.isPlaying)src.Play();
    }
    public static void StopMusic() { Initialize(); if(runtimeInstance.MusicSource!=null)runtimeInstance.MusicSource.Stop(); }
    public static void PauseMusic() { Initialize(); if(runtimeInstance.MusicSource!=null)runtimeInstance.MusicSource.Pause(); }
    public static void ResumeMusic() { Initialize(); if(runtimeInstance.MusicSource!=null)runtimeInstance.MusicSource.UnPause(); }
    public static void SetMusicVolume(float volume) { Initialize(); if(runtimeInstance.MusicSource!=null)runtimeInstance.MusicSource.volume=Mathf.Clamp01(volume); }
    public static void SetSFXVolume(float volume) { Initialize(); if(runtimeInstance.SfxSource!=null)runtimeInstance.SfxSource.volume=Mathf.Clamp01(volume); }
    private static global::UnityEngine.AudioClip GetAudioClip(AudioController.Sounds sound)
    {
        var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.audioConfig:null;
        if(cfg!=null && cfg.sounds!=null)for(int i=0;i<cfg.sounds.Length;i++)if(cfg.sounds[i].sound==sound)return cfg.sounds[i].clip;
        return Resources.Load<AudioClip>("RecoveredAudio/"+RecoveredAudioNames.SoundName((int)sound));
    }
    private static float GetVolumeSound(AudioController.Sounds sound)
    {
        var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.audioConfig:null;
        if(cfg!=null && cfg.sounds!=null)for(int i=0;i<cfg.sounds.Length;i++)if(cfg.sounds[i].sound==sound)return cfg.sounds[i].volume;
        return 1f;
    }
    private static global::UnityEngine.AudioClip GetMusicClip(AudioController.BackgroundMusic music)
    {
        var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.audioConfig:null;
        if(cfg!=null && cfg.music!=null)for(int i=0;i<cfg.music.Length;i++)if(cfg.music[i].music==music)return cfg.music[i].clip;
        return Resources.Load<AudioClip>("RecoveredAudio/"+RecoveredAudioNames.MusicName((int)music));
    }
    private static AudioConfig.BrawlerSounds? GetBrawlerAudio(BrawlersConfig.Brawler b)
    {
        var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.audioConfig:null;
        if(cfg!=null && cfg.brawlerSounds!=null)for(int i=0;i<cfg.brawlerSounds.Length;i++)if(cfg.brawlerSounds[i].brawler==b)return cfg.brawlerSounds[i];
        return null;
    }
    public static void PlayShot(PersonController brawler, bool enemy)
    {
        if(brawler==null)return; Initialize(); var a=GetBrawlerAudio(brawler.brawlerStruct.brawler); if(!a.HasValue||a.Value.clipShot==null)return; runtimeInstance.SfxSource.PlayOneShot(a.Value.clipShot,a.Value.volumeShot);
    }
    public static void PlayReload(object brawler)
    {
        var p=brawler as PersonController; if(p==null)return; Initialize(); var a=GetBrawlerAudio(p.brawlerStruct.brawler); if(a.HasValue&&a.Value.clipReload!=null)runtimeInstance.SfxSource.PlayOneShot(a.Value.clipReload,a.Value.volumeReload);
    }
    public static void PlayHit(object brawler)
    {
        var p=brawler as PersonController; if(p==null)return; Initialize(); var a=GetBrawlerAudio(p.brawlerStruct.brawler); if(a.HasValue&&a.Value.clipHit!=null)runtimeInstance.SfxSource.PlayOneShot(a.Value.clipHit,a.Value.volumeHit);
    }
    public static void PlayDie(PersonController brawler)
    {
        if(brawler==null)return; Initialize(); var a=GetBrawlerAudio(brawler.brawlerStruct.brawler); if(a.HasValue&&a.Value.clipDie!=null)runtimeInstance.SfxSource.PlayOneShot(a.Value.clipDie,a.Value.volumeDie);
    }

    public enum Sounds
    {
        buttonSound = 0,
        boxOpen = 1,
        getCharacter = 2,
        boxFall = 3,
        getCoins = 4,
        getGems = 5,
        getExp = 6,
        selectBrawler = 7,
        getStarrDrop = 8,
        starrDropTapOpen = 9,
        starrDropTapNoUpgrade = 10,
        starrDropTapUpgrade = 11,
        startGameplay = 12,
        startRound = 13,
        buttonGameplaySound = 14,
        win = 15,
        lose = 16,
        explosion = 17,
        gemGrabGetGem = 18,
        countdown = 19,
        goal = 20,
        chaosTap = 21,
        chaosRare = 22,
        chaosSupeRare = 23,
        chaosEpic = 24,
        chaosMythic = 25,
        chaosLegendary = 26,
        chaosUltra = 27,
        chaosRareOpen = 28,
        chaosSupeRareOpen = 29,
        chaosEpicOpen = 30,
        chaosMythicOpen = 31,
        chaosLegendaryOpen = 32,
        chaosUltraOpen = 33,
        chaos2 = 34,
        chaos4 = 35,
        chaos8 = 36,
        getKey = 37,
        maisieSuper = 38,
        jackySuper = 39
    }

    public enum BackgroundMusic
    {
        MainMenu = 0,
        Gameplay = 1
    }
}
