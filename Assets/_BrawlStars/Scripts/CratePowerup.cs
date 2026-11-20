// FUNCTIONAL RECONSTRUCTION PHASE-7
using System.Collections;
using UnityEngine;
public partial class CratePowerup : MonoBehaviour
{
    public PlayerInfo uiInfo; public GameObject visual; public GameObject explosionEffect; public int hp; public int startHP; public bool death; public Collider col; public bool spawnPowerup; public bool autoHp; public object afterHitAction; public GameObject poisonEffect; public MeshRenderer meshRenderer; public bool isPoison; public float poisonDuration; public int poisonDamage;
    private Coroutine poisonRoutine;
    private void Start(){col=col!=null?col:GetComponent<Collider>();meshRenderer=meshRenderer!=null?meshRenderer:GetComponent<MeshRenderer>();if(startHP<=0)startHP=Mathf.Max(1,hp);if(hp<=0)hp=startHP;death=false;UpdateHpUI();}
    public void GetHit(int damage,PersonController damager){if(death||damage<=0)return;hp=Mathf.Max(0,hp-damage);UpdateHpUI();if(hp<=0)Die();}
    private void Die(){if(death)return;death=true;hp=0;if(col!=null)col.enabled=false;if(visual!=null)visual.SetActive(false);if(explosionEffect!=null){var fx=Instantiate(explosionEffect,transform.position,transform.rotation);Destroy(fx,3f);}if(spawnPowerup&&ShowdownController.Instance!=null&&ShowdownController.Instance.gameObject.activeInHierarchy)ShowdownController.Instance.SpawnShowdownBooster(transform.position+Vector3.up*0.15f);UpdateHpUI();}
    protected void UpdateHpUI(){if(uiInfo==null)return;float f=startHP>0?Mathf.Clamp01((float)hp/startHP):0f;if(uiInfo.hp!=null)uiInfo.hp.fillAmount=f;if(uiInfo.hpBack!=null)uiInfo.hpBack.fillAmount=f;if(uiInfo.hpText!=null)uiInfo.hpText.text=Mathf.Max(0,hp).ToString();}
    public void Poison(int damage,float duration,PersonController killer,bool first){if(death||damage<=0||duration<=0)return;poisonDamage=damage;poisonDuration=duration;if(poisonRoutine!=null)StopCoroutine(poisonRoutine);poisonRoutine=StartCoroutine(PoisonFlow(killer));}
    private IEnumerator PoisonFlow(PersonController killer){isPoison=true;if(poisonEffect!=null)poisonEffect.SetActive(true);float t=0f;while(t<poisonDuration&&!death){yield return new WaitForSeconds(1f);t+=1f;GetHit(poisonDamage,killer);}isPoison=false;if(poisonEffect!=null)poisonEffect.SetActive(false);poisonRoutine=null;}
    private void SetColorMaterial(Color color){if(meshRenderer!=null&&meshRenderer.material!=null)meshRenderer.material.color=color;}
}
