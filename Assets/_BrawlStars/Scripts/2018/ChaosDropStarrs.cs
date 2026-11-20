// AUTO-RECONSTRUCTED PHASE-4 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/ChaosDropStarrs.cs
// Metadata type index: 6843, token: 0x02000050

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ChaosDropStarrs : global::UnityEngine.MonoBehaviour
{
    public UnityEngine.GameObject[] rareStarrs; // field token 0x040002BC
    public UnityEngine.GameObject[] superRareStarrs; // field token 0x040002BD
    public UnityEngine.GameObject[] epicStarrs; // field token 0x040002BE
    public UnityEngine.GameObject[] mythicStarrs; // field token 0x040002BF
    public UnityEngine.GameObject[] legendaryStarrs; // field token 0x040002C0
    public UnityEngine.GameObject[] ultraStarrs; // field token 0x040002C1
    public UnityEngine.UI.Image[] flipStarrs; // field token 0x040002C2 // TypeTree recovered: vector
    public global::UnityEngine.Color rareColor; // field token 0x040002C3
    public global::UnityEngine.Color superRareColor; // field token 0x040002C4
    public global::UnityEngine.Color epicColor; // field token 0x040002C5
    public global::UnityEngine.Color mythicColor; // field token 0x040002C6
    public global::UnityEngine.Color legendaryColor; // field token 0x040002C7
    public global::UnityEngine.Color ultraColor; // field token 0x040002C8
    public UnityEngine.GameObject[] superStartAnim; // field token 0x040002C9
    public UnityEngine.GameObject[] epicStartAnim; // field token 0x040002CA
    public UnityEngine.GameObject[] mythicStartAnim; // field token 0x040002CB
    public UnityEngine.GameObject[] legendaryStartAnim; // field token 0x040002CC
    public UnityEngine.GameObject[] ultraStartAnim; // field token 0x040002CD
    public object rareAnimators; // field token 0x040002CE
    public object superAnimators; // field token 0x040002CF
    public object epicAnimators; // field token 0x040002D0
    public object mythicAnimators; // field token 0x040002D1
    public object legendaryAnimators; // field token 0x040002D2
    public object ultraAnimators; // field token 0x040002D3
    public UnityEngine.UI.Image[] glowOpenAnim; // field token 0x040002D4 // TypeTree recovered: vector
    public global::UnityEngine.Color rareColorOpenAnim; // field token 0x040002D5
    public global::UnityEngine.Color superRareColorOpenAnim; // field token 0x040002D6
    public global::UnityEngine.Color epicColorOpenAnim; // field token 0x040002D7
    public global::UnityEngine.Color mythicColorOpenAnim; // field token 0x040002D8
    public global::UnityEngine.Color legendaryColorOpenAnim; // field token 0x040002D9
    public global::UnityEngine.Color ultraColorOpenAnim; // field token 0x040002DA

    private ChaosDropController.Rarity currentRarity;
    private void Awake() { currentRarity=ChaosDropController.Rarity.Rare; }
    private void Start() { SetRarity(currentRarity,false); }
    public void Flip() { if(flipStarrs==null)return;for(int i=0;i<flipStarrs.Length;i++)if(flipStarrs[i]!=null)flipStarrs[i].transform.localScale=new Vector3(-flipStarrs[i].transform.localScale.x,flipStarrs[i].transform.localScale.y,flipStarrs[i].transform.localScale.z); }
    public void SetRarity(ChaosDropController.Rarity rarity, bool upgradeAnim) { currentRarity=rarity;GameObject[][] groups={rareStarrs,superRareStarrs,epicStarrs,mythicStarrs,legendaryStarrs,ultraStarrs};for(int g=0;g<groups.Length;g++)RecoveredConcreteRuntime.SetGameObjects(groups[g],g==(int)rarity);Color[] colors={rareColor,superRareColor,epicColor,mythicColor,legendaryColor,ultraColor};if(flipStarrs!=null)RecoveredConcreteRuntime.SetImageColor(flipStarrs,colors[Mathf.Clamp((int)rarity,0,colors.Length-1)]);if(upgradeAnim){GameObject[][] anim={null,superStartAnim,epicStartAnim,mythicStartAnim,legendaryStartAnim,ultraStartAnim};if((int)rarity<anim.Length)RecoveredConcreteRuntime.SetGameObjects(anim[(int)rarity],true);} }
    public void OpenAnim() { Color[] c={rareColorOpenAnim,superRareColorOpenAnim,epicColorOpenAnim,mythicColorOpenAnim,legendaryColorOpenAnim,ultraColorOpenAnim};if(glowOpenAnim!=null)RecoveredConcreteRuntime.SetImageColor(glowOpenAnim,c[Mathf.Clamp((int)currentRarity,0,c.Length-1)]); }
}
