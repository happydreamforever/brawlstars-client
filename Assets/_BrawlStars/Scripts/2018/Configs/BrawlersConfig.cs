// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/Configs/BrawlersConfig.cs
// Metadata type index: 6862, token: 0x02000061

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class BrawlersConfig : global::UnityEngine.ScriptableObject
{
    public BrawlersConfig.Upgrade[] upgrades; // field token 0x0400031A
    public BrawlersConfig.BrawlerStruct[] brawlers; // field token 0x0400031B

    public static string GetAddress(BrawlersConfig.Brawler brawler)
    {
        // These keys are taken from the shipped bundle filenames.  Two recovered enum
        // spellings differ from their real Addressables keys.
        string key;
        if (brawler == Brawler._8Bit) key = "8-bit";
        else if (brawler == Brawler.Rose) key = "rosa";
        else key = brawler.ToString().ToLowerInvariant();
        return key;
    }
    public BrawlersConfig.BrawlerStruct GetBrawler(BrawlersConfig.Brawler brawlerType)
    {
        if (brawlers == null) return new BrawlersConfig.BrawlerStruct();
        for (int i = 0; i < brawlers.Length; i++)
            if (brawlers[i].brawler == brawlerType) return brawlers[i];
        return new BrawlersConfig.BrawlerStruct();
    }


    public enum Brawler
    {
        Shelly = 0,
        Nita = 1,
        Colt = 2,
        Bull = 3,
        Brock = 4,
        Jessie = 5,
        Dynamike = 6,
        Bo = 7,
        Primo = 8,
        Barley = 9,
        Poco = 10,
        Rose = 11,
        Rico = 12,
        Darryl = 13,
        Piper = 14,
        Leon = 15,
        Spike = 16,
        _8Bit = 17,
        Edgar = 18,
        Crow = 19,
        Mortis = 20,
        Kit = 21,
        Surge = 22,
        Kenji = 23,
        Buzz = 24,
        Ruffs = 25,
        Berry = 26,
        Penny = 27,
        Grom = 28,
        Pam = 29,
        Gene = 30,
        Gray = 31,
        Mandy = 32,
        Gale = 33,
        Lola = 34,
        Colette = 35,
        Griff = 36,
        Willow = 37,
        StarrNova = 38,
        Otis = 39,
        Eve = 40,
        Sandy = 41,
        Stu = 42,
        Tara = 43,
        Maisie = 44,
        Meg = 45,
        Jacky = 46,
        Doug = 47
    }

    public enum BrawlerType
    {
        DamageDealer = 0,
        Tank = 1,
        Marksman = 2,
        Artillery = 3,
        Support = 4,
        Controller = 5,
        Assasin = 6
    }

    public enum BrawlRarity
    {
        Common = 0,
        Rare = 1,
        SupeRare = 2,
        Epic = 3,
        Mythic = 4,
        Legendary = 5
    }

    [System.Serializable]
    public struct BrawlerDescription
    {
        public string language;
        public string text;
    }

    [System.Serializable]
    public struct Upgrade
    {
        public int needExp;
        public int needCoins;
    }

    [System.Serializable]
    public struct BrawlerStruct
    {
        public string name;
        public string ruName;
        public BrawlersConfig.Brawler brawler;
        public BrawlersConfig.BrawlerDescription[] descriptions;
        public BrawlersConfig.BrawlerType brawlerType;
        public BrawlersConfig.BrawlRarity brawlRarity;
        public UnityEngine.Sprite avatar;
        public int hp;
        public float speed;
        public int numBullet;
        public int attackDamage;
        public float attackDistance;
        public float attackReload;
        public float attackDuration;
        public float bulletSpeed;
        public float attackDelayBeforeShot;
        public float attackDelayBetweenShots;
        public bool attackAimFixWeight;
        public float backRotateDuration;
        public bool hasSuper;
        public bool hasSuperAnimation;
        public bool superStopFromWalls;
        public bool superMyself;
        public UnityEngine.GameObject superAim;
        public float superChargeFromHit;
        public float superChargeFromSuperHit;
        public int superDamage;
        public float superDistance;
        public float superDuration;
        public float superBulletSpeed;
        public float superDelayBeforeShot;
        public bool superAimFixWeight;
        public UnityEngine.GameObject aim;
        public bool aimFixed;
        public float heightUI;
        public UnityEngine.GameObject playerInfo;
        public UnityEngine.GameObject enemyInfo;
        public UnityEngine.GameObject teamInfo;
        public UnityEngine.GameObject playerDeathEffect;
        public UnityEngine.GameObject enemyDeathEffect;
        public UnityEngine.GameObject teamDeathEffect;
        public BrawlersConfig.Skin[] skins;
    }

    public enum SkinAccess
    {
        InBoxes = 0,
        InEvent = 1,
        InPass = 2
    }

    [System.Serializable]
    public struct Skin
    {
        public UnityEngine.Sprite image;
        public BrawlersConfig.SkinAccess skinAccess;
        public bool currentEvent;
    }
}
