using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class NoiseGenerator
{
    public static float[,] GenerateNosieMap(Vector2Int mapSize, int seed, float scale, int octaves, float persistance, float lacunarity, Vector2 offSet)
    {
        if (scale <= 0) scale = 0.0001f;
        if (mapSize.x < 1) mapSize.x = 1;
        if (mapSize.y < 1) mapSize.y = 1;
        if (lacunarity < 1) lacunarity = 1;
        if (octaves < 0) octaves = 0;
        if (persistance < 0) persistance = 0;
        if (persistance > 1) persistance = 1;

        float[,] map = new float[mapSize.x, mapSize.y];

        System.Random pRng = new System.Random(seed);

        Vector2[] octaveOffsets = new Vector2[octaves];

        for (int i = 0; i < octaves; i++)
        {
            float offSetX = pRng.Next(-100000, 100000) + offSet.x;
            float offSetY = pRng.Next(-100000, 100000) + offSet.y;

            octaveOffsets[i] = new Vector2(offSetX, offSetY);
        }

        float maxNoiseHeight = float.MinValue;
        float minNoiseHeight = float.MaxValue;

        float halfWidth = mapSize.x / 2f;
        float halfHeight = mapSize.y / 2f;

        for(int x = 0; x < mapSize.x; x++)
        {
            for(int y = 0; y < mapSize.y; y++)
            {
                float amplitude = 1;
                float frequency = 1;
                float noiseHeight = 0;
                 
                for(int i = 0; i < octaves; i++)
                {
                    float xCoord = (float)(x - halfWidth) / scale * frequency + octaveOffsets[i].x;
                    float yCoord = (float)(y - halfHeight) / scale * frequency + octaveOffsets[i].y;

                    float perlinValue = Mathf.PerlinNoise(xCoord, yCoord) * 2 - 1;

                    noiseHeight += perlinValue * amplitude;

                    amplitude *= persistance;
                    frequency *= lacunarity;
                }

                if(noiseHeight > maxNoiseHeight) maxNoiseHeight = noiseHeight;
                
                if(noiseHeight < minNoiseHeight) minNoiseHeight = noiseHeight;

                map[x, y] = noiseHeight;
            }
        }

        for (int x = 0; x < mapSize.x; x++)
        {
            for (int y = 0; y < mapSize.y; y++)
            {
                map[x, y] = Mathf.InverseLerp(minNoiseHeight, maxNoiseHeight, map[x, y]);
            }
        }

        return map;
    }
}
