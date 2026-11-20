using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace YG
{
    public partial class LanguageYG : MonoBehaviour
    {
        // Concrete PPtr types recovered from the shipped scene TypeTree. Object fields
        // cannot receive Unity references while an AssetBundle is deserialized.
        public TMP_Text textMPComponent;
        public TMP_FontAsset uniqueFontTMP;
        public Text textLComponent;
        public string text, ru, en, tr, az, be, he, hy, ka, et, fr, kk, ky, lt, lv,
            ro, tg, tk, uk, uz, es, pt, ar, id, ja, it, de, hi;
        public bool changeOnlyFont;
        public int fontNumber;
        public Font uniqueFont;
        public LangYGAdditionalText additionalText;
        public int baseFontSize;

        private void Awake() { SwitchLanguage("en"); }
        private void OnEnable() { SwitchLanguage("en"); }
        private void Start() { SwitchLanguage("en"); }

        public void Serialize()
        {
            if (string.IsNullOrEmpty(text) && textMPComponent != null) text = textMPComponent.text;
            if (string.IsNullOrEmpty(text) && textLComponent != null) text = textLComponent.text;
        }

        private string Translation(string language)
        {
            switch ((language ?? "en").ToLowerInvariant())
            {
                case "ru": return ru;
                case "tr": return tr;
                case "az": return az;
                case "be": return be;
                case "he": return he;
                case "hy": return hy;
                case "ka": return ka;
                case "et": return et;
                case "fr": return fr;
                case "kk": return kk;
                case "ky": return ky;
                case "lt": return lt;
                case "lv": return lv;
                case "ro": return ro;
                case "tg": return tg;
                case "tk": return tk;
                case "uk": return uk;
                case "uz": return uz;
                case "es": return es;
                case "pt": return pt;
                case "ar": return ar;
                case "id": return id;
                case "ja": return ja;
                case "it": return it;
                case "de": return de;
                case "hi": return hi;
                default: return en;
            }
        }

        public void SwitchLanguage(string language)
        {
            RecoveredPlatformRuntime.Language = string.IsNullOrEmpty(language) ? "en" : language;
            AssignTranslate();
        }

        public void SwitchLanguage() { AssignTranslate(); }

        public void AssignTranslate()
        {
            string value = Translation(RecoveredPlatformRuntime.Language);
            if (string.IsNullOrEmpty(value)) value = !string.IsNullOrEmpty(en) ? en : text;
            if (additionalText != null && !string.IsNullOrEmpty(additionalText.additionalText))
                value = additionalText.side == LangYGAdditionalText.Side.Left
                    ? additionalText.additionalText + value
                    : value + additionalText.additionalText;

            if (!changeOnlyFont)
            {
                if (textMPComponent != null) textMPComponent.text = value;
                if (textLComponent != null) textLComponent.text = value;
            }
            ChangeFont(null);
        }

        public void ChangeFont(object unused)
        {
            if (textMPComponent != null && uniqueFontTMP != null) textMPComponent.font = uniqueFontTMP;
            if (textLComponent != null && uniqueFont != null) textLComponent.font = uniqueFont;
        }
    }
}
