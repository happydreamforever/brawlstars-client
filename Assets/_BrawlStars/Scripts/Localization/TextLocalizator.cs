// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Localization/TextLocalizator.cs
// Metadata type index: 7025, token: 0x0200010B

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class TextLocalizator : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.UI.Text textLegacy; // field token 0x04000884
    public TMPro.TextMeshProUGUI textMeshPro; // field token 0x04000885
    public global::TMPro.TextMeshPro textMesh; // field token 0x04000886
    public Localizator[] variants; // field token 0x04000887 // TypeTree recovered: Localizator
    public bool translateOnStart; // field token 0x04000888

    private void Awake() { BindTextComponent();var l=UnityEngine.Object.FindFirstObjectByType<Localization>();if(l!=null)l.AddLocalizator(this);if(translateOnStart)Localizate(); }
    private void OnEnable() { if(translateOnStart)Localizate(); }
    public void SetLocalization(string language) { BindTextComponent();string value=null;if(variants!=null){for(int i=0;i<variants.Length;i++)if(string.Equals(variants[i].language,"en",StringComparison.OrdinalIgnoreCase)){value=variants[i].text;break;}if(value==null)for(int i=0;i<variants.Length;i++)if(!string.Equals(variants[i].language,"ru",StringComparison.OrdinalIgnoreCase)){value=variants[i].text;break;}}if(value==null)return;if(textLegacy!=null)textLegacy.text=value;if(textMeshPro!=null)textMeshPro.text=value;if(textMesh!=null)textMesh.text=value; }
    public void Localizate() { RecoveredSaveRuntime.Initialize();SetLocalization(RecoveredSaveRuntime.Saves.savedLanguage); }

    // The client TypeTree serializes only variants + translateOnStart.  The three
    // target fields are runtime caches in the original game, so expecting bundle PPtrs
    // leaves all 3,608 menu localizers writing to null and the authored Russian text
    // remains visible.  Recover the component from the same GameObject instead.
    private void BindTextComponent()
    {
        if(textLegacy==null)textLegacy=GetComponent<UnityEngine.UI.Text>();
        if(textMeshPro==null)textMeshPro=GetComponent<TMPro.TextMeshProUGUI>();
        if(textMesh==null)textMesh=GetComponent<TMPro.TextMeshPro>();
        if(textLegacy==null&&textMeshPro==null&&textMesh==null)
        {
            textLegacy=GetComponentInChildren<UnityEngine.UI.Text>(true);
            textMeshPro=GetComponentInChildren<TMPro.TextMeshProUGUI>(true);
            textMesh=GetComponentInChildren<TMPro.TextMeshPro>(true);
        }
    }


    [System.Serializable]
    public struct Localizator
    {
        public string language;
        public string text;
    }
}
