// FUNCTIONAL RECONSTRUCTION PHASE-7
using System.Collections.Generic;
using UnityEngine;
public partial class HotZone : MonoBehaviour
{
    public GameObject redProccess; public UnityEngine.UI.Image redFill; public GameObject redComplete; public float redProgress; public int redPrecents; public List<PersonController> reds; public int numRed;
    public GameObject blueProccess; public UnityEngine.UI.Image blueFill; public GameObject blueComplete; public float blueProgress; public int bluePrecents; public List<PersonController> blues; public int numBlue; public int numOfZones;
    private void Start(){reds=new List<PersonController>();blues=new List<PersonController>();UpdateUI();}
    private void FixedUpdate(){RemoveRed();RemoveBlue();numRed=reds.Count;numBlue=blues.Count;if(numRed>0&&numBlue==0){redProgress+=Time.fixedDeltaTime;while(redProgress>=1f){redProgress-=1f;redPrecents=Mathf.Min(100,redPrecents+1);if(HotZoneController.Instance!=null)HotZoneController.Instance.AddRedProgress();}}else if(numBlue>0&&numRed==0){blueProgress+=Time.fixedDeltaTime;while(blueProgress>=1f){blueProgress-=1f;bluePrecents=Mathf.Min(100,bluePrecents+1);if(HotZoneController.Instance!=null)HotZoneController.Instance.AddBlueProgress();}}UpdateUI();}
    private void OnTriggerEnter(Collider other){var p=other.GetComponentInParent<PersonController>();if(p==null)return;var list=ReconstructedModeRuntime.IsEnemyTeam(p)?reds:blues;if(!list.Contains(p))list.Add(p);}
    private void OnTriggerExit(Collider other){var p=other.GetComponentInParent<PersonController>();if(p==null)return;reds.Remove(p);blues.Remove(p);}
    public void RemoveRed(){reds.RemoveAll(p=>p==null||p.death);}
    public void RemoveBlue(){blues.RemoveAll(p=>p==null||p.death);}
    private void UpdateUI(){if(redFill!=null)redFill.fillAmount=Mathf.Clamp01(redPrecents/100f);if(blueFill!=null)blueFill.fillAmount=Mathf.Clamp01(bluePrecents/100f);if(redProccess!=null)redProccess.SetActive(numRed>0);if(blueProccess!=null)blueProccess.SetActive(numBlue>0);if(redComplete!=null)redComplete.SetActive(redPrecents>=100);if(blueComplete!=null)blueComplete.SetActive(bluePrecents>=100);}
}
