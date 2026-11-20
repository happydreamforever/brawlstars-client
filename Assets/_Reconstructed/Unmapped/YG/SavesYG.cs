// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 7107, token: 0x0200015F

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace YG
{
    public partial class SavesYG
    {
        public string[] stringKeys; // field token 0x04000B08
        public string[] stringValues; // field token 0x04000B09
        public string[] floatKeys; // field token 0x04000B0A
        public float[] floatValues; // field token 0x04000B0B
        public string[] intKeys; // field token 0x04000B0C
        public int[] intValues; // field token 0x04000B0D
        public int intExample; // field token 0x04000B0E
        public string strExample; // field token 0x04000B0F
        public bool[] boolExample; // field token 0x04000B10
        public int idSave; // field token 0x04000B11
        public bool gettedGift; // field token 0x04000B12
        public string savedLanguage; // field token 0x04000B13
        public bool languageChanged; // field token 0x04000B14
        public bool music; // field token 0x04000B15
        public bool sounds; // field token 0x04000B16
        public int cups; // field token 0x04000B17
        public int levelsWorldIndex; // field token 0x04000B18
        public int levelsLevelIndex; // field token 0x04000B19
        public BrawlersConfig.Brawler selectedBrawler; // field token 0x04000B1A
        public int[] characterUpgradeLevel; // field token 0x04000B1B
        public bool[] tutorialIsActive; // field token 0x04000B1C
        public bool[] tutorialIsFinished; // field token 0x04000B1D
        public int[] tutorialProgress; // field token 0x04000B1E
        public int selectedWeaponIndex; // field token 0x04000B1F
        public int[] currencyAmount; // field token 0x04000B20
        public bool[] unlockBrawlers; // field token 0x04000B21
        public bool[] noVisibleBrawlers; // field token 0x04000B22
        public int[] expBrawlers; // field token 0x04000B23
        public int[] cupsBrawlers; // field token 0x04000B24
        public bool[] gettedCupRewards; // field token 0x04000B25
        public float allGameTimeSaved; // field token 0x04000B26
        public float allGameTimeStart; // field token 0x04000B27
        public float gameTime; // field token 0x04000B28
        public float startGameTime; // field token 0x04000B29
        public float allGameTime; // field token 0x04000B2A
        public bool getted5MinReward; // field token 0x04000B2B
        public bool getted15MinReward; // field token 0x04000B2C
        public bool getted30MinReward; // field token 0x04000B2D
        public bool getted1HReward; // field token 0x04000B2E
        public bool getted2HReward; // field token 0x04000B2F
        public bool getted3HReward; // field token 0x04000B30
        public bool isBrawlerAvatar; // field token 0x04000B31
        public int currentAvatar; // field token 0x04000B32
        public bool[] openedBrawlerAvatars; // field token 0x04000B33
        public bool[] openedOtherAvatars; // field token 0x04000B34
        public int countWins3vs3; // field token 0x04000B35
        public int countTop1; // field token 0x04000B36
        public int countStarrDrops; // field token 0x04000B37
        public int countBoxes; // field token 0x04000B38
        public int countBlingBoxes; // field token 0x04000B39
        public int countSkins; // field token 0x04000B3A
        public int countAds; // field token 0x04000B3B
        public int countCoins; // field token 0x04000B3C
        public int countGems; // field token 0x04000B3D
        public int skinKey; // field token 0x04000B3E
        public int brawlerKey; // field token 0x04000B3F
        public int resKey; // field token 0x04000B40
        public int maxCoins; // field token 0x04000B41
        public int maxGems; // field token 0x04000B42
        public string name; // field token 0x04000B43
        public int idColor; // field token 0x04000B44
        public long startWait; // field token 0x04000B45
        public int currentDay; // field token 0x04000B46
        public bool secondWeek; // field token 0x04000B47
        public long startWaitRewardInShop; // field token 0x04000B48
        public int numAdsForGems; // field token 0x04000B49
        public int numAdsForCoins; // field token 0x04000B4A
        public int numAdsForSkin; // field token 0x04000B4B
        public long currentDayForDailyAds; // field token 0x04000B4C
        public int brawlPassCurrentLevel; // field token 0x04000B4D
        public int brawlPassCurrentExperiencePoints; // field token 0x04000B4E
        public bool hasPremium; // field token 0x04000B4F
        public bool hasPremiumPlus; // field token 0x04000B50
        public bool[] gettedRegularRewards; // field token 0x04000B51
        public bool[] gettedPremiumRewards; // field token 0x04000B52
        public bool[] gettedPremiumPlusRewards; // field token 0x04000B53
        public int getBrawlers; // field token 0x04000B54
        public float renderScale; // field token 0x04000B55
        public float renderScaleDesktop; // field token 0x04000B56
        public MapsConfig.Location selectedLocation; // field token 0x04000B57
        public GameMode selectedGameMode; // field token 0x04000B58
        public int[] gamemodeMaps; // field token 0x04000B59
        public int recievedXP; // field token 0x04000B5A
        public int recievedCups; // field token 0x04000B5B
        public int selectedSkin; // field token 0x04000B5C
        public int[] selectedSkins; // field token 0x04000B5D
        public string[] openedSkins; // field token 0x04000B5E
        public Quest[] activeDailyQuests; // field token 0x04000B5F
        public Quest[] activeSeasonQuests; // field token 0x04000B60
        public Quest[] activeSpecialQuests; // field token 0x04000B61
        public bool playAgainPressed; // field token 0x04000B62
        public long currentDayEver; // field token 0x04000B63
        public long currentSeasonEver; // field token 0x04000B64
        public long currentSeasonEverForBP; // field token 0x04000B65
        public int gettedRandomRewards; // field token 0x04000B66
        public int currentRandomRewardId; // field token 0x04000B67
        public BoxController.TypeReward[] unclaimedRewardsType; // field token 0x04000B68
        public int[] unclaimedRewardsNum; // field token 0x04000B69
        public int winsToday; // field token 0x04000B6A
        public bool get1RewardForWins; // field token 0x04000B6B
        public bool get2RewardForWins; // field token 0x04000B6C
        public bool get3RewardForWins; // field token 0x04000B6D
        public long currentDayEverForRewardsFoeWins; // field token 0x04000B6E
        public long currentDayForGameTime; // field token 0x04000B6F
        public bool noAds; // field token 0x04000B70
        public bool getStartSpecialQuest; // field token 0x04000B71
        public float greenGarands; // field token 0x04000B72
        public int greenGarandTreshold; // field token 0x04000B73
        public bool starterPack; // field token 0x04000B74
        public bool starterPack2; // field token 0x04000B75
        public bool starterPack3; // field token 0x04000B76
        public bool chaosDrop1; // field token 0x04000B77
        public bool chaosDrop2; // field token 0x04000B78
        public bool gems5000; // field token 0x04000B79
        public int[] gameModesExp; // field token 0x04000B7A
        public long currentDayEverForRewardsForGameModes; // field token 0x04000B7B
        public int winStreak; // field token 0x04000B7C
        public bool whatsNew1; // field token 0x04000B7D
        public bool whatsNew2; // field token 0x04000B7E
        public bool whatsNew3; // field token 0x04000B7F
        public bool whatsNew4; // field token 0x04000B80
        public bool whatsNew5; // field token 0x04000B81
        public bool whatsNew6; // field token 0x04000B82
        public bool whatsNew7; // field token 0x04000B83
        public bool whatsNew8; // field token 0x04000B84
        public bool whatsNew9; // field token 0x04000B85
        public bool whatsNew10; // field token 0x04000B86
        public bool firstBounty; // field token 0x04000B87
        public string[] usedPromocodes; // field token 0x04000B88
        public int valentinesBalls; // field token 0x04000B89
        public int valentinesTrees; // field token 0x04000B8A
        public int valentinesWins; // field token 0x04000B8B
        public long valentinesTimeFreeBall; // field token 0x04000B8C
        public bool[] valentinesClaimedBalls; // field token 0x04000B8D
        public int eventStars; // field token 0x04000B8E
        public bool[] gettedEventStars; // field token 0x04000B8F
        public int randomRewardS; // field token 0x04000B90
        public bool hasReviewReward; // field token 0x04000B91

        public string language { get { return string.IsNullOrEmpty(savedLanguage) ? "en" : savedLanguage; } }

        public SavesYG()
        {
            music=true; sounds=true; savedLanguage="en"; renderScale=1f; renderScaleDesktop=1f; name=string.Empty;
            currencyAmount=new int[3]; unlockBrawlers=new bool[100]; noVisibleBrawlers=new bool[100]; expBrawlers=new int[100]; cupsBrawlers=new int[100]; characterUpgradeLevel=new int[100]; selectedSkins=new int[100]; openedSkins=new string[100];
            for(int i=0;i<openedSkins.Length;i++)openedSkins[i]="0"; unlockBrawlers[0]=true;
            gettedRegularRewards=new bool[128]; gettedPremiumRewards=new bool[128]; gettedPremiumPlusRewards=new bool[128]; activeDailyQuests=Array.Empty<Quest>(); activeSeasonQuests=Array.Empty<Quest>(); activeSpecialQuests=Array.Empty<Quest>(); unclaimedRewardsType=Array.Empty<BoxController.TypeReward>(); unclaimedRewardsNum=Array.Empty<int>(); usedPromocodes=Array.Empty<string>(); gamemodeMaps=new int[8]; gameModesExp=new int[8]; openedBrawlerAvatars=new bool[100]; openedOtherAvatars=new bool[100]; maxCoins=1000000; maxGems=1000000;
        }
    }
}
