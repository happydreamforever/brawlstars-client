// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7083, token: 0x0200013C

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class InfoYG : global::UnityEngine.ScriptableObject
    {
        public global::YG.InfoYG.AuthorizationSettings Authorization; // field token 0x04000A46
        public global::YG.InfoYG.BannerAdvSettings BannerAdv; // field token 0x04000A47
        public global::YG.InfoYG.InterstitialAdvSettings InterstitialAdv; // field token 0x04000A48
        public global::YG.InfoYG.LeaderboardsSettings Leaderboards; // field token 0x04000A49
        public global::YG.InfoYG.MetricaSettings Metrica; // field token 0x04000A4A
        public global::YG.InfoYG.QuitGameEventSettings QuitGameEvent; // field token 0x04000A4B
        public global::YG.InfoYG.RewardedAdvSettings RewardedAdv; // field token 0x04000A4C
        public global::YG.InfoYG.StorageSettings Storage; // field token 0x04000A4D
        public global::YG.InfoYG.BasicSettings Basic; // field token 0x04000A4E
        public global::YG.InfoYG instance; // field token 0x04000A4F
        public object NAME_PLUGIN; // field token 0x04000A50
        public object FULL_NAME_PLUGIN; // field token 0x04000A51
        public object NAME_INFOYG_FILE; // field token 0x04000A52
        public object NO_DATA; // field token 0x04000A53
        public object ANONYMOUS; // field token 0x04000A54
        public global::YG.InfoYG.TemplatesSettings Templates; // field token 0x04000A55
        public global::YG.Insides.CommonOptions common; // field token 0x04000A56
        public global::YG.Insides.PlatformInfo platformInfo; // field token 0x04000A57
        public global::YG.Insides.PlatformToggles platformToggles; // field token 0x04000A58

        private static InfoYG runtimeInfo; public static InfoYG Inst() { if(runtimeInfo!=null)return runtimeInfo; runtimeInfo=Resources.Load<InfoYG>("InfoYG"); if(runtimeInfo==null){runtimeInfo=CreateInstance<InfoYG>();runtimeInfo.Authorization=new AuthorizationSettings();runtimeInfo.BannerAdv=new BannerAdvSettings();runtimeInfo.InterstitialAdv=new InterstitialAdvSettings{interAdvInterval=60};runtimeInfo.Leaderboards=new LeaderboardsSettings{enable=true};runtimeInfo.Metrica=new MetricaSettings();runtimeInfo.QuitGameEvent=new QuitGameEventSettings();runtimeInfo.RewardedAdv=new RewardedAdvSettings();runtimeInfo.Storage=new StorageSettings{saveLocal=true};runtimeInfo.Basic=new BasicSettings();runtimeInfo.Templates=new TemplatesSettings();} runtimeInfo.instance=runtimeInfo; return runtimeInfo; }


        public class AuthorizationSettings
        {
            public global::YG.InfoYG.AuthorizationSettings.PlayerPhotoSize playerPhotoSize;

            public enum PlayerPhotoSize
            {
                small,
                medium,
                large
            }
        }

        public class BannerAdvSettings
        {
        }

        public class InterstitialAdvSettings
        {
            public bool showFirstAdv;
            public int interAdvInterval;
            public bool postponeCallByFail;
            public int postponeCallTimer;
        }

        public class LeaderboardsSettings
        {
            public bool enable;
            public bool saveScoreAnonymousPlayers;
        }

        public class MetricaSettings
        {
            public bool enable;
            public int metricaCounterID;
            public bool log;
            public bool useYandexMetrica;
        }

        public class QuitGameEventSettings
        {
            public bool enable;
            public string objectName;
            public string methodName;
        }

        public class RewardedAdvSettings
        {
            public bool skipInterAdvAfterReward;
        }

        public class StorageSettings
        {
            public bool saveLocal;
            public bool saveCloud;
            public bool flush;
        }

        public class BasicSettings
        {
            public global::YG.Insides.PlatformSettings platform;
            public bool autoApplySettings;
            public bool autoPauseGame;
            public bool editTimeScale;
            public bool editEventSystem;
            public bool autoGRA;
            public bool logInEditor;
            public bool archivingBuild;
            public bool autoDefineSymbols;
            public bool syncInitSDK;
            public bool loadSceneIfSDKLate;
            public int loadSceneIndex;
            public bool initDelaySimulation;
            public int buildNumber;
        }

        public class TemplatesSettings
        {
            public bool pixelRatioEnable;
            public float pixelRatioValue;
            public bool developerBuild;
        }
    }
}
