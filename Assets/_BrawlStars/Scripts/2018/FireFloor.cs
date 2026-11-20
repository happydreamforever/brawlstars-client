// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/FireFloor.cs
// Metadata type index: 6889, token: 0x02000085

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class FireFloor : global::UnityEngine.MonoBehaviour
{
    public PersonController owner; // field token 0x040003FF
    public int damage; // field token 0x04000400
    public object personsInFire; // field token 0x04000401
    public object friendsInFire; // field token 0x04000402
    public object objectsInFire; // field token 0x04000403
    public DG.Tweening.Tween tween; // field token 0x04000404
    public UnityEngine.Vector3 startLocalScale; // field token 0x04000405
    public AttackEffect attackEffect; // field token 0x04000406
    public bool isLastFog; // field token 0x04000407
    public bool freeze; // field token 0x04000408
    public bool heal; // field token 0x04000409
    public float healCoef; // field token 0x0400040A
    public bool isPosion; // field token 0x0400040B
    public int poisonDamage; // field token 0x0400040C
    public float poisonDur; // field token 0x0400040D

    private readonly HashSet<PersonController> runtimePersons = new HashSet<PersonController>();
    private float nextDamageTick;
    private float expireAt = float.PositiveInfinity;

    private void Start() { startLocalScale=transform.localScale; nextDamageTick=Time.time; }
    public void Activate(PersonController owner, float duration, int damage, bool isPosion, int poisonDamage, float poisonDur)
    {
        this.owner=owner;this.damage=Mathf.Max(0,damage);this.isPosion=isPosion;this.poisonDamage=Mathf.Max(0,poisonDamage);this.poisonDur=Mathf.Max(0f,poisonDur);
        runtimePersons.Clear();gameObject.SetActive(true);transform.localScale=startLocalScale==Vector3.zero?transform.localScale:startLocalScale;expireAt=Time.time+Mathf.Max(0.05f,duration);nextDamageTick=Time.time;
    }
    private void FixedUpdate()
    {
        if(Time.time>=expireAt){runtimePersons.Clear();gameObject.SetActive(false);return;}if(Time.time<nextDamageTick)return;nextDamageTick=Time.time+0.5f;
        var copy=new List<PersonController>(runtimePersons);for(int i=0;i<copy.Count;i++){var p=copy[i];if(p==null||p.death){runtimePersons.Remove(p);continue;}bool opponent=owner==null||RecoveredConcreteRuntime.IsOpponent(owner,p);if(heal&&!opponent){p.Heal(Mathf.Max(1,Mathf.RoundToInt(Mathf.Max(1,p.startHP)*Mathf.Max(0.01f,healCoef))));continue;}if(!opponent)continue;p.GetHit(damage,owner,false);if(isPosion&&poisonDamage>0&&poisonDur>0f)p.Poison(poisonDamage,poisonDur,owner,true);if(freeze){p.speed=Mathf.Max(0.1f,p.speed*0.75f);}}
    }
    private void OnTriggerStay(global::UnityEngine.Collider other) { var p=RecoveredConcreteRuntime.PersonFromCollider(other);if(p!=null)runtimePersons.Add(p); }
    private void OnTriggerExit(global::UnityEngine.Collider other) { var p=RecoveredConcreteRuntime.PersonFromCollider(other);if(p!=null)runtimePersons.Remove(p); }
}
