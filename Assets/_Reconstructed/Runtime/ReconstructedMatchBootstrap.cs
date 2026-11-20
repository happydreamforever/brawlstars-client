// RECONSTRUCTED PHASE-7 MATCH BOOTSTRAP
// Provides an editor/runtime entry point for the reconstructed gameplay scene.
// Map contents, mode enum, MapsConfig and scene controller references are client-derived.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class ReconstructedMatchBootstrap : MonoBehaviour
{
    public GameMode mode = GameMode.GemGrab;
    [Min(0)] public int mapIndexWithinMode;
    [Tooltip("Optional exact recovered English/local/TextAsset map name. Overrides index when found.")] public string mapName;
    public bool buildOnStart = true;
    public bool startGameplayAfterBuild = true;

    private IEnumerator Start()
    {
        if (!buildOnStart) yield break;
        float timeout = 15f;
        while ((ConfigHolder.Instance == null || !ConfigHolder.Instance.ConfigsReady || MapBuilder.Instance == null) && timeout > 0f)
        {
            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }
        BuildSelected();
    }

    [ContextMenu("Build Selected Reconstructed Match")]
    public void BuildSelected()
    {
        if (ConfigHolder.Instance == null || ConfigHolder.Instance.mapsConfig == null || MapBuilder.Instance == null)
        {
            Debug.LogError("ReconstructedMatchBootstrap: ConfigHolder/MapsConfig/MapBuilder is not ready.");
            return;
        }

        MapsConfig.Map[] maps = ConfigHolder.Instance.mapsConfig.maps;
        if (maps == null || maps.Length == 0)
        {
            Debug.LogError("ReconstructedMatchBootstrap: MapsConfig has no maps.");
            return;
        }

        var candidates = new List<MapsConfig.Map>();
        for (int i = 0; i < maps.Length; i++) if (maps[i].type == mode) candidates.Add(maps[i]);
        if (candidates.Count == 0)
        {
            Debug.LogError("ReconstructedMatchBootstrap: no recovered map exists for mode " + mode);
            return;
        }

        MapsConfig.Map selected;
        if (!string.IsNullOrWhiteSpace(mapName) && ReconstructedMapCatalog.TryFind(ConfigHolder.Instance.mapsConfig, mapName, out var byName) && byName.type == mode)
            selected = byName;
        else
        {
            int index = Mathf.Clamp(mapIndexWithinMode, 0, candidates.Count - 1);
            selected = candidates[index];
        }
        if (GameplayManager.Instance != null) GameplayManager.Instance.ConfigureMode(mode);
        MapBuilder.Instance.config = ConfigHolder.Instance.mapsConfig;
        MapBuilder.Instance.Build(selected);
        StartCoroutine(FinishBoot(selected));
    }

    private IEnumerator FinishBoot(MapsConfig.Map selected)
    {
        // Let instantiated NPC Start/Awake handlers register with PlayersHolder before mode startup.
        yield return null;
        ReconstructedModeRuntime.RespawnAll();

        if (mode == GameMode.Showdown && ShowdownController.Instance != null)
        {
            if (PlayersHolder.Instance != null)
            {
                if (PlayersHolder.Instance.friends != null)
                    foreach (var p in PlayersHolder.Instance.friends) ShowdownController.Instance.AddPlayer(p);
                if (PlayersHolder.Instance.enemies != null)
                    foreach (var p in PlayersHolder.Instance.enemies) ShowdownController.Instance.AddPlayer(p);
            }
        }
        if (startGameplayAfterBuild && mode == GameMode.GemGrab && GemGrabController.Instance != null)
            GemGrabController.Instance.StartGameplay();

        Debug.Log("Reconstructed match built: " + mode + " / " + selected.nameEN + " [" + selected.csvFile.name + "]");
    }
}
