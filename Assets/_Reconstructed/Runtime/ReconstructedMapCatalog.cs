// RECONSTRUCTED PHASE-7
// Runtime map lookup/validation over the real MapsConfig recovered from the client.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class ReconstructedMapCatalog
{
    public static List<MapsConfig.Map> GetMaps(MapsConfig config, GameMode mode)
    {
        var result = new List<MapsConfig.Map>();
        if (config == null || config.maps == null) return result;
        for (int i = 0; i < config.maps.Length; i++)
            if (mode == GameMode.Any || config.maps[i].type == mode) result.Add(config.maps[i]);
        return result;
    }

    public static bool TryFind(MapsConfig config, string nameOrAsset, out MapsConfig.Map map)
    {
        if (config != null && config.maps != null && !string.IsNullOrEmpty(nameOrAsset))
        {
            for (int i = 0; i < config.maps.Length; i++)
            {
                var m = config.maps[i];
                if (EqualsIgnoreCase(m.nameEN, nameOrAsset) || EqualsIgnoreCase(m.name, nameOrAsset) ||
                    (m.csvFile != null && EqualsIgnoreCase(m.csvFile.name, nameOrAsset)))
                { map = m; return true; }
            }
        }
        map = default;
        return false;
    }

    public static Dictionary<char, int> CountSymbols(MapsConfig.Map map)
    {
        var result = new Dictionary<char, int>();
        if (map.csvFile == null || string.IsNullOrEmpty(map.csvFile.text)) return result;
        string text = map.csvFile.text.Replace("\r", string.Empty);
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '.' || c == '\n' || char.IsWhiteSpace(c)) continue;
            result[c] = result.TryGetValue(c, out int n) ? n + 1 : 1;
        }
        return result;
    }

    private static bool EqualsIgnoreCase(string a, string b) =>
        string.Equals(a ?? string.Empty, b ?? string.Empty, StringComparison.OrdinalIgnoreCase);
}
