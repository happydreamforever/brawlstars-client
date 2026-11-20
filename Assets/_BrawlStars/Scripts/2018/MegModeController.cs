// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/MegModeController.cs
// Metadata type index: 6929, token: 0x020000AC

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class MegModeController : global::UnityEngine.MonoBehaviour
{
    public MegModeController.FormSettings pilot; // field token 0x04000556
    public MegModeController.FormSettings mecha; // field token 0x04000557
    public UnityEngine.GameObject swipeVisual; // field token 0x04000558
    public UnityEngine.AudioClip transformSound; // field token 0x04000559
    public UnityEngine.AudioClip mechaDestroyedSound; // field token 0x0400055A
    public UnityEngine.AudioClip swipeSound; // field token 0x0400055B
    public PersonController owner; // field token 0x0400055C
    public bool isMecha; // field token 0x0400055D

    public bool IsMecha { get { return isMecha; } }

    public void InitializeGameplay(PersonController person) { owner=person; SetForm(pilot,false,true); }
    public void PrepareRespawn(PersonController person) { owner=person; SetForm(pilot,false,false); if(owner!=null){ owner.hp=owner.startHP; owner.death=false; } }
    public bool TryEject(PersonController person) { if(!isMecha) return false; owner=person!=null?person:owner; if(mechaDestroyedSound!=null) AudioSource.PlayClipAtPoint(mechaDestroyedSound, transform.position); SetForm(pilot,false,true); return true; }
    public void ActivateSuper(PersonController person, int damage, float distance) { owner=person!=null?person:owner; if(owner==null)return; if(isMecha) ActivateSwipe(owner,damage,Mathf.Max(1.5f,distance)); else { if(transformSound!=null) AudioSource.PlayClipAtPoint(transformSound,owner.transform.position); SetForm(mecha,true,true); } }
    public void SetBool(string parameter, bool value) { SetBoolIfPresent(isMecha?mecha.animator:pilot.animator,parameter,value); SetBoolIfPresent(isMecha?mecha.secondaryAnimator:pilot.secondaryAnimator,parameter,value); }
    public void SetTrigger(string parameter) { SetTriggerIfPresent(isMecha?mecha.animator:pilot.animator,parameter); SetTriggerIfPresent(isMecha?mecha.secondaryAnimator:pilot.secondaryAnimator,parameter); }
    public bool HasParameter(string parameter) { return HasParameter(isMecha?mecha.animator:pilot.animator,parameter,AnimatorControllerParameterType.Bool)||HasParameter(isMecha?mecha.animator:pilot.animator,parameter,AnimatorControllerParameterType.Trigger); }
    private void SetForm(MegModeController.FormSettings form, bool mechaForm, bool playIdle) { isMecha=mechaForm; if(pilot.root!=null)pilot.root.SetActive(!mechaForm); if(mecha.root!=null)mecha.root.SetActive(mechaForm); if(owner!=null){ owner.ApplyMegForm(form); if(form.root!=null){ var h=form.root.GetComponentInChildren<BrawlerRootHolder>(true); if(h!=null)owner.rootHolder=h; } } if(playIdle){PlayIfPresent(form.animator,"Idle");PlayIfPresent(form.secondaryAnimator,"Idle");} }
    private void ActivateSwipe(PersonController person, int damage, float radius) { if(swipeVisual!=null){swipeVisual.SetActive(false);swipeVisual.SetActive(true);} if(swipeSound!=null)AudioSource.PlayClipAtPoint(swipeSound,person.transform.position); var hits=RecoveredConcreteRuntime.PersonsInRadius(person.transform.position,radius); for(int i=0;i<hits.Count;i++){var t=hits[i];if(IsOpponent(person,t)){t.GetHit(Mathf.Max(1,damage),person,true);RecoveredConcreteRuntime.PushFrom(t,person.transform.position,1.5f,.25f);}} }
    private static bool IsOpponent(PersonController source, PersonController target) { return RecoveredConcreteRuntime.IsOpponent(source,target); }
    private static void SetBoolIfPresent(global::UnityEngine.Animator target, string parameter, bool value) { RecoveredConcreteRuntime.SetAnimatorBool(target,parameter,value); }
    private static void SetTriggerIfPresent(global::UnityEngine.Animator target, string parameter) { RecoveredConcreteRuntime.SetAnimatorTrigger(target,parameter); }
    private static bool HasParameter(global::UnityEngine.Animator target, string parameter, global::UnityEngine.AnimatorControllerParameterType type) { return RecoveredConcreteRuntime.HasAnimatorParameter(target,parameter,type); }
    private static void PlayIfPresent(global::UnityEngine.Animator target, string state) { RecoveredConcreteRuntime.PlayAnimatorState(target,state); }

    public class FormSettings
    {
        public UnityEngine.GameObject root;
        public UnityEngine.Animator animator;
        public UnityEngine.Animator secondaryAnimator;
        public UnityEngine.Transform spineAim;
        public object spineRotationConstraint;
        public AttackEffect[] attackEffects;
        public int numAttacks;
        public int hp;
        public float speed;
        public int attackDamage;
        public float attackDistance;
        public float attackReload;
        public float attackDuration;
        public float bulletSpeed;
        public float attackDelayBeforeShot;
        public float attackDelayBetweenShots;
        public float superDistance;
        public float superDuration;
        public float superDelayBeforeShot;
        public float superChargeFromHit;
        public float superChargeFromSuperHit;
        public float heightUI;
    }
}
