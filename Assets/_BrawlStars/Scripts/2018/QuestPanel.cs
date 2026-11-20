// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/QuestPanel.cs
// Metadata type index: 6952, token: 0x020000C3

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class QuestPanel : global::UnityEngine.MonoBehaviour
{
    public TMPro.TextMeshProUGUI mainText; // field token 0x0400065A
    public TMPro.TextMeshProUGUI[] questTexts; // field token 0x0400065B // TypeTree recovered: vector
    public TMPro.TextMeshProUGUI inGameModeCondition; // field token 0x0400065C
    public TMPro.TextMeshProUGUI withBrawlerCondition; // field token 0x0400065D
    public UnityEngine.GameObject[] gameModeIcons; // field token 0x0400065E
    public UnityEngine.GameObject[] questTypeIcons; // field token 0x0400065F
    public UnityEngine.UI.Image brawlerAvatar; // field token 0x04000660
    public UnityEngine.RectTransform fillProgress; // field token 0x04000661
    public TMPro.TextMeshProUGUI progressText; // field token 0x04000662
    public int maxWidth; // field token 0x04000663
    public TMPro.TextMeshProUGUI rewardText; // field token 0x04000664
    public UnityEngine.UI.Image[] completeChangedImages; // field token 0x04000665 // TypeTree recovered: vector
    public object colors; // field token 0x04000666
    public object defaultColors; // field token 0x04000667
    public UnityEngine.GameObject[] activatedGameObjects; // field token 0x04000668
    public TMPro.TextMeshProUGUI increaseProgressText; // field token 0x04000669
    public UnityEngine.GameObject newPanel; // field token 0x0400066A
    public UnityEngine.GameObject defaultReward; // field token 0x0400066B
    public UnityEngine.GameObject specialReward; // field token 0x0400066C

    private Quest runtimeQuest;
    private void Start() { if (!string.IsNullOrEmpty(runtimeQuest.name)) Render(runtimeQuest, 0f); }
    public void SetQuest(Quest quest, object increaseProgress)
    {
        runtimeQuest = quest;
        float inc = 0f;
        try { if (increaseProgress != null) inc = Convert.ToSingle(increaseProgress); } catch { }
        Render(quest, inc);
    }
    private void Render(Quest q, float inc)
    {
        if (mainText != null) mainText.text = string.IsNullOrEmpty(q.name) ? q.questType.ToString() : q.name;
        string detail = q.questType == QuestType.EnemyKill ? "Defeat enemies" : q.questType == QuestType.Damage ? "Deal damage" : q.questType == QuestType.Win ? "Win battles" : "Play again";
        if (questTexts != null) for (int i=0;i<questTexts.Length;i++) if (questTexts[i]!=null) questTexts[i].text=detail;
        if (inGameModeCondition != null) { inGameModeCondition.gameObject.SetActive(q.hasGameModeCondition); inGameModeCondition.text=q.gameMode.ToString(); }
        if (withBrawlerCondition != null) { withBrawlerCondition.gameObject.SetActive(q.hasBrawlerCondition); withBrawlerCondition.text=q.brawler.ToString(); }
        if (gameModeIcons != null) for(int i=0;i<gameModeIcons.Length;i++) if(gameModeIcons[i]!=null) gameModeIcons[i].SetActive(q.hasGameModeCondition && i==(int)q.gameMode);
        if (questTypeIcons != null) for(int i=0;i<questTypeIcons.Length;i++) if(questTypeIcons[i]!=null) questTypeIcons[i].SetActive(i==(int)q.questType);
        if (brawlerAvatar != null)
        {
            brawlerAvatar.gameObject.SetActive(q.hasBrawlerCondition);
            if(q.hasBrawlerCondition && ConfigHolder.Instance!=null && ConfigHolder.Instance.brawlersConfig!=null) brawlerAvatar.sprite=ConfigHolder.Instance.brawlersConfig.GetBrawler(q.brawler).avatar;
        }
        float aim=Mathf.Max(1,q.questAim); float current=Mathf.Clamp(q.currentProgress,0,aim); float progress=Mathf.Clamp01(q.progressFrom0To1>0?q.progressFrom0To1:current/aim);
        if(fillProgress!=null){var sd=fillProgress.sizeDelta;sd.x=maxWidth*progress;fillProgress.sizeDelta=sd;}
        if(progressText!=null)progressText.text=Mathf.RoundToInt(current)+"/"+q.questAim;
        if(rewardText!=null)rewardText.text=q.expReward.ToString();
        if(increaseProgressText!=null){increaseProgressText.gameObject.SetActive(inc>0);increaseProgressText.text=inc>0?"+"+Mathf.RoundToInt(inc):string.Empty;}
        if(newPanel!=null)newPanel.SetActive(q.newPanel);
        if(defaultReward!=null)defaultReward.SetActive(!q.special);
        if(specialReward!=null)specialReward.SetActive(q.special);
        if(progress>=1f)SetComplete();else SetNonComplete();
    }
    private void SetComplete()
    {
        if(activatedGameObjects!=null)for(int i=0;i<activatedGameObjects.Length;i++)if(activatedGameObjects[i]!=null)activatedGameObjects[i].SetActive(true);
        if(completeChangedImages!=null)for(int i=0;i<completeChangedImages.Length;i++)if(completeChangedImages[i]!=null)completeChangedImages[i].enabled=true;
    }
    private void SetNonComplete()
    {
        if(activatedGameObjects!=null)for(int i=0;i<activatedGameObjects.Length;i++)if(activatedGameObjects[i]!=null)activatedGameObjects[i].SetActive(false);
        if(completeChangedImages!=null)for(int i=0;i<completeChangedImages.Length;i++)if(completeChangedImages[i]!=null)completeChangedImages[i].enabled=true;
    }

}
