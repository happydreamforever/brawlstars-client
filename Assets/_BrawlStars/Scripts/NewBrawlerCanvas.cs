// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/NewBrawlerCanvas.cs
// Metadata type index: 7030, token: 0x02000110

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class NewBrawlerCanvas : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.Material newBrawler; // field token 0x04000890
    public global::UnityEngine.Material brawler; // field token 0x04000891
    public UnityEngine.GameObject[] lines; // field token 0x04000892
    public int chanceLine; // field token 0x04000893
    public bool side; // field token 0x04000894
    public UnityEngine.Transform characterTransform; // field token 0x04000895
    public UnityEngine.GameObject descriptionScreen; // field token 0x04000896
    public UnityEngine.Vector3 startPos; // field token 0x04000897
    public UnityEngine.Vector3 finishPos; // field token 0x04000898
    public float startRotate; // field token 0x04000899
    public float finishRotate; // field token 0x0400089A
    public float duration; // field token 0x0400089B
    public float firstDuration; // field token 0x0400089C
    public float descriptionRotate; // field token 0x0400089D
    public UnityEngine.Vector3 descriptionPos; // field token 0x0400089E
    public float descriptionDuration; // field token 0x0400089F
    public float time; // field token 0x040008A0
    public bool description; // field token 0x040008A1
    public BrawlersConfig.BrawlerStruct character; // field token 0x040008A2
    public TMPro.TextMeshProUGUI nameText; // field token 0x040008A3
    public TMPro.TextMeshProUGUI descriptionText; // field token 0x040008A4
    public UnityEngine.GameObject[] rarity; // field token 0x040008A5
    public UnityEngine.GameObject[] brawlerType; // field token 0x040008A6
    public bool brawlerActiveInStart; // field token 0x040008A7
    public BrawlerRootHolder brawlerRootHolder; // field token 0x040008A8
    public global::UnityEngine.Material brawlerMaterial; // field token 0x040008A9
    public UnityEngine.GameObject skinBack; // field token 0x040008AA
    public UnityEngine.GameObject skinText; // field token 0x040008AB
    public UnityEngine.GameObject newBrawlerText; // field token 0x040008AC
    public int skin; // field token 0x040008AD
    public bool brawlerReady; // field token 0x040008AE
    public int loadRequestId; // field token 0x040008AF
    public string OutlineMaskShaderName; // field token 0x040008B0
    public string OutlineFillShaderName; // field token 0x040008B1

    public void Activate(BrawlersConfig.BrawlerStruct character, int skin) { this.character=character;this.skin=skin;brawlerReady=false;description=false;time=0f;loadRequestId++;int request=loadRequestId;if(nameText!=null)nameText.text=character.name;if(descriptionText!=null){string text="";if(character.descriptions!=null&&character.descriptions.Length>0)text=character.descriptions[0].text;descriptionText.text=text;}RecoveredConcreteRuntime.SetGameObjects(rarity,(int)character.brawlRarity);RecoveredConcreteRuntime.SetGameObjects(brawlerType,(int)character.brawlerType);if(skinBack!=null)skinBack.SetActive(skin>=0);if(skinText!=null)skinText.SetActive(skin>=0);if(newBrawlerText!=null)newBrawlerText.SetActive(skin<0);if(descriptionScreen!=null)descriptionScreen.SetActive(false);if(characterTransform!=null)RecoveredConcreteRuntime.DestroyChildren(characterTransform);var prefab=RecoveredBundleRuntime.LoadBrawlerPrefab(character.brawler);if(request==loadRequestId&&prefab!=null){var instance=Instantiate(prefab,characterTransform,false);RecoveredBundleRuntime.PrepareBrawlerInstance(instance,character.brawler,Mathf.Max(0,skin));OnBrawlerLoaded(request,instance);}else if(prefab==null)Debug.LogWarning("Reveal brawler load failed: "+character.brawler);PrepareAnimationTransform(); }
    private void OnBrawlerLoaded(int requestId, global::UnityEngine.GameObject instance) { if(requestId!=loadRequestId||instance==null){if(instance!=null)Destroy(instance);return;}instance.transform.localScale=Vector3.one;brawlerRootHolder=instance.GetComponentInChildren<BrawlerRootHolder>(true);brawlerReady=true;SetSkin();SetDefaultMaterial();PrepareAnimationTransform(); }
    private void PrepareAnimationTransform() { if(characterTransform==null)return;characterTransform.localPosition=startPos;characterTransform.localRotation=Quaternion.Euler(0f,startRotate,0f);time=0f; }
    private bool SetSkin() { if(brawlerRootHolder==null)return false;if(skin>=0)brawlerRootHolder.SetSkin(skin);else brawlerRootHolder.NoSkin();return true; }
    private static bool TryGetAlpha(global::UnityEngine.Material mat, object alpha) { return mat!=null&&(mat.HasProperty("_BaseColor")||mat.HasProperty("_Color")); }
    private void Update() { if(!brawlerReady||characterTransform==null)return;float d=Mathf.Max(.01f,description?descriptionDuration:duration);time=Mathf.Clamp01(time+Time.deltaTime/d);Vector3 targetPos=description?descriptionPos:finishPos;float targetRot=description?descriptionRotate:finishRotate;characterTransform.localPosition=Vector3.Lerp(characterTransform.localPosition,targetPos,time);var e=characterTransform.localEulerAngles;e.y=Mathf.LerpAngle(e.y,targetRot,time);characterTransform.localEulerAngles=e; }
    public void Tap() { if(!brawlerReady)return;if(description)DeactiveDescription();else ActiveDescription(); }
    private void FixedUpdate() { if(lines!=null&&lines.Length>0&&UnityEngine.Random.Range(0,Mathf.Max(1,chanceLine))==0){int i=UnityEngine.Random.Range(0,lines.Length);if(lines[i]!=null)lines[i].SetActive(true);} }
    public void ActiveDescription() { description=true;time=0f;if(descriptionScreen!=null)descriptionScreen.SetActive(true); }
    public void DeactiveDescription() { description=false;time=0f;if(descriptionScreen!=null)descriptionScreen.SetActive(false); }
    public void SetDefaultMaterial() { if(characterTransform==null)return;var rs=characterTransform.GetComponentsInChildren<Renderer>(true);for(int i=0;i<rs.Length;i++){var mats=rs[i].materials;for(int j=0;j<mats.Length;j++){if(mats[j]==null)continue;if(brawlerMaterial!=null)mats[j]=brawlerMaterial;else if(brawler!=null)mats[j]=brawler;}rs[i].materials=mats;} }

}
