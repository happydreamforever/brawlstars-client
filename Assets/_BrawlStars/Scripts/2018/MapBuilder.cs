// FUNCTIONAL RECONSTRUCTION PHASE-7 — client-derived map schema + hardened runnable grid builder.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/MapBuilder.cs
// All 67 map TextAsset grids and the serialized symbol->prefab table come from the shipped MapsConfig bundle.
// Symbols without a MapsConfig entry are preserved as RecoveredMapMarker objects instead of being guessed.

using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;

public partial class MapBuilder : MonoBehaviour
{
    public static MapBuilder Instance;
    public MapsConfig config;
    public NavMeshSurface navMeshSurface;
    public NavMeshSurface navMeshSurfaceBig;
    public GameObject walls;
    public GameObject wallsBig;
    public GameObject wallsBrawlBall;
    public object field;
    public MeshCombiner meshCombiner;
    public PlayerController playerController;
    public Vector3[] playerSpawnPositions;
    public Vector3[] enemySpawnPositions;
    public Vector3 centerPosition;
    public int weightField;
    public int lengthField;
    public GameObject locationCanyon;
    public GameObject locationMine;
    public GameObject mineGemSpawn;
    public GameObject locationCanyonShowdown;
    public GameObject locationFootball;
    public GameObject ballPrefab;
    public GameObject blueStarBounty;
    public Vector3[] playerSpawnPositionsAfterDie;
    public Vector3[] enemySpawnPositionsAfterDie;
    public Vector3 mapCenter;

    public string CurrentMapName { get; private set; }
    public GameMode CurrentMode { get; private set; } = GameMode.Any;
    public int UnresolvedMarkerCount { get; private set; }
    public int InstantiatedObjectCount { get; private set; }
    public IReadOnlyDictionary<char, int> UnresolvedMarkerCounts => unresolvedMarkerCounts;

    private Transform runtimeRoot;
    private readonly List<GameObject> spawned = new List<GameObject>();
    private readonly Dictionary<char, int> unresolvedMarkerCounts = new Dictionary<char, int>();

    private void Awake()
    {
        Instance = this;
        playerSpawnPositions = playerSpawnPositions ?? Array.Empty<Vector3>();
        enemySpawnPositions = enemySpawnPositions ?? Array.Empty<Vector3>();
        playerSpawnPositionsAfterDie = playerSpawnPositionsAfterDie ?? Array.Empty<Vector3>();
        enemySpawnPositionsAfterDie = enemySpawnPositionsAfterDie ?? Array.Empty<Vector3>();
    }

    private void Start() { BuildSelectedMap(); }

    public void BuildSelectedMap()
    {
        if (config == null && ConfigHolder.Instance != null) config = ConfigHolder.Instance.mapsConfig;
        if (config == null) config = RecoveredBundleRuntime.LoadFirstAsset<MapsConfig>();
        if (runtimeRoot != null) return;
        if (config == null)
        {
            Debug.LogError("MapBuilder: MapsConfig did not deserialize from the recovered bundle.");
            return;
        }
        if (config.maps == null || config.maps.Length == 0)
        {
            Debug.LogError("MapBuilder: MapsConfig.maps is empty. Check Serializable attributes on recovered map structs.");
            return;
        }

        RecoveredSaveRuntime.Initialize();
        GameMode mode = RecoveredSaveRuntime.Saves.selectedGameMode;
        int wanted = RecoveredSaveRuntime.Saves.gamemodeMaps != null && (int)mode >= 0 &&
                     (int)mode < RecoveredSaveRuntime.Saves.gamemodeMaps.Length
            ? RecoveredSaveRuntime.Saves.gamemodeMaps[(int)mode]
            : 0;
        int seen = 0;
        for (int i = 0; i < config.maps.Length; i++)
        {
            if (config.maps[i].type != mode) continue;
            if (seen++ == wanted) { Build(config.maps[i]); return; }
        }
        for (int i = 0; i < config.maps.Length; i++)
            if (config.maps[i].type == mode) { Build(config.maps[i]); return; }
    }

