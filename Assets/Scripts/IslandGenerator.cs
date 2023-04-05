using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class IslandGenerator : MonoBehaviour
{
    [Header("Debug")]
    public Renderer renderer;
    public Renderer renderer1;
    public Renderer renderer2;

    [Header("Tile Maps")]
    public Tilemap seaLevelTileMap;
    public Tilemap mountainLevelTileMap;
    public Tilemap mountainLevelTileMap1;

    [Header("Tiles")]
    public Tile waterTile;
    public TileBase grassTileBase;
    public Sprite defaultGrassSprite;
    public TileBase elevatedGrassTileBase;
    public Sprite defaultElevatedGrassSprite;

    [Header("Tile Frequency")]
    [Range(0f, 1f)]
    public float seaLevel;
    [Range(0f, 1f)]
    public float mountainLevel;
    [Range(0f, 1f)]
    public float mountainLevel1;

    public BiomePreset[] biomes;

    public Island[] islands;

    // Start is called before the first frame update
    void Start()
    {
        foreach(var island in islands)
        {
            GenerateIsland(island.worldPosition, island.size.x, island.size.y, island.scale, island.octaves, island.persistance, island.lacunarity, island.a, island.b, island.biomeNoiseSettings);
        }   
    }

    void GenerateIsland(Vector3 centreWorldPos, int width, int height, float scale, int octaves, float persistance, float lacunarity, float a, float b, BiomeNoiseSettings biomeNoiseSettings)
    {
        //Debug
        Texture2D tex = new Texture2D(width, height);
        Texture2D tex1 = new Texture2D(width, height);
        Texture2D tex2 = new Texture2D(width, height);
        //Debug

        Vector3Int centreCellPos = seaLevelTileMap.WorldToCell(centreWorldPos);
        Vector3Int bottomLeftCellPos = centreCellPos - (Vector3Int.right * width / 2) - (Vector3Int.up * height / 2);
        Vector3Int topRightCellPos = centreCellPos + (Vector3Int.right * width / 2) + (Vector3Int.up * height / 2);

        Vector3Int islandBounds = topRightCellPos - bottomLeftCellPos + new Vector3Int(1, 1, 0);

        float[,] heightMap = NoiseGenerator.GenerateNosieMap(new Vector2Int(islandBounds.x, islandBounds.y), UnityEngine.Random.Range(-100000, 100000), scale, octaves, persistance, lacunarity, new Vector2(UnityEngine.Random.Range(-100000, 100000), UnityEngine.Random.Range(-100000, 100000)));
        //Biomes
        float[,] moistureMap = NoiseGenerator.GenerateNosieMap(new Vector2Int(islandBounds.x, islandBounds.y), UnityEngine.Random.Range(-100000, 100000), biomeNoiseSettings.scale, biomeNoiseSettings.octaves, biomeNoiseSettings.persistance, biomeNoiseSettings.lacunarity, new Vector2(UnityEngine.Random.Range(-100000, 100000), UnityEngine.Random.Range(-100000, 100000)));
        float[,] heatMap = NoiseGenerator.GenerateNosieMap(new Vector2Int(islandBounds.x, islandBounds.y), UnityEngine.Random.Range(-100000, 100000), biomeNoiseSettings.scale, biomeNoiseSettings.octaves, biomeNoiseSettings.persistance, biomeNoiseSettings.lacunarity, new Vector2(UnityEngine.Random.Range(-100000, 100000), UnityEngine.Random.Range(-100000, 100000)));

        for (int x = 0; x < islandBounds.x; x++)
        {
            for (int y = 0; y < islandBounds.y; y++)
            {
                Vector3Int currentCellPos = bottomLeftCellPos + new Vector3Int(x, y, 0);

                float fallOffValue = GenerateFallOffValue(x, y, islandBounds, a, b);

                float heightValue = heightMap[x, y];
                float moistureValue = moistureMap[x, y];
                float heatValue = heatMap[x, y];

                float heightGradientValue = Mathf.Clamp01(heightValue - fallOffValue);
                float moistureGradientValue = Mathf.Clamp01(moistureValue - fallOffValue);
                float heatGradientValue = Mathf.Clamp01(heatValue - fallOffValue);

                BiomePreset biome = GetBiome(moistureGradientValue, heatGradientValue);

                seaLevelTileMap.SetTile(currentCellPos, waterTile);

                if (heightGradientValue > seaLevel)
                {
                    seaLevelTileMap.SetTile(currentCellPos, biome.tile);
                }

                if (heightGradientValue > mountainLevel)
                {
                    seaLevelTileMap.SetTile(currentCellPos, biome.tile);
                    mountainLevelTileMap.SetTile(currentCellPos, biome.elevatedTile);
                }

                if (heightGradientValue > mountainLevel1)
                {
                    seaLevelTileMap.SetTile(currentCellPos, biome.tile);
                    mountainLevelTileMap.SetTile(currentCellPos, biome.elevatedTile);
                    mountainLevelTileMap1.SetTile(currentCellPos, biome.elevatedTile);

                }

                //Debug
                tex.SetPixel(x, y, new Color(heightGradientValue, heightGradientValue, heightGradientValue));
                tex1.SetPixel(x, y, new Color(moistureGradientValue, moistureGradientValue, moistureGradientValue));
                tex2.SetPixel(x, y, new Color(heatGradientValue, heatGradientValue, heatGradientValue));
                //Debug
            }
        }

        //Debug
        tex.Apply();
        tex1.Apply();
        tex2.Apply();
        renderer.material.mainTexture = tex;
        renderer1.material.mainTexture = tex1;
        renderer2.material.mainTexture = tex2;
        //Debug

        //for (int x = 0; x < islandBounds.x; x++)
        //{
        //    for (int y = 0; y < islandBounds.y; y++)
        //    {
        //        Vector3Int currentCellPos = bottomLeftCellPos + new Vector3Int(x, y, 0);

        //        foreach(BiomePreset biome in biomes)
        //        {
        //            biome.DeleteLoneCell(currentCellPos, seaLevelTileMap);
        //            biome.DeleteLoneCell(currentCellPos, mountainLevelTileMap);
        //            biome.DeleteLoneCell(currentCellPos, mountainLevelTileMap1);
        //        }
        //    }
        //}
    }

    float GenerateFallOffValue(int x, int y, Vector3Int size, float a, float b)
    {
        float gradX = x / (float)size.x * 2 - 1;
        float gradY = y / (float)size.y * 2 - 1;

        float value = Mathf.Max(Mathf.Abs(gradX), Mathf.Abs(gradY));

        return Evaluate(value, a, b);
    }

    float Evaluate(float value, float a, float b)
    {
        return (float)(Math.Pow(value, a) / (Math.Pow(value, a) + Math.Pow(b - b * value, a)));
    }

    BiomePreset GetBiome(float moisture, float heat)
    {
        List<BiomeTempData> biomeTemp = new List<BiomeTempData>();

        foreach (BiomePreset biome in biomes)
        {
            if (biome.MatchCondition(moisture, heat))
            {
                biomeTemp.Add(new BiomeTempData(biome));
            }
        }

        float curVal = 0.0f;

        BiomePreset biomeToReturn = null;

        foreach (BiomeTempData biome in biomeTemp)
        {
            if (biomeToReturn == null)
            {
                biomeToReturn = biome.biome;
                curVal = biome.GetDiffValue(moisture, heat);
            }
            else
            {
                if (biome.GetDiffValue(moisture, heat) < curVal)
                {
                    biomeToReturn = biome.biome;
                    curVal = biome.GetDiffValue(moisture, heat);
                }
            }
        }
        if (biomeToReturn == null)
        {
            biomeToReturn = biomes[0];
        }
            
        return biomeToReturn;
    }
}

[Serializable]
public class Island
{
    [Header("Island Properties")]
    public Vector3 worldPosition;
    public Vector2Int size;

    [Header("Island RNG")]
    public float scale;
    [Tooltip("Not less than 0")]
    public int octaves;
    [Range(0f, 1f)]
    public float persistance = 0.5f;
    [Tooltip("Not less than 1")]
    public float lacunarity;
    [Header("Fall Off Map")]
    public float a = 3;
    public float b = 2.2f;

    [Header("Briome RNG")]
    public BiomeNoiseSettings biomeNoiseSettings;
}
[Serializable]
public class BiomeNoiseSettings
{
    public float scale;
    [Tooltip("Not less than 0")]
    public int octaves;
    [Range(0f, 1f)]
    public float persistance = 0.5f;
    [Tooltip("Not less than 1")]
    public float lacunarity;
}
