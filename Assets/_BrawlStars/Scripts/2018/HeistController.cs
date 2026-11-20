// FUNCTIONAL RECONSTRUCTION PHASE-6
using System.Collections;
using UnityEngine;
public partial class HeistController : MonoBehaviour
{
    public static HeistController Instance;
    public TMPro.TextMeshProUGUI redProgressText; public Transform redFillText; public TMPro.TextMeshProUGUI blueProgressText; public Transform blueFillText; public TMPro.TextMeshProUGUI timerText; public TMPro.TextMeshProUGUI countdown; public GameObject end;
    public CratePowerup enemySafe; public CratePowerup friendSafe; public int timer; public bool endFlag; public bool winBlue;
    private void Awake(){Instance=this;}
    private void Start(){endFlag=false;if(timer<=0)timer=ReconstructedModeRuntime.DefaultMatchSecondsFallback;UpdateUI();StartTimer();}
    public void UpdateUI(){float friend=friendSafe!=null&&friendSafe.startHP>0?Mathf.Clamp01((float)friendSafe.hp/friendSafe.startHP):0f;float enemy=enemySafe!=null&&enemySafe.startHP>0?Mathf.Clamp01((float)enemySafe.hp/enemySafe.startHP):0f;if(blueProgressText!=null)blueProgressText.text=Mathf.RoundToInt(friend*100f)+"%";if(redProgressText!=null)redProgressText.text=Mathf.RoundToInt(enemy*100f)+"%";ReconstructedModeRuntime.SetFill(blueFillText,friend);ReconstructedModeRuntime.SetFill(redFillText,enemy);if(timerText!=null)timerText.text=ReconstructedModeRuntime.FormatTimer(timer);if(!endFlag&&((friendSafe!=null&&friendSafe.death)||(enemySafe!=null&&enemySafe.death)))End();}
    private void Update(){if(!endFlag)UpdateUI();}
    private void StartTimer(){StartCoroutine(ReconstructedModeRuntime.TickTimer(()=>timer,v=>timer=v,SetTimer,End));}
    private void SetTimer(){UpdateUI();}
    private void End(){if(endFlag)return;endFlag=true;float f=friendSafe!=null?friendSafe.hp:0;float e=enemySafe!=null?enemySafe.hp:0;winBlue=e<=0||(f>e);if(end!=null)end.SetActive(true);if(GameplayManager.Instance!=null){if(winBlue)GameplayManager.Instance.Win(1);else GameplayManager.Instance.Lose(1);}}
}
