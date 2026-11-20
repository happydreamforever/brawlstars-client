// FUNCTIONAL RECONSTRUCTION PHASE-6
using UnityEngine;
public partial class KnockoutController : MonoBehaviour
{
    public static KnockoutController Instance; public GameObject roundWin; public GameObject roundLose; public GameObject gameEnd; public PlayerAvatar[] friends; public PlayerAvatar[] enemies; public Round[] rounds; public int currentRound; public int wins; private int losses;
    private void Awake(){Instance=this;}
    private void Start(){currentRound=0;wins=0;losses=0;RefreshRoundUI();}
    public void KillPlayer(PersonController person){if(person==null)return;bool enemy=ReconstructedModeRuntime.IsEnemyTeam(person);var arr=enemy?enemies:friends;if(arr!=null){for(int i=0;i<arr.Length;i++){if(arr[i].killed!=null&&!arr[i].killed.activeSelf){arr[i].killed.SetActive(true);break;}}}CheckRoundEnd();}
    private void CheckRoundEnd(){int blue=Alive(false),red=Alive(true);if(red==0&&blue>0)WinRound();else if(blue==0&&red>0)LoseRound();}
    private int Alive(bool enemy){int n=0;if(PlayersHolder.Instance==null)return n;if(enemy){if(PlayersHolder.Instance.enemies!=null)foreach(var p in PlayersHolder.Instance.enemies)if(p!=null&&!p.death)n++;}else{if(PlayersHolder.Instance.friends!=null)foreach(var p in PlayersHolder.Instance.friends)if(p!=null&&!p.death)n++;}return n;}
    private void SetAllPlayersAlive(){ReconstructedModeRuntime.RespawnAll();if(friends!=null)foreach(var a in friends)if(a.killed!=null)a.killed.SetActive(false);if(enemies!=null)foreach(var a in enemies)if(a.killed!=null)a.killed.SetActive(false);}
    private void SetAllPlayersDie(){if(PlayersHolder.Instance!=null)PlayersHolder.Instance.SetAllPlayersDie();}
    private void SetAllPlayersStop(){if(PlayersHolder.Instance!=null)PlayersHolder.Instance.SetAllPlayersStop();}
    public void WinRound(){wins++;if(roundWin!=null)roundWin.SetActive(true);AdvanceRound();}
    public void LoseRound(){losses++;if(roundLose!=null)roundLose.SetActive(true);AdvanceRound();}
    private void AdvanceRound(){SetAllPlayersStop();currentRound++;RefreshRoundUI();if(wins>=ReconstructedModeRuntime.KnockoutRoundWinsFallback||losses>=ReconstructedModeRuntime.KnockoutRoundWinsFallback)EndGame();else SetAllPlayersAlive();}
    private void RefreshRoundUI(){if(rounds==null)return;for(int i=0;i<rounds.Length;i++){if(rounds[i].current!=null)rounds[i].current.SetActive(i==currentRound);if(rounds[i].nonCurrent!=null)rounds[i].nonCurrent.SetActive(i!=currentRound);if(rounds[i].win!=null)rounds[i].win.SetActive(i<wins);if(rounds[i].lose!=null)rounds[i].lose.SetActive(i<losses);}}
    public void EndGame(){if(gameEnd!=null)gameEnd.SetActive(true);if(GameplayManager.Instance!=null){if(wins>losses)GameplayManager.Instance.Win(1);else GameplayManager.Instance.Lose(1);}}
    [System.Serializable]
    public struct Round{public GameObject current;public GameObject nonCurrent;public GameObject win;public GameObject lose;}
    [System.Serializable]
    public struct PlayerAvatar{public UnityEngine.UI.Image portrait;public RectTransform portraitRectTransform;public GameObject killed;}
}
