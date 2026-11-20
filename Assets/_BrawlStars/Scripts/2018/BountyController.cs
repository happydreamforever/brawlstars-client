// FUNCTIONAL RECONSTRUCTION PHASE-6
using System.Collections;
using UnityEngine;
public partial class BountyController : MonoBehaviour
{
    public static BountyController Instance;
    public TMPro.TextMeshProUGUI redProgressText; public GameObject redFirstStar; public TMPro.TextMeshProUGUI blueProgressText; public GameObject blueFirstStar; public TMPro.TextMeshProUGUI timerText; public TMPro.TextMeshProUGUI countdown; public GameObject end;
    public int blueStars; public int redStars; public int timer; public bool blueStarInBlueTeam; public bool endFlag; public bool winBlue;
    private void Awake(){Instance=this;}
    private void Start(){blueStars=redStars=0;endFlag=false;if(timer<=0)timer=ReconstructedModeRuntime.DefaultMatchSecondsFallback;UpdateUI();StartTimer();}
    public void UpdateUI(){if(redProgressText!=null)redProgressText.text=redStars.ToString();if(blueProgressText!=null)blueProgressText.text=blueStars.ToString();if(timerText!=null)timerText.text=ReconstructedModeRuntime.FormatTimer(timer);if(redFirstStar!=null)redFirstStar.SetActive(!blueStarInBlueTeam);if(blueFirstStar!=null)blueFirstStar.SetActive(blueStarInBlueTeam);}
    private void StartTimer(){StartCoroutine(ReconstructedModeRuntime.TickTimer(()=>timer,v=>timer=v,SetTimer,End));}
    private void SetTimer(){UpdateUI();}
    public void AddStar(bool enemy,int count){if(endFlag)return;count=Mathf.Max(1,count);if(enemy)redStars+=count;else blueStars+=count;UpdateUI();}
    public void SetBlueStar(bool enemy){blueStarInBlueTeam=!enemy;UpdateUI();}
    private void End(){if(endFlag)return;endFlag=true;winBlue=blueStars>=redStars;if(end!=null)end.SetActive(true);if(GameplayManager.Instance!=null){if(winBlue)GameplayManager.Instance.Win(1);else GameplayManager.Instance.Lose(1);}}
}
