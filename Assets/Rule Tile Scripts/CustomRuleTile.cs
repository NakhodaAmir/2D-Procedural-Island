using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu]
public class CustomRuleTile : RuleTile<CustomRuleTile.Neighbor> {
    public List<TileBase> Siblings = new List<TileBase>();

    public class Neighbor : RuleTile.TilingRule.Neighbor {
        
    }

    public override bool RuleMatch(int neighbor, TileBase tile) {
        
        switch (neighbor) {
            case Neighbor.This: return (tile == this || Siblings.Contains(tile));
            case Neighbor.NotThis: return tile != this && !Siblings.Contains(tile);
        }
        return base.RuleMatch(neighbor, tile);
    }
}