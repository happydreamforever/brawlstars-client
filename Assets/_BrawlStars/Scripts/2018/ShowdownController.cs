// FUNCTIONAL RECONSTRUCTION PHASE-7
using System.Collections.Generic;
using UnityEngine;
public partial class ShowdownController : MonoBehaviour
{
    public static ShowdownController Instance; public TMPro.TextMeshProUGUI playersLeftText; public GameObject lastPair; public GameObject[] showdownBoosts; public List<PersonController> players;
    private void Awake(){Instance=this;players=new List<PersonController>();}
    public void AddPlayer(PersonController person){if(person!=null&&!players.Contains(person))players.Add(person);UpdatePlayersCounter();}
    public void RemovePlayer(PersonController person){if(person!=null)players.Remove(person);UpdatePlayersCounter();PlayerDie();}
    private void Start(){ResetBoostPool();players.Clear();if(PlayersHolder.Instance!=null){if(PlayersHolder.Instance.friends!=null)foreach(var p in PlayersHolder.Instance.friends)AddPlayer(p);if(PlayersHolder.Instance.enemies!=null)foreach(var p in PlayersHolder.Instance.enemies)AddPlayer(p);}UpdatePlayersCounter();}
    private void UpdatePlayersCounter(){players.RemoveAll(p=>p==null||p.death);if(playersLeftText!=null)playersLeftText.text=players.Count.ToString();if(lastPair!=null)lastPair.SetActive(players.Count<=2&&players.Count>1);}
    public void PlayerDie(){UpdatePlayersCounter();if(players.Count<=1){var survivor=players.Count==1?players[0]:null;if(survivor is PlayerController|| (survivor!=null&&!ReconstructedModeRuntime.IsEnemyTeam(survivor)))Win();else Lose();}}
    public void Win(){if(GameplayManager.Instance!=null)GameplayManager.Instance.Win(1);}
    public void Lose(){if(GameplayManager.Instance!=null)GameplayManager.Instance.Lose(1);}
    public void ResetBoostPool(){if(showdownBoosts==null)return;for(int i=0;i<showdownBoosts.Length;i++)if(showdownBoosts[i]!=null)showdownBoosts[i].SetActive(false);}
    public void SpawnShowdownBoosters(Vector3 position,int num){for(int i=0;i<num;i++)SpawnShowdownBooster(position+Random.insideUnitSphere*0.7f);}
    public void SpawnShowdownBooster(Vector3 position){if(showdownBoosts==null)return;foreach(var go in showdownBoosts){if(go!=null&&!go.activeSelf){go.transform.position=position;go.SetActive(true);return;}}}
    private bool IsRotationSafe(Vector3 origin,float yRotation){return true;}
}
