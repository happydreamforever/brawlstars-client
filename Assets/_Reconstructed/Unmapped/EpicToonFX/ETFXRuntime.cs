using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EpicToonFX {
internal static class ETFXRuntime {
    public static List<GameObject> Objects(object source) {
        var r=new List<GameObject>(); if(source==null) return r;
        if(source is GameObject go){r.Add(go);return r;}
        if(source is GameObject[] ga){r.AddRange(ga);return r;}
        if(source is IEnumerable e) foreach(var x in e) if(x is GameObject g) r.Add(g);
        return r;
    }
    public static void ApplyOptions(GameObject go,bool disableLights,bool disableSound){
        if(!go)return; if(disableLights) foreach(var x in go.GetComponentsInChildren<Light>(true)) x.enabled=false;
        if(disableSound) foreach(var x in go.GetComponentsInChildren<AudioSource>(true)) x.enabled=false;
    }
    public static GameObject Spawn(List<GameObject> list,int index,Vector3 pos,Quaternion rot,bool dl,bool ds){
        if(list==null||list.Count==0)return null; index=((index%list.Count)+list.Count)%list.Count; var p=list[index]; if(!p)return null;
        var go=UnityEngine.Object.Instantiate(p,pos,rot); ApplyOptions(go,dl,ds); return go;
    }
    public static IEnumerator Delay(float seconds,Action action){if(seconds>0)yield return new WaitForSeconds(seconds); action?.Invoke();}
    public static IEnumerator Loop(float seconds,Action action){while(true){action?.Invoke();yield return new WaitForSeconds(Mathf.Max(.02f,seconds));}}
}
}