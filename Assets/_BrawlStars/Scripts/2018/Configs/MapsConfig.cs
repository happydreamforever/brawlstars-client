// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Configs/MapsConfig.cs
// Metadata type index: 6873, token: 0x02000072

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class MapsConfig : global::UnityEngine.ScriptableObject
{
    public MapsConfig.MapObject[] mapObjects; // field token 0x040003AA
    public MapsConfig.Map[] maps; // field token 0x040003AB



    public enum Location
    {
        Any = 0,
        Dust = 1,
        Mine = 2,
        Football = 3
    }

    [System.Serializable]
    public struct Map
    {
        public string name;
        public string nameEN;
        public string nameRU;
        public string nameTR;
        public string nameES;
        public string nameDE;
        public GameMode type;
        public MapsConfig.Location location;
        public UnityEngine.TextAsset csvFile;
    }

    [System.Serializable]
    public struct MapObject
    {
        public string name;
        public UnityEngine.GameObject gameObject;
        public MapsConfig.Location location;
        public GameMode gameMode;
        // The shipped TypeTree stores this as UInt8.  Using C# char (UInt16) shifts the
        // remainder of every MapObject entry and makes all ASCII grid lookups fail.
        public byte type;
    }
}
