// PHASE 9 quest progression against exact recovered Quest contract.
using UnityEngine;
public static class RecoveredQuestRuntime
{
    public static void Progress(QuestType type,float amount,BrawlersConfig.Brawler? brawler=null,GameMode? mode=null)
    {
        RecoveredSaveRuntime.Initialize(); var s=RecoveredSaveRuntime.Saves;
        s.activeDailyQuests=ProgressArray(s.activeDailyQuests,type,amount,brawler,mode);
        s.activeSeasonQuests=ProgressArray(s.activeSeasonQuests,type,amount,brawler,mode);
        s.activeSpecialQuests=ProgressArray(s.activeSpecialQuests,type,amount,brawler,mode);
        RecoveredSaveRuntime.Save();
    }
    private static Quest[] ProgressArray(Quest[] a,QuestType type,float amount,BrawlersConfig.Brawler? b,GameMode? m)
    {
        if(a==null)return System.Array.Empty<Quest>(); for(int i=0;i<a.Length;i++){var q=a[i];if(q.questType!=type)continue;if(q.hasBrawlerCondition&&(!b.HasValue||q.brawler!=b.Value))continue;if(q.hasGameModeCondition&&(!m.HasValue||q.gameMode!=m.Value))continue;q.currentProgress=Mathf.Min(q.questAim,q.currentProgress+amount);q.progressFrom0To1=q.questAim<=0?1f:Mathf.Clamp01(q.currentProgress/q.questAim);a[i]=q;}return a;
    }
}
