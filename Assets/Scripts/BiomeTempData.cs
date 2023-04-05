using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BiomeTempData
{
    public BiomePreset biome;
    public BiomeTempData(BiomePreset preset)
    {
        biome = preset;
    }

    public float GetDiffValue(float moisture, float heat)
    {
        return (moisture - biome.minMoisture) + (heat - biome.minHeat);
    }
}
