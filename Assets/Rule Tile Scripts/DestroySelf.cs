using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DestroySelf : MonoBehaviour
{
    public Tile waterTile;

    Tilemap[] tilemaps;

    private void Start()
    {
        tilemaps = FindObjectsOfType<Tilemap>();

        foreach(Tilemap tilemap in tilemaps)
        {
            Vector3Int currentCellPos = tilemap.WorldToCell(transform.position);

            if (tilemap.GetTile(currentCellPos) == null) continue;

            if(tilemap.gameObject.name == "SeaLevel")
            {
                tilemap.SetTile(currentCellPos, waterTile);
            }
            else
            {
                tilemap.SetTile(currentCellPos, null);
            }
            return;
        }
    }
}
