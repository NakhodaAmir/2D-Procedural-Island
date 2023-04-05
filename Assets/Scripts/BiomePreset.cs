using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu()]
public class BiomePreset : ScriptableObject
{
    public TileBase tile;
    public TileBase elevatedTile;
    public TileBase undesiredTile;
    public Sprite defaultSprite;
    [Range(0f, 1f)]
    public float minMoisture;
    [Range(0f, 1f)]
    public float minHeat;

    public bool MatchCondition(float moisture, float heat)
    {
        return moisture >= minMoisture && heat >= minHeat;
    }  
}