    public void Build(MapsConfig.Map map)
    {
        DisableMap();
        if (config == null || map.csvFile == null)
        {
            Debug.LogError("MapBuilder: missing MapsConfig or map TextAsset.");
            return;
        }

        string[] rows = CSVReader(map);
        if (rows.Length == 0)
        {
            Debug.LogError("MapBuilder: empty map grid for " + map.csvFile.name);
            return;
        }

        CurrentMapName = !string.IsNullOrEmpty(map.nameEN) ? map.nameEN : map.csvFile.name;
        CurrentMode = map.type;
        unresolvedMarkerCounts.Clear();
        UnresolvedMarkerCount = 0;
        InstantiatedObjectCount = 0;

        lengthField = rows.Length;
        weightField = 0;
        for (int i = 0; i < rows.Length; i++) weightField = Mathf.Max(weightField, rows[i].Length);
        // The shipped gameplay scene is authored in positive X / negative Z grid
        // coordinates: the regular NavMesh plane is centred at (10, 0, -16), not at
        // world zero.  Recentering the CSV made the right half leave the recovered
        // canyon/mine ground and placed actors outside the NavMesh.
        centerPosition = new Vector3((weightField - 1) * 0.5f, 0f, -(lengthField - 1) * 0.5f);
        mapCenter = centerPosition;

        var root = new GameObject("ReconstructedMap_" + CurrentMapName);
        root.transform.SetParent(transform, false);
        runtimeRoot = root.transform;

        var blueStarts = new List<Vector3>();
        var redStarts = new List<Vector3>();
        var blueRespawns = new List<Vector3>();
        var redRespawns = new List<Vector3>();
        Vector3 blueTeamAnchor = GetSymbolCentroid(rows, '1');
        Vector3 redTeamAnchor = GetSymbolCentroid(rows, '2');

        PrepareRuntimeForBuild(map);
        SetLocation(map.location, map.type);
        // Build the recovered floor plane before NPC prefabs are enabled.  Their
        // NavMeshAgent.OnEnable otherwise runs against an empty NavMesh and emits one
        // warning per actor; the final pass below then rebuilds with walls/obstacles.
        RebuildNavigation();

        for (int row = 0; row < rows.Length; row++)
        {
            string line = rows[row];
            for (int col = 0; col < line.Length; col++)
            {
                char symbol = line[col];
                if (symbol == '.' || char.IsWhiteSpace(symbol)) continue;
                Vector3 pos = GridToWorld(row, col);

                // Client grid special-case confirmed by the recovered map table: Bounty has no MapObject
                // entry for '8', while a scene-owned Blue Star prefab exists on MapBuilder.
                if (map.type == GameMode.Bounty && symbol == '8')
                {
                    mapCenter = pos;
                    continue;
                }

                // Initial team positions are stored as 1/2. Brawl Ball additionally ships 6/7 entries
                // backed by the exact same Player/Enemy Spawn Point prefab pathIds, so 6/7 are respawns.
                if (symbol == '1') blueStarts.Add(pos);
                else if (symbol == '2') redStarts.Add(pos);
                else if (symbol == '<' || (map.type == GameMode.BrawlBall && symbol == '6')) blueRespawns.Add(pos);
                else if (symbol == '>' || (map.type == GameMode.BrawlBall && symbol == '7')) redRespawns.Add(pos);

                // All five recovered Heist grids contain two '8' safe cells and zero '9' cells even
                // though MapsConfig explicitly ships distinct "8 (Safe Enemy)" and "9 (Safe Friend)" prefabs.
                // Resolve the two cells by proximity to the recovered 1=Friend / 2=Enemy spawn centroids.
                char lookupSymbol = symbol;
                bool heistFriendSafe = false;
                if (map.type == GameMode.Heist && symbol == '8')
                {
                    float toBlue = (pos - blueTeamAnchor).sqrMagnitude;
                    float toRed = (pos - redTeamAnchor).sqrMagnitude;
                    heistFriendSafe = toBlue < toRed;
                    lookupSymbol = heistFriendSafe ? '9' : '8';
                }

                MapsConfig.MapObject entry;
                if (!TryGetMapObject(lookupSymbol, map.location, map.type, out entry))
                {
                    PreserveUnresolvedMarker(symbol, map, row, col, pos);
                    continue;
                }

                // Scene owns the real PlayerController. First blue start uses it; remaining '1' entries
                // instantiate the recovered Friend prefab from MapsConfig.
                if (symbol == '1' && playerController != null && blueStarts.Count == 1)
                {
                    playerController.transform.position = pos;
                    if (PlayersHolder.Instance != null) PlayersHolder.Instance.AddFriend(playerController);
                    continue;
                }

                if (entry.gameObject == null) continue;
                GameObject go = Instantiate(entry.gameObject, pos, entry.gameObject.transform.rotation, runtimeRoot);
                go.name = entry.name + " [" + symbol + "]";
                spawned.Add(go);
                InstantiatedObjectCount++;

                var person = go.GetComponent<PersonController>();
                if (person is NPCController npc)
                {
                    if (symbol == '2') npc.enemy = true;
                    else if (symbol == '1') npc.enemy = false;
                }

                var crate = go.GetComponent<CratePowerup>();
                if (crate != null)
                {
                    if (PlayersHolder.Instance != null)
                        PlayersHolder.Instance.nonStaticObjects = ReconstructedCombatRuntime.AddUnique(PlayersHolder.Instance.nonStaticObjects, crate);

                    // These identities are explicit in MapsConfig: "8 (Safe Enemy)" and "9 (Safe Friend)".
                    if (map.type == GameMode.Heist && symbol == '8')
                        BindHeistSafe(crate, !heistFriendSafe);
                }

                var zone = go.GetComponent<HotZone>();
                if (zone != null && HotZoneController.Instance != null)
                    HotZoneController.Instance.hotZones = ReconstructedCombatRuntime.AddUnique(HotZoneController.Instance.hotZones, zone);
            }
        }

        playerSpawnPositions = blueStarts.ToArray();
        enemySpawnPositions = redStarts.ToArray();
        playerSpawnPositionsAfterDie = blueRespawns.Count > 0 ? blueRespawns.ToArray() : playerSpawnPositions;
        enemySpawnPositionsAfterDie = redRespawns.Count > 0 ? redRespawns.ToArray() : enemySpawnPositions;

        if (playerController != null && playerSpawnPositions.Length > 0)
            playerController.transform.position = playerSpawnPositions[0];

        EnsureTeamRoster(blueStarts, redStarts, map);
        BindModeObjectives(map);
        RebuildNavigation();
        PlaceAgentsOnNavigation();

        if (InstantiatedObjectCount == 0)
            Debug.LogError("MapBuilder: no serialized map prefabs were instantiated for " + CurrentMapName +
                           ". MapObject byte/type binding is invalid or bundle dependencies are missing.");

        if (UnresolvedMarkerCount > 0)
            Debug.LogWarning("MapBuilder: " + CurrentMapName + " preserved " + UnresolvedMarkerCount +
                             " client grid tokens with no serialized MapObject mapping. See RecoveredMapMarker children / Phase 7 report.");
    }

