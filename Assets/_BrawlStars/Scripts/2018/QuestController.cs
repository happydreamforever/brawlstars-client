// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/QuestController.cs
// Metadata type index: 6950, token: 0x020000BA

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class QuestController : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject questCanvas; // field token 0x04000637
    public QuestPanel questPanel; // field token 0x04000638
    public UnityEngine.Transform questDailyHolder; // field token 0x04000639
    public UnityEngine.Transform questSpecialHolder; // field token 0x0400063A
    public UnityEngine.Transform spaceSpecial; // field token 0x0400063B
    public UnityEngine.Transform questSeasonHolder; // field token 0x0400063C
    public QuestPanel[] activeDailyQuestPanels; // field token 0x0400063D
    public QuestPanel[] activeSeasonQuestPanels; // field token 0x0400063E
    public QuestPanel[] activeSpecialQuestPanels; // field token 0x0400063F
    public object seasonColumns; // field token 0x04000640
    public object specialColumns; // field token 0x04000641
    public long remainingSecondsToUpdate; // field token 0x04000642
    public long currentDayEver; // field token 0x04000643
    public long currentSeasonEver; // field token 0x04000644
    public long currentDayInSeason; // field token 0x04000645
    public TMPro.TextMeshProUGUI dailyQuestsTimer; // field token 0x04000646
    public TMPro.TextMeshProUGUI seasonQuestsTimer; // field token 0x04000647
    public UnityEngine.GameObject newPanelVert; // field token 0x04000648
    public UnityEngine.GameObject newPanelHor; // field token 0x04000649
    public UnityEngine.GameObject hasSpecialVert; // field token 0x0400064A
    public UnityEngine.GameObject hasSpecialHor; // field token 0x0400064B

    private readonly List<QuestPanel> runtimePanels=new List<QuestPanel>();
    private void Start() { RecoveredSaveRuntime.Initialize();UpdateData(); }
    private void OnEnable() { UpdateData(); }
    public void CheckNotification() { var s=RecoveredSaveRuntime.Saves;bool any=HasNew(s.activeDailyQuests)||HasNew(s.activeSeasonQuests)||HasNew(s.activeSpecialQuests);NotificationSet(any);NotificationSpecialSet(HasNew(s.activeSpecialQuests)); }
    private static bool HasNew(Quest[] a){if(a==null)return false;for(int i=0;i<a.Length;i++)if(a[i].newPanel)return true;return false;}
    private void NotificationSpecialSet(bool flag) { if(hasSpecialVert!=null)hasSpecialVert.SetActive(flag);if(hasSpecialHor!=null)hasSpecialHor.SetActive(flag); }
    private void NotificationSet(bool flag) { if(newPanelVert!=null)newPanelVert.SetActive(flag);if(newPanelHor!=null)newPanelHor.SetActive(flag); }
    private void GenerateScreen() { ClearScreen();var s=RecoveredSaveRuntime.Saves;Spawn(s.activeDailyQuests,questDailyHolder);Spawn(s.activeSpecialQuests,questSpecialHolder);Spawn(s.activeSeasonQuests,questSeasonHolder); }
    private void Spawn(Quest[] a,Transform parent){if(a==null||questPanel==null||parent==null)return;for(int i=0;i<a.Length;i++){var p=Instantiate(questPanel,parent);runtimePanels.Add(p);p.SetQuest(a[i],0f);}}
    private void ClearScreen() { for(int i=0;i<runtimePanels.Count;i++)if(runtimePanels[i]!=null)Destroy(runtimePanels[i].gameObject);runtimePanels.Clear(); }
    private void FixedUpdate() { SetTime(); }
    private void SetTime() { long now=RecoveredSaveRuntime.UnixSeconds();remainingSecondsToUpdate=Math.Max(0,(currentDayEver+1)*86400-now);if(dailyQuestsTimer!=null)dailyQuestsTimer.text=GetTimerText(remainingSecondsToUpdate);if(seasonQuestsTimer!=null)seasonQuestsTimer.text=GetTimerText(Math.Max(0,(currentSeasonEver+1)*86400-now)); }
    public void UpdateData() { RecoveredSaveRuntime.Initialize();if(questPanel==null)questPanel=RecoveredBundleRuntime.LoadPrefabComponent<QuestPanel>("Quest Panel");EnsureDefaultQuests();currentDayEver=RecoveredSaveRuntime.Saves.currentDayEver;currentSeasonEver=RecoveredSaveRuntime.Saves.currentSeasonEver;GenerateScreen();CheckNotification(); }

    private void EnsureDefaultQuests()
    {
        var saves = RecoveredSaveRuntime.Saves;
        bool needsDaily = saves.activeDailyQuests == null || saves.activeDailyQuests.Length == 0;
        bool needsSeason = saves.activeSeasonQuests == null || saves.activeSeasonQuests.Length == 0;
        bool needsSpecial = saves.activeSpecialQuests == null || saves.activeSpecialQuests.Length == 0;
        if (!needsDaily && !needsSeason && !needsSpecial) return;

        var config = ConfigHolder.Instance != null ? ConfigHolder.Instance.questConfig : null;
        if (config == null) config = RecoveredBundleRuntime.LoadFirstAsset<QuestConfig>();
        if (config == null) return;

        if (needsDaily) saves.activeDailyQuests = CreateQuestSet(config.easyQuests, 3, "Daily", false, 0);
        if (needsSeason) saves.activeSeasonQuests = CreateQuestSet(config.hardQuests, 3, "Season", false, 0);
        if (needsSpecial) saves.activeSpecialQuests = CreateQuestSet(config.hardQuests, 3, "Special", true, 3);
        RecoveredSaveRuntime.Save();
    }

    private static Quest[] CreateQuestSet(Quest[] source, int count, string prefix, bool special, int offset)
    {
        if (source == null || source.Length == 0) return Array.Empty<Quest>();
        int length = Mathf.Min(count, source.Length);
        var result = new Quest[length];
        for (int i = 0; i < length; i++)
        {
            var q = source[(i + offset) % source.Length];
            if (string.IsNullOrWhiteSpace(q.name)) q.name = prefix + " " + (i + 1);
            q.special = special;
            q.newPanel = true;
            q.currentProgress = 0f;
            q.progressFrom0To1 = 0f;
            q.increaseProgress = 0f;
            if (q.questAim <= 0) q.questAim = special ? 10 : 5;
            if (q.expReward <= 0) q.expReward = special ? 500 : 200;
            result[i] = q;
        }
        return result;
    }
    private void ShortcutGameMode(GameMode gameMode) { RecoveredSaveRuntime.Saves.selectedGameMode=gameMode;RecoveredSaveRuntime.Save(); }
    private void ShortcutBrawler(BrawlersConfig.Brawler brawler) { RecoveredSaveRuntime.Saves.selectedBrawler=brawler;RecoveredSaveRuntime.Save(); }
    private void GetSpecialReward(Quest q) { if(q.progressFrom0To1>=1f&&q.expReward>0){var p=UnityEngine.Object.FindFirstObjectByType<PassPanelHolder>();if(p!=null)p.AddExp(q.expReward);} }
    private void GenerateOffers() { GenerateScreen(); }
    private bool HasQuest(object quests, Quest quest) { var a=quests as Quest[];if(a==null)return false;for(int i=0;i<a.Length;i++)if(a[i].name==quest.name)return true;return false; }
    private string GetTimerText(long value) { return PassPanelHolder.GetTimerText(value); }
}
