// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata + serialized-type recovery + adjacent v39 Il2CppType reference recovery. Method bodies are reconstructed from recovered client contracts, serialized state, and recovered client behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/StarrDropController.cs
// Metadata type index: 6970, token: 0x020000D5

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class StarrDropController : global::UnityEngine.MonoBehaviour
{
    public StarrDropController Instance; // field token 0x040006AC
    public UnityEngine.Transform canvasForMobile; // field token 0x040006AD
    public UnityEngine.Transform canvas; // field token 0x040006AE
    // field object activeСanvases (token 0x040006AF)
    public UnityEngine.Animator starrAnimator; // field token 0x040006B0
    public UnityEngine.GameObject starrCanvas; // field token 0x040006B1
    public UnityEngine.GameObject notLastSection; // field token 0x040006B2
    public UnityEngine.GameObject lastSection; // field token 0x040006B3
    public UnityEngine.Transform openShine; // field token 0x040006B4
    public UnityEngine.Transform tapGlowCircle; // field token 0x040006B5
    public UnityEngine.GameObject[] canvasStages; // field token 0x040006B6
    public Gacha[] gachaStages; // field token 0x040006B7 // TypeTree recovered: Gacha
    public int currentGacha; // field token 0x040006B8
    public int stage; // field token 0x040006B9
    public int startStage; // field token 0x040006BA
    public bool skipStartTap; // field token 0x040006BB
    public DG.Tweening.Tween tapGlowTween; // field token 0x040006BC
    public int numStarrs; // field token 0x040006BD

    private void Awake() {

        Instance=this;RecoveredSaveRuntime.Initialize();

    }
    private void Start() {
        if(ConfigHolder.Instance!=null&&ConfigHolder.Instance.starrDropConfig!=null)SetGacha();
    }
    public void GetStarrDrops(int stage, int count) {
        this.stage=Mathf.Max(0,stage);startStage=this.stage;numStarrs=Mathf.Max(1,count);this.skipStartTap=false;GetStarrDrop(this.stage,false);
    }
    public void GetStarrDrop(int stage, bool skipStartTap) {
        this.stage=Mathf.Max(0,stage);this.skipStartTap=skipStartTap;if(starrCanvas!=null)starrCanvas.SetActive(true);SetGacha();if(skipStartTap)Open();
    }
    private void Update() {
        if(starrCanvas!=null&&starrCanvas.activeInHierarchy&&Input.GetMouseButtonDown(0))Open();
    }
    private void Open() {
        var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.starrDropConfig:null;if(cfg==null||cfg.starrDrops==null||cfg.starrDrops.Length==0){RecoveredRewardRuntime.Grant(BoxController.TypeReward.StarrDrop,1);CheckAnotherStarr();return;}int idx=Mathf.Clamp(stage,0,cfg.starrDrops.Length-1);var rewards=cfg.starrDrops[idx].rewards;if(rewards!=null&&rewards.Length>0){float total=0f;for(int i=0;i<rewards.Length;i++)total+=Mathf.Max(0f,rewards[i].chance);float roll=UnityEngine.Random.value*Mathf.Max(0.0001f,total);int pick=rewards.Length-1;for(int i=0;i<rewards.Length;i++){roll-=Mathf.Max(0f,rewards[i].chance);if(roll<=0f){pick=i;break;}}RecoveredRewardRuntime.Grant(rewards[pick].reward,Mathf.Max(1,rewards[pick].countReward));}RecoveredSaveRuntime.Saves.countStarrDrops++;RecoveredSaveRuntime.Save();CheckAnotherStarr();
    }
    public void CheckAnotherStarr() {
        numStarrs=Mathf.Max(0,numStarrs-1);if(numStarrs>0){stage=startStage;SetGacha();}else if(starrCanvas!=null)starrCanvas.SetActive(false);
    }
    private bool CheckStageUp() {
        var cfg=ConfigHolder.Instance!=null?ConfigHolder.Instance.starrDropConfig:null;if(cfg==null||cfg.starrDrops==null||stage+1>=cfg.starrDrops.Length)return false;float chance=Mathf.Clamp01(cfg.starrDrops[stage+1].chance);if(UnityEngine.Random.value<=chance){stage++;return true;}return false;
    }
    private void SetGacha() {
        currentGacha=Mathf.Clamp(stage,0,Mathf.Max(0,gachaStages!=null?gachaStages.Length-1:0));if(canvasStages!=null)for(int i=0;i<canvasStages.Length;i++)if(canvasStages[i]!=null)canvasStages[i].SetActive(i==currentGacha);if(gachaStages!=null)for(int i=0;i<gachaStages.Length;i++){if(gachaStages[i].now!=null)gachaStages[i].now.SetActive(i==currentGacha);if(gachaStages[i].notOpen!=null)gachaStages[i].notOpen.SetActive(i>currentGacha);}if(notLastSection!=null)notLastSection.SetActive(numStarrs>1);if(lastSection!=null)lastSection.SetActive(numStarrs<=1);
    }

    [System.Serializable]
    public struct Gacha
    {
        public UnityEngine.GameObject notOpen;
        public UnityEngine.GameObject now;
    }
}
