// FUNCTIONAL RECONSTRUCTION PHASE-6
using System.Collections;
using UnityEngine;
public partial class GemGrabController : MonoBehaviour
{
    public static GemGrabController Instance; public Transform friendFill; public TMPro.TextMeshProUGUI friendGemCount; public GameObject friendFinishLight; public Transform enemyFill; public TMPro.TextMeshProUGUI enemyGemCount; public GameObject enemyFinishLight; public int friendGems; public int enemyGems; public GameObject gemSpawner; public Transform gemSpawnerLight; public GameObject[] gems; public GameObject blueTeam; public GameObject redTeam; public GameObject countdownStart; public TMPro.TextMeshProUGUI countdown; public GameObject end; public bool countdownRed; public bool countdownBlue; public DG.Tweening.Tween endFlow; public int countdownTimer; public int gemAim; public int allGems; public bool winBlue;
    private Coroutine countdownFlow;
    private void Awake(){Instance=this;if(gemAim<=0)gemAim=10;}
    private void Start(){UpdateGemCounts();}
    public void UpdateGemCounts(){friendGems=enemyGems=0;if(PlayersHolder.Instance!=null){if(PlayersHolder.Instance.friends!=null)foreach(var p in PlayersHolder.Instance.friends)if(p!=null&&!p.death)friendGems+=p.gemCount;if(PlayersHolder.Instance.enemies!=null)foreach(var p in PlayersHolder.Instance.enemies)if(p!=null&&!p.death)enemyGems+=p.gemCount;}if(friendGemCount!=null)friendGemCount.text=friendGems.ToString();if(enemyGemCount!=null)enemyGemCount.text=enemyGems.ToString();ReconstructedModeRuntime.SetFill(friendFill,friendGems/(float)gemAim);ReconstructedModeRuntime.SetFill(enemyFill,enemyGems/(float)gemAim);bool blue=friendGems>=gemAim,red=enemyGems>=gemAim;if(friendFinishLight!=null)friendFinishLight.SetActive(blue);if(enemyFinishLight!=null)enemyFinishLight.SetActive(red);if((blue||red)&&countdownFlow==null){winBlue=blue&&!red;countdownFlow=StartCoroutine(CountdownFlow());}else if(!blue&&!red&&countdownFlow!=null){StopCoroutine(countdownFlow);countdownFlow=null;EndCountdown();}}
    public void StartGameplay(){StartCoroutine(SpawnFlow());}
    private IEnumerator SpawnFlow(){while(enabled){SpawnRegulary();yield return new WaitForSeconds(7f);}}
    private void SpawnRegulary(){Vector3 p=gemSpawner!=null?gemSpawner.transform.position:(MapBuilder.Instance!=null?MapBuilder.Instance.mapCenter:transform.position);SpawnGem(p);}
    private void StartLight(){if(gemSpawnerLight!=null)gemSpawnerLight.gameObject.SetActive(true);}
    public void SpawnGems(Vector3 position,int num){for(int i=0;i<num;i++)SpawnGem(position+new Vector3(Random.Range(-.5f,.5f),0,Random.Range(-.5f,.5f)));}
    public void SpawnGem(Vector3 position){if(gems==null)return;foreach(var g in gems){if(g!=null&&!g.activeSelf){g.transform.position=position;g.SetActive(true);allGems++;return;}}}
    private bool IsRotationSafe(Vector3 origin,float yRotation){return true;}
    private IEnumerator CountdownFlow(){StartCountdown();countdownTimer=ReconstructedModeRuntime.GemGrabCountdownSecondsFallback;while(countdownTimer>0){SetCountdown();yield return new WaitForSeconds(1f);UpdateGemCountsNoRestart();if((winBlue&&friendGems<gemAim)||(!winBlue&&enemyGems<gemAim)){EndCountdown();countdownFlow=null;yield break;}countdownTimer--;}End();countdownFlow=null;}
    private void UpdateGemCountsNoRestart(){friendGems=enemyGems=0;if(PlayersHolder.Instance!=null){if(PlayersHolder.Instance.friends!=null)foreach(var p in PlayersHolder.Instance.friends)if(p!=null&&!p.death)friendGems+=p.gemCount;if(PlayersHolder.Instance.enemies!=null)foreach(var p in PlayersHolder.Instance.enemies)if(p!=null&&!p.death)enemyGems+=p.gemCount;}}
    private void StartCountdown(){if(countdownStart!=null)countdownStart.SetActive(true);}
    private void EndCountdown(){if(countdownStart!=null)countdownStart.SetActive(false);if(countdown!=null)countdown.text=string.Empty;}
    private void SetCountdown(){if(countdown!=null)countdown.text=countdownTimer.ToString();}
    private void End(){if(end!=null)end.SetActive(true);if(GameplayManager.Instance!=null){if(winBlue)GameplayManager.Instance.Win(1);else GameplayManager.Instance.Lose(1);}}
    public GameObject GetNearestGem(Vector3 position){GameObject best=null;float d=float.PositiveInfinity;if(gems!=null)foreach(var g in gems){if(g==null||!g.activeInHierarchy)continue;float x=(g.transform.position-position).sqrMagnitude;if(x<d){d=x;best=g;}}return best;}
}
