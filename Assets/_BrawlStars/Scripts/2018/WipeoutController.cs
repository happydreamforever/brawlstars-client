// FUNCTIONAL RECONSTRUCTION PHASE-6
using System.Collections;
using UnityEngine;
public partial class WipeoutController : MonoBehaviour
{
    public static WipeoutController Instance;
    public TMPro.TextMeshProUGUI redProgressText; public Transform redFillText;
    public TMPro.TextMeshProUGUI blueProgressText; public Transform blueFillText;
    public TMPro.TextMeshProUGUI timerText; public TMPro.TextMeshProUGUI countdown; public GameObject end;
    public int redKills; public int blueKills; public int timer; public bool endFlag; public bool winBlue;
    private void Awake(){ Instance=this; }
    private void Start(){ redKills=blueKills=0; endFlag=false; if(timer<=0) timer=ReconstructedModeRuntime.DefaultMatchSecondsFallback; UpdateUI(); StartTimer(); }
    public void UpdateUI(){ if(redProgressText!=null)redProgressText.text=redKills.ToString(); if(blueProgressText!=null)blueProgressText.text=blueKills.ToString(); ReconstructedModeRuntime.SetFill(redFillText, redKills/(float)ReconstructedModeRuntime.WipeoutKillTargetFallback); ReconstructedModeRuntime.SetFill(blueFillText, blueKills/(float)ReconstructedModeRuntime.WipeoutKillTargetFallback); if(timerText!=null)timerText.text=ReconstructedModeRuntime.FormatTimer(timer); }
    private void StartTimer(){ StartCoroutine(ReconstructedModeRuntime.TickTimer(()=>timer,v=>timer=v,SetTimer,End)); }
    private void SetTimer(){ UpdateUI(); }
    public void AddKill(bool enemy){ if(endFlag)return; if(enemy) redKills++; else blueKills++; UpdateUI(); if(Mathf.Max(redKills,blueKills)>=ReconstructedModeRuntime.WipeoutKillTargetFallback) End(); }
    private void End(){ if(endFlag)return; endFlag=true; winBlue=blueKills>=redKills; if(end!=null)end.SetActive(true); if(GameplayManager.Instance!=null){ if(winBlue)GameplayManager.Instance.Win(1); else GameplayManager.Instance.Lose(1);} }
}