    private void PrepareRuntimeForBuild(MapsConfig.Map map)
    {
        if (PlayersHolder.Instance != null) PlayersHolder.Instance.ResetRuntimeRoster(playerController);
        if (HotZoneController.Instance != null) HotZoneController.Instance.hotZones = Array.Empty<HotZone>();
        if (HeistController.Instance != null)
        {
            HeistController.Instance.enemySafe = null;
            HeistController.Instance.friendSafe = null;
        }
        if (GameplayManager.Instance != null)
        {
            GameplayManager.Instance.enemySafe = null;
            GameplayManager.Instance.friendSafe = null;
        }
        if (ShowdownController.Instance != null) ShowdownController.Instance.ResetBoostPool();
    }

    private void BindHeistSafe(CratePowerup crate, bool enemy)
    {
        if (HeistController.Instance != null)
        {
            if (enemy) HeistController.Instance.enemySafe = crate;
            else HeistController.Instance.friendSafe = crate;
        }
        if (GameplayManager.Instance != null)
        {
            if (enemy) GameplayManager.Instance.enemySafe = crate;
            else GameplayManager.Instance.friendSafe = crate;
        }
    }

    private void BindModeObjectives(MapsConfig.Map map)
    {
        if (map.type == GameMode.GemGrab && GemGrabController.Instance != null && mineGemSpawn != null)
        {
            mineGemSpawn.transform.position = mapCenter;
            GemGrabController.Instance.gemSpawner = mineGemSpawn;
        }

        if (map.type == GameMode.BrawlBall && ballPrefab != null)
        {
            var ball = Instantiate(ballPrefab, mapCenter + Vector3.up * 0.25f, Quaternion.identity, runtimeRoot);
            spawned.Add(ball);
            var controller = ball.GetComponent<BallController>();
            if (controller != null)
            {
                controller.CaptureSpawnPosition();
                controller.StartGameplay();
                if (BrawlBallController.Instance != null) BrawlBallController.Instance.ball = controller.transform;
            }
        }

        if (map.type == GameMode.Bounty && blueStarBounty != null)
        {
            var star = Instantiate(blueStarBounty, mapCenter + Vector3.up * 0.2f, Quaternion.identity, runtimeRoot);
            if (star.GetComponent<ReconstructedBountyBlueStar>() == null) star.AddComponent<ReconstructedBountyBlueStar>();
            spawned.Add(star);
        }
    }

