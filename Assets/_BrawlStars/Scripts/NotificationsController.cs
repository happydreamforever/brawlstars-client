// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/NotificationsController.cs
// Metadata type index: 7033, token: 0x02000114

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class NotificationsController : global::UnityEngine.MonoBehaviour
{
    public NotificationsController Instance; // field token 0x040008D3
    public UnityEngine.GameObject notificationCups; // field token 0x040008D4
    public ImageReward[] rewards; // field token 0x040008D5 // TypeTree recovered: ImageReward
    public UnityEngine.UI.Image league; // field token 0x040008D6
    public UnityEngine.UI.Image reward; // field token 0x040008D7
    public UnityEngine.GameObject progressBar; // field token 0x040008D8
    public UnityEngine.RectTransform progressCups; // field token 0x040008D9
    public int maxWidthProgress; // field token 0x040008DA
    public TMPro.TextMeshProUGUI numberCups; // field token 0x040008DB
    public UnityEngine.GameObject notificationBrawler; // field token 0x040008DC
    public TMPro.TextMeshProUGUI notificationBrawlerText; // field token 0x040008DD
    public UnityEngine.GameObject notificationUpgradeBrawlers; // field token 0x040008DE
    public TMPro.TextMeshProUGUI notificationUpgradeBrawlersText; // field token 0x040008DF
    public UnityEngine.GameObject winStreakHor; // field token 0x040008E0
    public UnityEngine.GameObject winStreakVer; // field token 0x040008E1
    public TMPro.TextMeshProUGUI winStreakHorText; // field token 0x040008E2
    public TMPro.TextMeshProUGUI winStreakVerText; // field token 0x040008E3
    public UnityEngine.GameObject grayPlayButton; // field token 0x040008E4
    public UnityEngine.GameObject whatsNewScreen; // field token 0x040008E5
    public UnityEngine.GameObject whatsNewScreen2; // field token 0x040008E6
    public UnityEngine.GameObject whatsNewScreen3; // field token 0x040008E7
    public UnityEngine.GameObject whatsNewScreen4; // field token 0x040008E8
    public UnityEngine.GameObject whatsNewScreen5; // field token 0x040008E9
    public UnityEngine.GameObject whatsNewScreen6; // field token 0x040008EA
    public UnityEngine.GameObject whatsNewScreen7; // field token 0x040008EB
    public UnityEngine.GameObject whatsNewScreen8; // field token 0x040008EC
    public UnityEngine.GameObject whatsNewScreen9; // field token 0x040008ED
    public UnityEngine.GameObject whatsNewScreen10; // field token 0x040008EE

    public void SetPlayButtonActive() {

        if (grayPlayButton != null) grayPlayButton.SetActive(false);

    }
    public void SetPlayButtonDeactive() {
        if (grayPlayButton != null) grayPlayButton.SetActive(true);
    }
    private void OnEnable() {
        UpdateNotifications();
    }
    private void OnDisable() {
        RecoveredSaveRuntime.Save();
    }
    private void Awake() {
        Instance = this;
        RecoveredSaveRuntime.Initialize();
    }
    private void Start() {
        CheckWhatsNew();
        UpdateNotifications();
    }
    public void CheckWhatsNew() {
        var s = RecoveredSaveRuntime.Saves;
        GameObject[] screens = { whatsNewScreen, whatsNewScreen2, whatsNewScreen3, whatsNewScreen4, whatsNewScreen5, whatsNewScreen6, whatsNewScreen7, whatsNewScreen8, whatsNewScreen9, whatsNewScreen10 };
        bool[] seen = { s.whatsNew1,s.whatsNew2,s.whatsNew3,s.whatsNew4,s.whatsNew5,s.whatsNew6,s.whatsNew7,s.whatsNew8,s.whatsNew9,s.whatsNew10 };
        for (int i=0;i<screens.Length;i++) if (screens[i] != null) screens[i].SetActive(false);
        for (int i=0;i<screens.Length;i++) if (!seen[i] && screens[i] != null)
        {
            screens[i].SetActive(true);
            switch(i){case 0:s.whatsNew1=true;break;case 1:s.whatsNew2=true;break;case 2:s.whatsNew3=true;break;case 3:s.whatsNew4=true;break;case 4:s.whatsNew5=true;break;case 5:s.whatsNew6=true;break;case 6:s.whatsNew7=true;break;case 7:s.whatsNew8=true;break;case 8:s.whatsNew9=true;break;case 9:s.whatsNew10=true;break;}
            RecoveredSaveRuntime.Save(); break;
        }
    }
    public void UpdateNotifications() {
        var s = RecoveredSaveRuntime.Saves;
        int newBrawlers = 0, upgrades = 0;
        if (s.unlockBrawlers != null)
        for (int i=0;i<Math.Min(48,s.unlockBrawlers.Length);i++)
        {
            if (s.unlockBrawlers[i] && s.noVisibleBrawlers != null && i < s.noVisibleBrawlers.Length && !s.noVisibleBrawlers[i]) newBrawlers++;
            if (s.unlockBrawlers[i] && s.expBrawlers != null && i<s.expBrawlers.Length && s.expBrawlers[i]>0) upgrades++;
        }
        if (notificationBrawler != null) notificationBrawler.SetActive(newBrawlers>0);
        if (notificationBrawlerText != null) notificationBrawlerText.text = newBrawlers.ToString();
        if (notificationUpgradeBrawlers != null) notificationUpgradeBrawlers.SetActive(upgrades>0);
        if (notificationUpgradeBrawlersText != null) notificationUpgradeBrawlersText.text = upgrades.ToString();
        bool cupReward=false; if(s.gettedCupRewards!=null) for(int i=0;i<s.gettedCupRewards.Length;i++) if(!s.gettedCupRewards[i]) { cupReward=true; break; }
        if (notificationCups != null) notificationCups.SetActive(cupReward && s.cups>0);
        if (numberCups != null) numberCups.text = s.cups.ToString();
        if (winStreakHor != null) winStreakHor.SetActive(s.winStreak>1);
        if (winStreakVer != null) winStreakVer.SetActive(s.winStreak>1);
        if (winStreakHorText != null) winStreakHorText.text = s.winStreak.ToString();
        if (winStreakVerText != null) winStreakVerText.text = s.winStreak.ToString();
    }
    public void SetBrawlerNotificator() {
        var s = RecoveredSaveRuntime.Saves;
        if (s.unlockBrawlers != null && s.noVisibleBrawlers != null)
        for (int i=0;i<Math.Min(s.unlockBrawlers.Length,s.noVisibleBrawlers.Length);i++) if (s.unlockBrawlers[i]) s.noVisibleBrawlers[i]=true;
        RecoveredSaveRuntime.Save();
        UpdateNotifications();
    }


    [System.Serializable]
    public struct ImageReward
    {
        public BoxController.TypeReward typeReward;
        public UnityEngine.Sprite sprite;
    }
}
