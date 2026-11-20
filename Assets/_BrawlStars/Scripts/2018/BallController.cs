// FUNCTIONAL RECONSTRUCTION PHASE-7
using UnityEngine;
public partial class BallController : MonoBehaviour
{
    public static BallController Instance; public Rigidbody rb; public Collider col; public Transform aim; public Animator animator; public int state; public PersonController lastThrower; public bool playerHasBall; public bool ballUsed; public bool firstHit; public bool scored; public bool triggered; public GameObject ignoredGameobject; public Transform visualTransform; public float rotationSpeed; public float radius; public Vector3 previousPosition; public Quaternion accumulatedWorldRotation; public GameObject conffeti;
    private Vector3 spawnPosition;
    private void Awake(){Instance=this;rb=rb!=null?rb:GetComponent<Rigidbody>();col=col!=null?col:GetComponent<Collider>();spawnPosition=transform.position;}
    public void CaptureSpawnPosition(){spawnPosition=transform.position;previousPosition=transform.position;}
    public void StartGameplay(){scored=false;ballUsed=false;playerHasBall=false;lastThrower=null;transform.SetParent(null);transform.position=spawnPosition;if(rb!=null){rb.isKinematic=false;rb.linearVelocity=Vector3.zero;rb.angularVelocity=Vector3.zero;}if(col!=null)col.enabled=true;state=(int)State.Default;}
    private void OnCollisionEnter(Collision collision){if(collision==null)return;}
    private void OnTriggerStay(Collider other){if(playerHasBall||scored||other==null)return;var p=other.GetComponentInParent<PersonController>();if(p==null||p.death)return;lastThrower=p;playerHasBall=true;p.hasBall=true;state=(int)(ReconstructedModeRuntime.IsEnemyTeam(p)?State.Enemy:State.Friend);transform.SetParent(p.transform,true);transform.localPosition=new Vector3(0f,0.8f,0.35f);if(rb!=null){rb.linearVelocity=Vector3.zero;rb.isKinematic=true;}if(col!=null)col.enabled=false;if(BrawlBallController.Instance!=null)BrawlBallController.Instance.SetGetBall(p is PlayerController);}
    public void ThrowBall(Vector3 startPos,Quaternion aimRotation,float powerThrow){if(lastThrower!=null)lastThrower.hasBall=false;transform.SetParent(null);transform.position=startPos;playerHasBall=false;ballUsed=true;if(rb!=null){rb.isKinematic=false;rb.linearVelocity=(aimRotation*Vector3.forward)*Mathf.Max(1f,powerThrow);}if(col!=null)col.enabled=true;if(BrawlBallController.Instance!=null)BrawlBallController.Instance.SetGetBall(false);}
    private void Start(){StartGameplay();}
    private void FixedUpdate(){if(visualTransform!=null&&!playerHasBall){Vector3 delta=transform.position-previousPosition;float dist=delta.magnitude;if(dist>0.0001f){float angle=(dist/Mathf.Max(.01f,radius))*Mathf.Rad2Deg;Vector3 axis=Vector3.Cross(Vector3.up,delta.normalized);accumulatedWorldRotation=Quaternion.AngleAxis(angle,axis)*accumulatedWorldRotation;visualTransform.rotation=accumulatedWorldRotation;}previousPosition=transform.position;}}
    public void NoOwner(Transform owner){if(lastThrower!=null&&owner==lastThrower.transform)lastThrower=null;playerHasBall=false;transform.SetParent(null);if(rb!=null)rb.isKinematic=false;if(col!=null)col.enabled=true;}
    public void Goal(PersonController scorer,bool toEnemy){if(scored)return;scored=true;if(conffeti!=null)Instantiate(conffeti,transform.position,Quaternion.identity);string n=scorer!=null&&scorer.playerInfo!=null&&scorer.playerInfo.namee!=null?scorer.playerInfo.namee.text:"";if(BrawlBallController.Instance!=null){if(toEnemy)BrawlBallController.Instance.WinRound(n);else BrawlBallController.Instance.LoseRound(n);}StartGameplay();}
    public enum State{Default=0,Enemy=1,Friend=2,None=3}
}