    private void RebuildNavigation()
    {
        // Keep the recovered renderers/material slots intact.  The old runtime
        // combiner merged unrelated tiles into one mesh and disabled their original
        // renderers, which produced white/missing sections after the first frame.
        // NavMeshSurface can collect the untouched child meshes directly.
        try
        {
            NavMeshSurface surface = (weightField >= 50 || lengthField >= 50) ? navMeshSurfaceBig : navMeshSurface;
            if (navMeshSurface != null) navMeshSurface.gameObject.SetActive(ReferenceEquals(surface, navMeshSurface));
            if (navMeshSurfaceBig != null) navMeshSurfaceBig.gameObject.SetActive(ReferenceEquals(surface, navMeshSurfaceBig));
            if (surface != null)
            {
                surface.enabled = true;
                surface.BuildNavMesh();
            }
        }
        catch (Exception ex) { Debug.LogWarning("MapBuilder NavMesh rebuild skipped: " + ex.Message); }
    }

    private void PlaceAgentsOnNavigation()
    {
        if (runtimeRoot == null) return;
        var npcs = runtimeRoot.GetComponentsInChildren<NPCController>(true);
        for (int i = 0; i < npcs.Length; i++)
        {
            var npc = npcs[i];
            if (npc == null) continue;
            var navAgent = npc.agent != null ? npc.agent : npc.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (navAgent == null) continue;

            if (!navAgent.enabled) navAgent.enabled = true;
            UnityEngine.AI.NavMeshHit hit;
            if (UnityEngine.AI.NavMesh.SamplePosition(npc.transform.position, out hit, 3f, UnityEngine.AI.NavMesh.AllAreas))
            {
                navAgent.Warp(hit.position);
                npc.transform.position = hit.position;
            }
            else
            {
                // NPCController has a direct-movement fallback.  Disabling an agent
                // that cannot be placed prevents Unity from logging isStopped errors
                // every FixedUpdate while keeping the bot functional.
                navAgent.enabled = false;
            }
        }
    }

