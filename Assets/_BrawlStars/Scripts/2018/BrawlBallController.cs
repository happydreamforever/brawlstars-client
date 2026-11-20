// FUNCTIONAL RECONSTRUCTION PHASE-7
using System.Collections;
using UnityEngine;
public partial class BrawlBallController : MonoBehaviour
{
    public static BrawlBallController Instance; public Camera mainCamera; public Transform ball; public RectTransform arrowRect; public UnityEngine.UI.Image arrowColor; public float borderOffset; public RectTransform canvasRect; public TMPro.TextMeshProUGUI timerText; public TMPro.TextMeshProUGUI countdown; public GameObject end; public TMPro.TextMeshProUGUI blueScoreText; public TMPro.TextMeshProUGUI redScoreText; public GameObject getBallGlow; public TMPro.TextMeshProUGUI somebodyScoreText; public TMPro.TextMeshProUGUI postfix; public GameObject enemyGate; public GameObject friendGate; public int redScore; public int blueScore; public int timer; public BallController.State currentState; public bool endFlag; public bool winBlue;
    private void Awake(){Instance=this;}
    private void Start(){EnsureGoalTriggers();if(timer<=0)timer=ReconstructedModeRuntime.DefaultMatchSecondsFallback;redScore=blueScore=0;UpdateScore();StartTimer();}
    private void EnsureGoalTriggers(){AttachGoalTrigger(enemyGate,true);AttachGoalTrigger(friendGate,false);}
    private static void AttachGoalTrigger(GameObject gate,bool enemy){if(gate==null)return;var col=gate.GetComponent<Collider>();if(col!=null)col.isTrigger=true;var trigger=gate.GetComponent<ReconstructedBrawlBallGoalTrigger>();if(trigger==null)trigger=gate.AddComponent<ReconstructedBrawlBallGoalTrigger>();trigger.enemyGate=enemy;}
    private void FixedUpdate(){if(ball==null||arrowRect==null||canvasRect==null||mainCamera==null)return;Vector3 sp=mainCamera.WorldToScreenPoint(ball.position);bool off=sp.z<0||sp.x<borderOffset||sp.x>Screen.width-borderOffset||sp.y<borderOffset||sp.y>Screen.height-borderOffset;arrowRect.gameObject.SetActive(off);if(off){Vector2 p=new Vector2(Mathf.Clamp(sp.x,borderOffset,Screen.width-borderOffset),Mathf.Clamp(sp.y,borderOffset,Screen.height-borderOffset));arrowRect.position=p;}}
    private void StartTimer(){StartCoroutine(ReconstructedModeRuntime.TickTimer(()=>timer,v=>timer=v,SetTimer,End));}
    private void SetTimer(){if(timerText!=null)timerText.text=ReconstructedModeRuntime.FormatTimer(timer);}
    public void SetGetBall(bool playerHasBall){if(getBallGlow!=null)getBallGlow.SetActive(playerHasBall);currentState=playerHasBall?BallController.State.Friend:BallController.State.Default;}
    private void SetAllPlayersAlive(){ReconstructedModeRuntime.RespawnAll();}
    private void SetAllPlayersDie(){if(PlayersHolder.Instance!=null)PlayersHolder.Instance.SetAllPlayersDie();}
    private void SetAllPlayersStop(){if(PlayersHolder.Instance!=null)PlayersHolder.Instance.SetAllPlayersStop();}
    public void WinRound(string name){if(endFlag)return;blueScore++;if(somebodyScoreText!=null)somebodyScoreText.text=name??string.Empty;UpdateScore();if(blueScore>=ReconstructedModeRuntime.BrawlBallScoreTargetFallback){winBlue=true;End();}else ResetRound();}
    public void LoseRound(string name){if(endFlag)return;redScore++;if(somebodyScoreText!=null)somebodyScoreText.text=name??string.Empty;UpdateScore();if(redScore>=ReconstructedModeRuntime.BrawlBallScoreTargetFallback){winBlue=false;End();}else ResetRound();}
    private void ResetRound(){SetAllPlayersStop();ReconstructedModeRuntime.RespawnAll();var bc=BallController.Instance;if(bc!=null)bc.StartGameplay();}
    private void UpdateScore(){if(blueScoreText!=null)blueScoreText.text=blueScore.ToString();if(redScoreText!=null)redScoreText.text=redScore.ToString();}
    private void End(){if(endFlag)return;endFlag=true;if(blueScore!=redScore)winBlue=blueScore>redScore;if(end!=null)end.SetActive(true);SetAllPlayersStop();if(GameplayManager.Instance!=null){if(winBlue)GameplayManager.Instance.Win(1);else GameplayManager.Instance.Lose(1);}}
}
