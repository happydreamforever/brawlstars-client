// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7158, token: 0x0200018D

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class ViewingAdsYG : global::UnityEngine.MonoBehaviour
    {
        public global::YG.ViewingAdsYG.PauseType pauseType; // field token 0x04000CA0
        public global::YG.ViewingAdsYG.PauseMethod pauseMethod; // field token 0x04000CA1
        public object closingADValues; // field token 0x04000CA2
        public bool awakeSetValues; // field token 0x04000CA3
        public global::YG.ViewingAdsYG.ClosingADValues awakeValues; // field token 0x04000CA4
        public global::YG.ViewingAdsYG.CustomEvents customEvents; // field token 0x04000CA5
        public bool logPause; // field token 0x04000CA6
        public object isPause; // field token 0x04000CA7
        public object onPause; // field token 0x04000CA8
        public object audioPauseOnAd; // field token 0x04000CA9
        public object timeScaleOnAd; // field token 0x04000CAA
        public object cursorVisibleOnAd; // field token 0x04000CAB
        public object cursorLockModeOnAd; // field token 0x04000CAC
        public object start; // field token 0x04000CAD
        public global::UnityEngine.EventSystems.EventSystem eventSystem; // field token 0x04000CAE

        private void Awake() { if (awakeSetValues) { timeScaleOnAd = Time.timeScale; audioPauseOnAd = AudioListener.pause; cursorVisibleOnAd = Cursor.visible; cursorLockModeOnAd = Cursor.lockState; } }
        private void Start() { Play(); }
        private void OnEnable() { RecoveredPlatformRuntime.SetStat("viewing_ads_component", true); }
        private void OnDisable() { Play(); RecoveredPlatformRuntime.SetStat("viewing_ads_component", false); }
        private void Stop() { Pause(true); }
        private void Play() { Pause(false); }
        private void Pause(bool pause) { if (pauseType == PauseType.NothingToControl) { RecoveredConcreteRuntime.InvokeEvent(pause ? customEvents?.OpenAd : customEvents?.CloseAd); return; } if (pauseType == PauseType.All || pauseType == PauseType.TimeScalePause) Time.timeScale = pause ? 0f : 1f; if (pauseType == PauseType.All || pauseType == PauseType.AudioPause) AudioListener.pause = pause; if (pauseType == PauseType.All || pauseType == PauseType.CursorActivity) Cursor.visible = pause; isPause = pause; RecoveredConcreteRuntime.InvokeEvent(onPause, pause); if (customEvents != null) RecoveredConcreteRuntime.InvokeEvent(pause ? customEvents.OpenAd : customEvents.CloseAd); }


        public enum CursorVisible
        {
            Show = 0,
            Hide = 1
        }

        public class ClosingADValues
        {
            public float timeScale;
            public bool audioPause;
            public global::YG.ViewingAdsYG.CursorVisible cursorVisible;
            public object cursorLockMode;
        }

        public class CustomEvents
        {
            public object OpenAd;
            public object CloseAd;
        }

        public enum PauseType
        {
            AudioPause = 0,
            TimeScalePause = 1,
            CursorActivity = 2,
            All = 3,
            NothingToControl = 4
        }

        public enum PauseMethod
        {
            RememberPreviousState = 0,
            CustomState = 1
        }
    }
}