    private Vector3 GetSymbolCentroid(string[] rows, char symbol)
    {
        Vector3 sum = Vector3.zero;
        int count = 0;
        for (int row = 0; row < rows.Length; row++)
            for (int col = 0; col < rows[row].Length; col++)
                if (rows[row][col] == symbol) { sum += GridToWorld(row, col); count++; }
        return count > 0 ? sum / count : mapCenter;
    }

    private static Vector3 GridToWorld(int row, int col) =>
        new Vector3(col, 0f, -row);

    private void PreserveUnresolvedMarker(char symbol, MapsConfig.Map map, int row, int col, Vector3 pos)
    {
        UnresolvedMarkerCount++;
        unresolvedMarkerCounts[symbol] = unresolvedMarkerCounts.TryGetValue(symbol, out int count) ? count + 1 : 1;
        var go = new GameObject("RecoveredMarker_" + symbol + "_" + row + "_" + col);
        go.transform.SetParent(runtimeRoot, false);
        go.transform.position = pos;
        var marker = go.AddComponent<RecoveredMapMarker>();
        marker.symbol = symbol;
        marker.mapName = CurrentMapName;
        marker.mode = map.type;
        marker.location = map.location;
        marker.row = row;
        marker.column = col;
        spawned.Add(go);
    }

    private string[] CSVReader(MapsConfig.Map map)
    {
        if (map.csvFile == null || string.IsNullOrEmpty(map.csvFile.text)) return Array.Empty<string>();
        string normalized = map.csvFile.text.Replace("\r", string.Empty).TrimEnd('\n');
        return normalized.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
    }

    private bool TryGetMapObject(char symbol, MapsConfig.Location location, GameMode mode, out MapsConfig.MapObject found)
    {
        if (config != null && config.mapObjects != null)
        {
            MapsConfig.MapObject? generic = null;
            for (int i = 0; i < config.mapObjects.Length; i++)
            {
                var item = config.mapObjects[i];
                if ((char)item.type != symbol) continue;
                bool modeOk = item.gameMode == GameMode.Any || item.gameMode == mode;
                bool locOk = item.location == MapsConfig.Location.Any || item.location == location;
                if (modeOk && locOk) { found = item; return true; }
                if (item.gameMode == GameMode.Any && item.location == MapsConfig.Location.Any) generic = item;
            }
            if (generic.HasValue) { found = generic.Value; return true; }
        }
        found = default;
        return false;
    }

    private bool TryGetMapObjectByName(string objectName, out MapsConfig.MapObject found)
    {
        if (config != null && config.mapObjects != null)
            for (int i = 0; i < config.mapObjects.Length; i++)
            {
                var item = config.mapObjects[i];
                if (string.Equals(item.name, objectName, StringComparison.OrdinalIgnoreCase))
                {
                    found = item;
                    return true;
                }
            }
        found = default;
        return false;
    }

    // Normal 3v3 maps encode three blue starts ('1') and three red starts ('2').  The
    // first blue slot belongs to the scene-owned PlayerController; the other five slots
    // are the exact Friend/Enemy prefabs serialized in MapsConfig.  This guard also
    // repairs a partially-resolved bundle without inventing replacement models.
    private void EnsureTeamRoster(List<Vector3> blueStarts, List<Vector3> redStarts, MapsConfig.Map map)
    {
        if (map.type == GameMode.Showdown) return;

        int friendNpcCount = 0;
        int enemyNpcCount = 0;
        var npcs = runtimeRoot != null ? runtimeRoot.GetComponentsInChildren<NPCController>(true) : Array.Empty<NPCController>();
        for (int i = 0; i < npcs.Length; i++)
        {
            if (npcs[i] == null) continue;
            if (npcs[i].enemy) enemyNpcCount++;
            else friendNpcCount++;
        }

        MapsConfig.MapObject friendEntry;
        MapsConfig.MapObject enemyEntry;
        bool hasFriend = TryGetMapObjectByName("Friend", out friendEntry) && friendEntry.gameObject != null;
        bool hasEnemy = TryGetMapObjectByName("Enemy", out enemyEntry) && enemyEntry.gameObject != null;

        for (int i = friendNpcCount; i < 2 && hasFriend; i++)
        {
            Vector3 pos = blueStarts.Count > i + 1 ? blueStarts[i + 1] :
                (playerController != null ? playerController.transform.position : Vector3.zero) + new Vector3((i == 0 ? -1f : 1f) * 1.5f, 0f, 0f);
            SpawnRosterNpc(friendEntry, pos, false, '1');
        }
        for (int i = enemyNpcCount; i < 3 && hasEnemy; i++)
        {
            Vector3 pos = redStarts.Count > i ? redStarts[i] : mapCenter + new Vector3((i - 1) * 1.5f, 0f, 8f);
            SpawnRosterNpc(enemyEntry, pos, true, '2');
        }
    }

