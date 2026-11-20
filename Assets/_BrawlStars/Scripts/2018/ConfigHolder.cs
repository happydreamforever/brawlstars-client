// FUNCTIONAL RECONSTRUCTION PHASE-5 — recovered contract + conservative runnable behavior.
// Field/signature/layout data is client-derived; method bodies below are functional recovered implementations.
// Original source path recovered from client: Assets/_BrawlStars/Scripts/2018/ConfigHolder.cs
// Metadata type index: 6845, token: 0x02000058

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ConfigHolder : global::UnityEngine.MonoBehaviour
{
    public static ConfigHolder Instance; // field token 0x040002E3
    public object retainedConfigHandles; // field token 0x040002E4
    // field bool <ConfigsReady>k__BackingField (token 0x040002E5)
    public BrawlersConfig brawlersConfig; // field token 0x040002E6
    public PlayerNames playerNames; // field token 0x040002E7
    public StarrDropConfig starrDropConfig; // field token 0x040002E8
    public BoxConfig boxConfig; // field token 0x040002E9
    public AudioConfig audioConfig; // field token 0x040002EA
    public QuestConfig questConfig; // field token 0x040002EB
    public GameModesConfig gameModesConfig; // field token 0x040002EC
    public MapsConfig mapsConfig; // field token 0x040002ED // TypeTree recovered: PPtr<$MapsConfig>

    public bool ConfigsReady { get; set; }

    private void Awake()
    {
        Instance = this;
        ConfigsReady = HasCoreConfigs();
        if (!ConfigsReady) StartCoroutine(RetainAddressableConfigs());
    }
    private global::System.Collections.IEnumerator RetainAddressableConfigs()
    {
        // In the recovered menu scene these fields are external PPtrs to the config
        // Addressable bundles. Once bundle dependencies are present Unity resolves them.
        // We intentionally do not invent alternate address strings here.
        float timeout = 10f;
        while (!HasCoreConfigs() && timeout > 0f)
        {
            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }
        ConfigsReady = HasCoreConfigs();
    }

    private bool HasCoreConfigs()
    {
        return brawlersConfig != null && gameModesConfig != null && mapsConfig != null;
    }
            private void OnDestroy() { if (Instance == this) Instance = null; }
}
