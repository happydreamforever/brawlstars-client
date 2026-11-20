// FUNCTIONAL RECONSTRUCTION PHASE-6
using System.Collections;
using UnityEngine;
public partial class HotZoneController : MonoBehaviour
{
    public static HotZoneController Instance;
    public TMPro.TextMeshProUGUI redProgressText; public Transform redFillText; public TMPro.TextMeshProUGUI blueProgressText; public Transform blueFillText; public TMPro.TextMeshProUGUI timerText; public TMPro.TextMeshProUGUI countdown; public GameObject end;
    public int timer; public int redProgress; public int blueProgress; public HotZone[] hotZones; public bool endFlag; public bool winBlue;
    private void Awake(){Instance=this; hotZones=hotZones??System.Array.Empty<HotZone>();}
    private void Start(){if(timer<=0)timer=ReconstructedModeRuntime.DefaultMatchSecondsFallback;UpdateUI();StartTimer();}
    public void AddRedProgress(){if(endFlag)return;redProgress=Mathf.Min(ReconstructedModeRuntime.HotZoneProgressTargetFallback,redProgress+1);UpdateUI();if(redProgress>=ReconstructedModeRuntime.HotZoneProgressTargetFallback)End();}
    public void AddBlueProgress(){if(endFlag)return;blueProgress=Mathf.Min(ReconstructedModeRuntime.HotZoneProgressTargetFallback,blueProgress+1);UpdateUI();if(blueProgress>=ReconstructedModeRuntime.HotZoneProgressTargetFallback)End();}
    public void UpdateUI(){if(redProgressText!=null)redProgressText.text=redProgress+"%";if(blueProgressText!=null)blueProgressText.text=blueProgress+"%";ReconstructedModeRuntime.SetFill(redFillText,redProgress/100f);ReconstructedModeRuntime.SetFill(blueFillText,blueProgress/100f);if(timerText!=null)timerText.text=ReconstructedModeRuntime.FormatTimer(timer);}
    private void StartTimer(){StartCoroutine(ReconstructedModeRuntime.TickTimer(()=>timer,v=>timer=v,SetTimer,End));}
    private void SetTimer(){UpdateUI();}
    private void End(){if(endFlag)return;endFlag=true;winBlue=blueProgress>=redProgress;if(end!=null)end.SetActive(true);if(GameplayManager.Instance!=null){if(winBlue)GameplayManager.Instance.Win(1);else GameplayManager.Instance.Lose(1);}}
    public Vector3 GetRandomPointOnZone(bool enemy,int maxAttempts){if(hotZones!=null&&hotZones.Length>0){var z=hotZones[Random.Range(0,hotZones.Length)];if(z!=null){var c=z.GetComponent<Collider>();if(c!=null){var b=c.bounds;for(int i=0;i<Mathf.Max(1,maxAttempts);i++){var p=new Vector3(Random.Range(b.min.x,b.max.x),b.center.y,Random.Range(b.min.z,b.max.z));UnityEngine.AI.NavMeshHit hit;if(UnityEngine.AI.NavMesh.SamplePosition(p,out hit,2f,UnityEngine.AI.NavMesh.AllAreas))return hit.position;}return b.center;}}}return MapBuilder.Instance!=null?MapBuilder.Instance.GetRandomPointOnCenter(maxAttempts):transform.position;}
}