    private void SpawnRosterNpc(MapsConfig.MapObject entry, Vector3 position, bool enemy, char symbol)
    {
        var go = Instantiate(entry.gameObject, position, entry.gameObject.transform.rotation, runtimeRoot);
        go.name = entry.name + " [" + symbol + "] (Roster Repair)";
        spawned.Add(go);
        InstantiatedObjectCount++;
        var npc = go.GetComponent<NPCController>();
        if (npc == null) npc = go.GetComponentInChildren<NPCController>(true);
        if (npc == null) return;
        npc.enemy = enemy;
        if (PlayersHolder.Instance != null)
        {
            if (enemy) PlayersHolder.Instance.AddEnemy(npc);
            else PlayersHolder.Instance.AddFriend(npc);
        }
    }

    public Vector3 GetRandomPointOnCenter(int maxAttempts)
    {
        float rx = Mathf.Max(1f, weightField * 0.2f);
        float rz = Mathf.Max(1f, lengthField * 0.2f);
        for (int i = 0; i < Mathf.Max(1, maxAttempts); i++)
        {
            Vector3 p = mapCenter + new Vector3(UnityEngine.Random.Range(-rx, rx), 0f, UnityEngine.Random.Range(-rz, rz));
            UnityEngine.AI.NavMeshHit hit;
            if (UnityEngine.AI.NavMesh.SamplePosition(p, out hit, 2f, UnityEngine.AI.NavMesh.AllAreas)) return hit.position;
        }
        return mapCenter;
    }

    private void SetLocation(MapsConfig.Location location, GameMode mode)
    {
        if (locationCanyon != null) locationCanyon.SetActive(location == MapsConfig.Location.Dust && mode != GameMode.Showdown);
        if (locationMine != null) locationMine.SetActive(location == MapsConfig.Location.Mine);
        if (locationCanyonShowdown != null) locationCanyonShowdown.SetActive(location == MapsConfig.Location.Dust && mode == GameMode.Showdown);
        if (locationFootball != null) locationFootball.SetActive(location == MapsConfig.Location.Football);
        if (mineGemSpawn != null) mineGemSpawn.SetActive(mode == GameMode.GemGrab && location == MapsConfig.Location.Mine);
        if (walls != null) walls.SetActive(weightField < 50 && mode != GameMode.BrawlBall);
        if (wallsBig != null) wallsBig.SetActive(weightField >= 50);
        if (wallsBrawlBall != null) wallsBrawlBall.SetActive(mode == GameMode.BrawlBall);
    }

    public void DisableMap()
    {
        if (runtimeRoot != null) Destroy(runtimeRoot.gameObject);
        runtimeRoot = null;
        spawned.Clear();
        unresolvedMarkerCounts.Clear();
        UnresolvedMarkerCount = 0;
        InstantiatedObjectCount = 0;
        CurrentMapName = null;
        CurrentMode = GameMode.Any;
        playerSpawnPositions = Array.Empty<Vector3>();
        enemySpawnPositions = Array.Empty<Vector3>();
        playerSpawnPositionsAfterDie = Array.Empty<Vector3>();
        enemySpawnPositionsAfterDie = Array.Empty<Vector3>();
    }
}
