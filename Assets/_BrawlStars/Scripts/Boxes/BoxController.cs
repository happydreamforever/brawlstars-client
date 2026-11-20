// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/Boxes/BoxController.cs
// Metadata type index: 6990, token: 0x020000E3

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BoxController : global::UnityEngine.MonoBehaviour
{
    public static BoxController Instance; // field token 0x04000715
    public UnityEngine.GameObject[] boxVisuals; // field token 0x04000716
    public UnityEngine.GameObject[] boxBackgrounds; // field token 0x04000717
    public UnityEngine.Canvas myCanvas; // field token 0x04000718
    public UnityEngine.Transform canvasForMobile; // field token 0x04000719
    public UnityEngine.Transform canvas; // field token 0x0400071A
    // field UnityEngine.GameObject[] activeСanvases (token 0x0400071B)
    public UnityEngine.GameObject background; // field token 0x0400071C
    public UnityEngine.UI.Image[] shineImages; // field token 0x0400071D // TypeTree recovered: vector
    public bool shinePlay; // field token 0x0400071E
    public float minShineForce; // field token 0x0400071F
    public float maxShineForce; // field token 0x04000720
    public float speedShine; // field token 0x04000721
    public UnityEngine.GameObject shineAfterOpen; // field token 0x04000722
    public bool shineAfterOpenPlay; // field token 0x04000723
    public float speedShineAfterOpen; // field token 0x04000724
    public float maxSize; // field token 0x04000725
    public bool openBox; // field token 0x04000726
    public Box openedBox; // field token 0x04000727
    public int openedCoins; // field token 0x04000728
    public int openedGems; // field token 0x04000729
    public int openedExp; // field token 0x0400072A
    public UnityEngine.Animator animator; // field token 0x0400072B
    public Box[] boxes; // field token 0x0400072C // TypeTree recovered: Box
    public bool hasBrawlerGarant; // field token 0x0400072D
    public bool hasSkinGarant; // field token 0x0400072E
    public bool hasAvatarGarant; // field token 0x0400072F
    public int avatarId; // field token 0x04000730
    public UnityEngine.GameObject items; // field token 0x04000731
    public TMPro.TextMeshProUGUI itemsText; // field token 0x04000732
    public int itemsNum; // field token 0x04000733
    public UnityEngine.GameObject itemsShine; // field token 0x04000734
    public UnityEngine.GameObject moneyOpenCanvas; // field token 0x04000735
    public TMPro.TextMeshProUGUI moneyText; // field token 0x04000736
    public UnityEngine.GameObject gemOpenCanvas; // field token 0x04000737
    public TMPro.TextMeshProUGUI gemText; // field token 0x04000738
    public UnityEngine.GameObject keyFindCanvas; // field token 0x04000739
    public UnityEngine.GameObject keyOpenCanvas; // field token 0x0400073A
    public UnityEngine.GameObject expOpenCanvas; // field token 0x0400073B
    public TMPro.TextMeshProUGUI expText; // field token 0x0400073C
    public TMPro.TextMeshProUGUI expCharacterName; // field token 0x0400073D
    public TMPro.TextMeshProUGUI expProgressText; // field token 0x0400073E
    public UnityEngine.RectTransform expProgress; // field token 0x0400073F
    public int expProgressWidthMax; // field token 0x04000740
    public UnityEngine.UI.Image expAvatar; // field token 0x04000741
    public UnityEngine.RectTransform expAvatarTransform; // field token 0x04000742
    public UnityEngine.GameObject expCanUpgrade; // field token 0x04000743
    public int openedCountBrawler; // field token 0x04000744
    public object getRandomOpensBrawlers; // field token 0x04000745
    public object openedExps; // field token 0x04000746
    public NewBrawlerCanvas newBrawlerCanvas; // field token 0x04000747
    public UnityEngine.GameObject finishOpenCanvas; // field token 0x04000748
    public int stage; // field token 0x04000749
    public bool openReward; // field token 0x0400074A
    public UnityEngine.GameObject avatarOpenCanvas; // field token 0x0400074B
    public UnityEngine.UI.Image avatarImage; // field token 0x0400074C
    public BrawlersConfig.BrawlerStruct brawler; // field token 0x0400074D
    public UnityEngine.Transform cardHolder; // field token 0x0400074E
    public RewardCardHolder cardCoins; // field token 0x0400074F
    public RewardCardHolder cardGems; // field token 0x04000750
    public RewardCardHolder cardExp; // field token 0x04000751
    public RewardCardHolder cardBrawler; // field token 0x04000752
    public RewardCardHolder cardBrawlerSkin; // field token 0x04000753
    public RewardCardHolder cardAvatar; // field token 0x04000754
    public float[] garandTresholds; // field token 0x04000755 // TypeTree recovered: vector
    public UnityEngine.UI.Image[] randomItems; // field token 0x04000756 // TypeTree recovered: vector
    public UnityEngine.Sprite[] randomSrites; // field token 0x04000757 // TypeTree recovered: vector
    public UnityEngine.UI.Image[] keysImages; // field token 0x04000758 // TypeTree recovered: vector
    public global::UnityEngine.Sprite keyRes; // field token 0x04000759
    public global::UnityEngine.Sprite keyBrawl; // field token 0x0400075A
    public global::UnityEngine.Sprite keySkin; // field token 0x0400075B
    public UnityEngine.GameObject keyResText; // field token 0x0400075C
    public UnityEngine.GameObject keyBrawlText; // field token 0x0400075D
    public UnityEngine.GameObject keySkinText; // field token 0x0400075E
    public bool keyFind; // field token 0x0400075F
    public UnityEngine.GameObject premiumPassCanvas; // field token 0x04000760
    public UnityEngine.GameObject premiumPassPlusCanvas; // field token 0x04000761
    public int countBoxes; // field token 0x04000762
    public int boxOpennedId; // field token 0x04000763
    public float lastDelay; // field token 0x04000764
    public int skin; // field token 0x04000765
    public bool getOnlyBrawler; // field token 0x04000766
    public bool getOnlySkin; // field token 0x04000767
    public bool starrDrop; // field token 0x04000768
    public bool chaosDrop; // field token 0x04000769
    public BrawlersConfig.BrawlerStruct expBrawler; // field token 0x0400076A

    private void Awake() { Instance=this; RecoveredSaveRuntime.Initialize(); }
    private void Start() { if(ConfigHolder.Instance!=null&&ConfigHolder.Instance.boxConfig!=null)boxes=ConfigHolder.Instance.boxConfig.boxes; }
    private void Update() { if(openBox&&RecoveredConcreteRuntime.IsUiPointerDown()){openReward=true;RewardCards();} }
    private void GetExpBrawlers() { RecoveredSaveRuntime.Initialize();var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.brawlersConfig:null;if(cfg==null)return;int id=Mathf.Clamp((int)RecoveredSaveRuntime.Saves.selectedBrawler,0,47);expBrawler=cfg.GetBrawler((BrawlersConfig.Brawler)id);if(expAvatar!=null)expAvatar.sprite=expBrawler.avatar;if(expCharacterName!=null)expCharacterName.text=expBrawler.name;if(expText!=null)expText.text=openedExp.ToString(); }
    private void CheckGarant() { hasBrawlerGarant=false;hasSkinGarant=false;hasAvatarGarant=false; }
    private void RewardCards() { if(cardCoins!=null){cardCoins.gameObject.SetActive(openedCoins>0);if(openedCoins>0)cardCoins.Set(openedCoins.ToString(),null,false);}if(cardGems!=null){cardGems.gameObject.SetActive(openedGems>0);if(openedGems>0)cardGems.Set(openedGems.ToString(),null,false);}if(cardExp!=null){cardExp.gameObject.SetActive(openedExp>0);if(openedExp>0)cardExp.Set(openedExp.ToString(),expBrawler.avatar,false);}if(finishOpenCanvas!=null)finishOpenCanvas.SetActive(true);openBox=false; }
    private void FixedUpdate() { if(shinePlay&&shineImages!=null){float a=(Mathf.Sin(Time.time*Mathf.Max(.1f,speedShine))+1f)*.5f;float alpha=Mathf.Lerp(minShineForce,maxShineForce,a);for(int i=0;i<shineImages.Length;i++)if(shineImages[i]!=null){var c=shineImages[i].color;c.a=alpha;shineImages[i].color=c;}} }
    public void OpenBoxes(int box, int count) { countBoxes=Mathf.Max(1,count);for(int i=0;i<countBoxes;i++)OpenBox(box); }
    public void OpenBox(int box) { if(boxes==null||boxes.Length==0)return;boxOpennedId=Mathf.Clamp(box,0,boxes.Length-1);openedBox=boxes[boxOpennedId];GiveRewards(openedBox.boxType); }
    private void StartShine() { shinePlay=true; }
    public void GiveRewards(BoxController.BoxType boxType)
    {
        Box b=openedBox;if(boxes!=null)for(int i=0;i<boxes.Length;i++)if(boxes[i].boxType==boxType){b=boxes[i];break;}
        openedCoins=UnityEngine.Random.Range(Mathf.Min(b.minCoins,b.maxCoins),Mathf.Max(b.minCoins,b.maxCoins)+1);openedGems=UnityEngine.Random.Range(Mathf.Min(b.minGems,b.maxGems),Mathf.Max(b.minGems,b.maxGems)+1);openedExp=UnityEngine.Random.Range(Mathf.Min(b.minExp,b.maxExp),Mathf.Max(b.minExp,b.maxExp)+1);
        if(openedCoins>0)GetCoins(openedCoins);if(openedGems>0)GetGems(openedGems);if(openedExp>0)RecoveredRewardRuntime.Grant(TypeReward.Exp,openedExp);
        if(UnityEngine.Random.value<b.brawlerChance)UnlockRandomBrawler();if(UnityEngine.Random.value<b.skinChance)UnlockRandomSkin();RecoveredSaveRuntime.Saves.countBoxes++;RecoveredSaveRuntime.Save();
    }
    private void UnlockRandomBrawler(){var s=RecoveredSaveRuntime.Saves;var ids=new List<int>();for(int i=0;i<Math.Min(48,s.unlockBrawlers.Length);i++)if(!s.unlockBrawlers[i])ids.Add(i);if(ids.Count==0)return;int id=ids[UnityEngine.Random.Range(0,ids.Count)];s.unlockBrawlers[id]=true;s.getBrawlers++;}
    private void UnlockRandomSkin(){var s=RecoveredSaveRuntime.Saves;int b=Mathf.Clamp((int)s.selectedBrawler,0,s.openedSkins.Length-1);string flags=s.openedSkins[b]??"0";var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.brawlersConfig:null;var bs=cfg!=null?cfg.GetBrawler((BrawlersConfig.Brawler)b):default;int n=bs.skins==null?1:bs.skins.Length;if(flags.Length<n)flags=flags.PadRight(n,'0');var locked=new List<int>();for(int i=0;i<n;i++)if(flags[i]!='1')locked.Add(i);if(locked.Count==0)return;int id=locked[UnityEngine.Random.Range(0,locked.Count)];char[] ch=flags.ToCharArray();ch[id]='1';s.openedSkins[b]=new string(ch);s.countSkins++;}
    private void HideBox() { if(background!=null)background.SetActive(false); }
    private void EndOpenBox() { openBox=false;if(finishOpenCanvas!=null)finishOpenCanvas.SetActive(true); }
    public void GetCoins(int count) { RecoveredRewardRuntime.Grant(TypeReward.Coins,count);if(moneyText!=null)moneyText.text=count.ToString(); }
    public void GetGems(int count) { RecoveredRewardRuntime.Grant(TypeReward.Gems,count);if(gemText!=null)gemText.text=count.ToString(); }
    public object GetRandomBrawlers(int count, bool opened) { var list=new List<BrawlersConfig.Brawler>();var s=RecoveredSaveRuntime.Saves;for(int i=0;i<Math.Min(48,s.unlockBrawlers.Length);i++)if(s.unlockBrawlers[i]==opened)list.Add((BrawlersConfig.Brawler)i);return list; }
    public void GetReward(BoxController.TypeReward typeReward, int count, object characterType, int inputSkin, bool isStarrDrop, bool isChaosDrop) { RecoveredRewardRuntime.Grant(typeReward,count,inputSkin); }
    private void GetActiveCanvases() { if(moneyOpenCanvas!=null)moneyOpenCanvas.SetActive(openedCoins>0);if(gemOpenCanvas!=null)gemOpenCanvas.SetActive(openedGems>0);if(expOpenCanvas!=null)expOpenCanvas.SetActive(openedExp>0);if(items!=null)items.SetActive(itemsNum>0);if(itemsText!=null)itemsText.text=Mathf.Max(0,itemsNum).ToString(); }

    public enum BoxType
    {
        Brawl = 0,
        Big = 1,
        Mega = 2,
        Omega = 3,
        BlingBox1 = 4,
        BlingBox2 = 5,
        BlingBox3 = 6,
        BlingBox4 = 7,
        BlingBox5 = 8
    }

    public enum TypeReward
    {
        Coins = 0,
        Gems = 1,
        Exp = 2,
        BoxBrawl = 3,
        BoxBig = 4,
        BoxMega = 5,
        Icon = 6,
        Brawler = 7,
        Skin = 8,
        StarrDrop = 9,
        StarrDropSuperRare = 10,
        StarrDropEpic = 11,
        StarrDropMythic = 12,
        StarrDropLegendary = 13,
        BoxOmega = 14,
        BlingBox1 = 15,
        BlingBox2 = 16,
        BlingBox3 = 17,
        BlingBox4 = 18,
        BlingBox5 = 19,
        AvatarAchivable = 20,
        AvatarBrawler = 21,
        Random = 22,
        ChaosDrop = 23,
        KeyResources = 24,
        KeySkin = 25,
        KeyBrawler = 26,
        PremiumPassPlus = 27,
        PremiumPass = 28
    }
}
