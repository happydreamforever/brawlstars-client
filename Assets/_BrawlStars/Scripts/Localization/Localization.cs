// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Localization/Localization.cs
// Metadata type index: 7022, token: 0x0200010A

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class Localization : global::UnityEngine.MonoBehaviour
{
    public object localizators; // field token 0x0400087D
    public UnityEngine.GameObject ruOnButton; // field token 0x0400087E
    public UnityEngine.GameObject enOnButton; // field token 0x0400087F
    public UnityEngine.GameObject trOnButton; // field token 0x04000880
    public UnityEngine.GameObject deOnButton; // field token 0x04000881
    public UnityEngine.GameObject esOnButton; // field token 0x04000882
    public Localization Instance; // field token 0x04000883

    private static Localization runtimeInstance;
    private readonly List<TextLocalizator> runtimeLocalizators = new List<TextLocalizator>();
    private string Language { get { RecoveredSaveRuntime.Initialize(); return string.IsNullOrEmpty(RecoveredSaveRuntime.Saves.savedLanguage)?"en":RecoveredSaveRuntime.Saves.savedLanguage; } }
    private void Awake() { runtimeInstance=this; Instance=this; RecoveredSaveRuntime.Initialize(); }
    private void Start() { Localize(Language); }
    public void AddLocalizator(TextLocalizator text) { if(text!=null&&!runtimeLocalizators.Contains(text))runtimeLocalizators.Add(text); }
    public void SaveLanguage(string language) { RecoveredSaveRuntime.Initialize();RecoveredSaveRuntime.Saves.savedLanguage="en";RecoveredSaveRuntime.Save();Localize("en"); }
    public void Localize(string language) { language="en";for(int i=runtimeLocalizators.Count-1;i>=0;i--){var t=runtimeLocalizators[i];if(t==null){runtimeLocalizators.RemoveAt(i);continue;}t.SetLocalization(language);}SetButton(ruOnButton,false);SetButton(enOnButton,true);SetButton(trOnButton,false);SetButton(deOnButton,false);SetButton(esOnButton,false); }
    private static void SetButton(GameObject go,bool state){if(go!=null)go.SetActive(state);}
    public static string GetDaysText() { return Unit("d","д"); }
    public static string GetHoursText() { return Unit("h","ч"); }
    public static string GetMinutesText() { return Unit("m","м"); }
    public static string GetSecondsText() { return Unit("s","с"); }
    private static string Unit(string en,string ru){RecoveredSaveRuntime.Initialize();return RecoveredSaveRuntime.Saves.savedLanguage=="ru"?ru:en;}

}
