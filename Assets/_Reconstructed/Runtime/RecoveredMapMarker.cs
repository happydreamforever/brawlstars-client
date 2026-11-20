// RECONSTRUCTED PHASE-7
// Preserves coordinates for map CSV tokens that exist in the shipped client grids but have no
// serialized MapsConfig.MapObject entry. We deliberately do NOT guess a prefab for these tokens.
using UnityEngine;

public sealed class RecoveredMapMarker : MonoBehaviour
{
    public char symbol;
    public string mapName;
    public GameMode mode;
    public MapsConfig.Location location;
    public int row;
    public int column;
}
