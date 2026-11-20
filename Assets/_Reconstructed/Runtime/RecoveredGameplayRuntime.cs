using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RecoveredGameplayRuntime
{
    public static void Stabilize(Scene scene)
    {
        if (!scene.IsValid()) return;
        RecoveredSaveRuntime.Initialize();

        var mapBuilder = FindSceneComponent<MapBuilder>(scene);
        if (mapBuilder != null)
        {
            if (mapBuilder.config == null) mapBuilder.config = RecoveredBundleRuntime.LoadFirstAsset<MapsConfig>();
            if (string.IsNullOrEmpty(mapBuilder.CurrentMapName)) mapBuilder.BuildSelectedMap();
        }

        var gameplay = FindSceneComponent<GameplayManager>(scene);
        if (gameplay != null) gameplay.ConfigureMode(RecoveredSaveRuntime.Saves.selectedGameMode);

        var config = ConfigHolder.Instance != null ? ConfigHolder.Instance.brawlersConfig : null;
        if (config == null) config = RecoveredBundleRuntime.LoadFirstAsset<BrawlersConfig>();
        if (config != null)
        {
            var people = FindSceneComponents<PersonController>(scene);
            int npcIndex = 0;
            for (int i = 0; i < people.Length; i++)
            {
                var person = people[i];
                if (person == null) continue;
                var id = person is PlayerController
                    ? RecoveredSaveRuntime.Saves.selectedBrawler
                    : (BrawlersConfig.Brawler)((npcIndex++ + 1) % 48);
                ConfigurePerson(person, id, config);
            }
        }

        var player = FindSceneComponent<PlayerController>(scene);
        if (player != null)
        {
            EnableJoystick(player.moveJoystick);
            EnableJoystick(player.attackJoystick);
            EnableJoystick(player.superJoystick);
            if (player.hintWASD != null) player.hintWASD.SetActive(!Application.isMobilePlatform);
        }

        var cameras = FindSceneComponents<Camera>(scene);
        Camera active = null;
        for (int i = 0; i < cameras.Length; i++)
        {
            if (cameras[i] == null || !cameras[i].isActiveAndEnabled) continue;
            if (active == null || cameras[i].CompareTag("MainCamera")) active = cameras[i];
            if (cameras[i].CompareTag("MainCamera")) break;
        }
        if (active != null && FindSceneComponent<AudioListener>(scene) == null)
            active.gameObject.AddComponent<AudioListener>();
        if (active != null && player != null)
        {
            var follower = active.GetComponent<RecoveredGameplayCameraFollower>();
            if (follower == null) follower = active.gameObject.AddComponent<RecoveredGameplayCameraFollower>();
            follower.Configure(player.transform);
        }

        RecoveredShaderRuntime.RepairScene(scene);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private static void EnableJoystick(UltimateJoystick joystick)
    {
        if (joystick == null) return;
        joystick.gameObject.SetActive(true);
        if (joystick.joystickBase != null) joystick.joystickBase.gameObject.SetActive(true);
        joystick.Enable();
        joystick.RestoreAuthoredLayout();
    }

    private static void ConfigurePerson(PersonController person, BrawlersConfig.Brawler id, BrawlersConfig config)
    {
        var data = config.GetBrawler(id);
        person.brawler = id;
        person.brawlerStruct = data;
        person.startHP = Mathf.Max(1, data.hp);
        person.hp = person.startHP;
        person.speed = Mathf.Max(0.1f, data.speed);
        person.startSpeed = person.speed;
        person.attackDamage = Mathf.Max(1, data.attackDamage);
        person.attackDistance = Mathf.Max(1f, data.attackDistance);
        person.attackDistanceStart = person.attackDistance;
        person.attackReload = Mathf.Max(0.05f, data.attackReload);
        person.attackDuration = Mathf.Max(0.05f, data.attackDuration);
        person.attackDelayBeforeShot = Mathf.Max(0f, data.attackDelayBeforeShot);
        person.attackDelayBetweenShots = Mathf.Max(0f, data.attackDelayBetweenShots);
        person.bulletSpeed = Mathf.Max(0.1f, data.bulletSpeed);
        person.superDistance = Mathf.Max(1f, data.superDistance);
        person.superChargeFromHit = data.superChargeFromHit;
        person.superChargeFromSuperHit = data.superChargeFromSuperHit;
        person.superDelayBeforeShot = data.superDelayBeforeShot;
        person.superBulletSpeed = data.superBulletSpeed;
        person.heightUI = data.heightUI;

        Transform visualParent = person.visual != null ? person.visual : person.transform;
        var root = RecoveredBundleRuntime.FindBrawlerRoot(visualParent.gameObject, id);
        if (root == null)
        {
            var prefab = RecoveredBundleRuntime.LoadBrawlerPrefab(id);
            if (prefab != null)
            {
                var instance = UnityEngine.Object.Instantiate(prefab, visualParent, false);
                instance.name = id + " Gameplay Visual";
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                // Instantiate(..., false) already carries the exact root scale stored in
                // the recovered prefab.  Do not overwrite it with one.
                int brawlerIndex = Mathf.Clamp((int)id, 0, RecoveredSaveRuntime.Saves.selectedSkins.Length - 1);
                int selectedSkin = person is PlayerController ? RecoveredSaveRuntime.Saves.selectedSkins[brawlerIndex] : 0;
                root = RecoveredBundleRuntime.PrepareBrawlerInstance(instance, id, selectedSkin);
                person.visual = instance.transform;
            }
        }

        if (root != null)
        {
            int brawlerIndex = Mathf.Clamp((int)id, 0, RecoveredSaveRuntime.Saves.selectedSkins.Length - 1);
            int skin = person is PlayerController ? RecoveredSaveRuntime.Saves.selectedSkins[brawlerIndex] : 0;
            root = RecoveredBundleRuntime.PrepareBrawlerInstance(root.gameObject, id, skin);
            person.rootHolder = root;
            person.animator = root.animator != null ? root.animator : root.GetComponentInChildren<Animator>(false);
            person.superController = root.superController;
            person.offsetAttackQuanterion = root.offsetAttackQuanterion;
            if (root.spineRoot != null) person.spineRoot = root.spineRoot;
            RecoveredBundleRuntime.PlayGameplayAnimation(root, person);
        }

        // Both the player scene object and dynamically spawned NPC prefabs use the
        // same controller.  Recreate the component when a recovered prefab reference
        // was missing instead of silently dropping every attack call.
        if (person.attackController == null)
            person.attackController = person.GetComponent<AttackController>();
        if (person.attackController == null)
            person.attackController = person.gameObject.AddComponent<AttackController>();
        if (root != null && root.attackEffects != null)
            person.attackController.SwitchAttackEffects(root.attackEffects, root.numAttacks, person);

        if (person.playerInfo == null)
        {
            GameObject infoPrefab;
            var npc = person as NPCController;
            if (person is PlayerController) infoPrefab = data.playerInfo;
            else if (npc != null && npc.enemy)
                infoPrefab = data.enemyInfo != null ? data.enemyInfo : data.playerInfo;
            else
                infoPrefab = data.teamInfo != null ? data.teamInfo : data.playerInfo;
            if (infoPrefab != null)
            {
                var infoObject = UnityEngine.Object.Instantiate(infoPrefab, person.transform, false);
                infoObject.SetActive(true);
                person.playerInfo = infoObject.GetComponentInChildren<PlayerInfo>(true);
            }
        }

        if (person.playerInfo != null)
        {
            // Team/enemy info prefabs are shipped disabled as nested templates.  Bring
            // the complete instantiated path online, not just the PlayerInfo leaf.
            Transform infoPath = person.playerInfo.transform;
            while (infoPath != null)
            {
                infoPath.gameObject.SetActive(true);
                if (infoPath == person.transform) break;
                infoPath = infoPath.parent;
            }
            if (person.playerInfo.canvas != null)
            {
                Transform canvasPath = person.playerInfo.canvas.transform;
                while (canvasPath != null)
                {
                    canvasPath.gameObject.SetActive(true);
                    if (canvasPath == person.playerInfo.transform) break;
                    canvasPath = canvasPath.parent;
                }
                person.playerInfo.canvas.enabled = true;
                if (Camera.main != null) person.playerInfo.canvas.worldCamera = Camera.main;
            }

            float hpRatio = person.startHP > 0 ? Mathf.Clamp01((float)person.hp / person.startHP) : 0f;
            if (person.playerInfo.hp != null) person.playerInfo.hp.fillAmount = hpRatio;
            if (person.playerInfo.hpBack != null) person.playerInfo.hpBack.fillAmount = hpRatio;
            if (person.playerInfo.hpText != null) person.playerInfo.hpText.text = person.hp.ToString();
            if (person.playerInfo.namee != null && string.IsNullOrWhiteSpace(person.playerInfo.namee.text))
                person.playerInfo.namee.text = person is PlayerController ? "Player" : "Bot";
        }

        if (person.attackController != null)
        {
            person.attackController.owner = person;
            person.attackController.playerInfo = person.playerInfo;
            person.attackController.FullReload();
        }

        if (person is PlayerController) person.deathEffect = data.playerDeathEffect;
        else
        {
            var side = person as NPCController;
            person.deathEffect = side != null && side.enemy ? data.enemyDeathEffect : data.teamDeathEffect;
        }

        if (person is NPCController enemyNpc)
        {
            enemyNpc.spawnedNPC = true;
            enemyNpc.spawnedNPCRoot = root;
            enemyNpc.spawnedNPCAttackDistance = person.attackDistance;
            enemyNpc.spawnedNPCAttackReload = person.attackReload;
            if (enemyNpc.agent != null)
            {
                enemyNpc.agent.speed = PersonController.NormalizeMovementSpeed(person.speed);
                enemyNpc.agent.acceleration = Mathf.Max(8f, enemyNpc.agent.speed * 4f);
                enemyNpc.agent.angularSpeed = 720f;
                enemyNpc.agent.stoppingDistance = Mathf.Max(0.15f, person.attackDistance * 0.75f);
                enemyNpc.agent.updateRotation = false;
            }
        }
    }

    private static T FindSceneComponent<T>(Scene scene) where T : Component
    {
        var all = FindSceneComponents<T>(scene);
        return all.Length > 0 ? all[0] : null;
    }

    private static T[] FindSceneComponents<T>(Scene scene) where T : Component
    {
        var result = new List<T>();
        var roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
            result.AddRange(roots[i].GetComponentsInChildren<T>(true));
        return result.ToArray();
    }
}

// Cinemachine owns the normal path.  This late fallback uses the exact recovered
// gameplay offset and only takes over after the round starts, so a broken virtual
// camera binding cannot strand the physical camera on the map overview.
[DefaultExecutionOrder(10000)]
public sealed class RecoveredGameplayCameraFollower : MonoBehaviour
{
    private Transform target;
    private readonly Vector3 offset = new Vector3(0f, 18f, -14.3f);

    public void Configure(Transform followTarget) { target = followTarget; }

    private void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + offset;
        transform.rotation = Quaternion.LookRotation((target.position + Vector3.up * 0.5f) - transform.position, Vector3.up);
    }
}
